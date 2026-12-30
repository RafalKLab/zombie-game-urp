using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Co robi czlowiek z bazy, gdy nie ma zadania: siedzi, dlubie przy warsztacie, pieli grzadke albo przeciaga sie na stojaco.
/// Miejsca to ActivitySpot, a kiedy zaczac, decyduje CharacterAiStateIdleHelper. Dodaje sie sam.
/// </summary>
public class CharacterActivity : MonoBehaviour
{
    private const string SitDownState = "Watch Sit Down";
    private const string SitState = "Watch Sit";
    private const string SitForwardState = "Life Sit Forward";
    private const string StandUpState = "Watch Stand Up";
    private const string KneelDownState = "Life Kneel Down";
    private const string KneelUpState = "Life Kneel Up";

    // klipy z krzeslem: te same liczby co w CharacterGuard
    private const float SitDownStart = 0.45f;
    private const float SitDownTime = 1.35f;
    private const float SeatDepth = 0.47f;
    private const float SeatedFeet = 0.5f;
    private const float StandUpStart = 0.4f;
    private const float StandUpTime = 1.5f;

    private const float KneelDownStart = 0.35f;
    private const float KneelDownTime = 1.9f;
    private const float KneelUpTime = 1.6f;
    private const float QuickStandUpTime = 0.45f;

    private const float TurnTime = 0.45f;
    private const float ArriveDistance = 0.2f;
    private const float BlockedArriveDistance = 0.8f;
    private const float StandingStillTime = 0.8f;
    private const float MaxWalkTime = 60f;

    private const float CheckInterval = 0.5f;
    private const float ThreatDistance = 14f;
    private const float RestlessTime = 15f;

    private const float LookDistance = 4.5f;
    private const float LookAngle = 70f;
    private const float FaceHeight = 1.6f;
    private const float BreathsPerSecond = 0.24f;
    private const float BreathAngle = 1.2f;

    // jedna godzina gry to okolo 20 sekund
    private static readonly Vector2 SitTime = new(22f, 48f);
    private static readonly Vector2 WorkTime = new(18f, 36f);
    private static readonly Vector2 PoseTime = new(9f, 18f);

    private static readonly (string state, float time)[] gardenWork = { ("Life Dig", 5.5f), ("Life Plant", 7.6f), ("Life Pull", 4.7f) };
    private static readonly (string state, float time)[] tableWork = { ("Life Lean", 9.3f), ("Life Reach", 6.2f) };
    private static readonly (string state, float time)[] shelfWork = { ("Life Reach High", 8f) };
    private static readonly (string state, float time)[] fidgets = { ("Life Wait", 4.5f), ("Life Look", 13.3f) };
    private static readonly string[] groundPoses = { "Life Ground 1", "Life Ground 2" };
    private static readonly string[] chairPoses = { SitState, SitForwardState };

    private enum Phase
    {
        None,
        Walking,
        Doing,
        Leaving,
    }

    private CharacterCore core;
    private CharacterAnimatorFacade animatorFacade;
    private NavMeshAgent agent;
    private Health health;
    private Transform hips;
    private Transform chest;
    private NavMeshPath path;

    private Phase phase;
    private Coroutine routine;
    private ActivitySpot spot;
    private ActivitySpot lastSpot;
    private Vector3 standPoint;
    private float restlessUntil;
    private float nextCheck;
    private float damageTaken;

    // siedzenie i kleczenie: agent czeka obok, a cialo ustawia LateUpdate
    private Vector3 feet;
    private Quaternion facing;
    private Vector3 moveFrom, moveTo;
    private float moveStarted, moveTime;
    private bool moveHips;

    private bool looksAround;
    private Transform lookAt;
    private float nextLook;
    private float seed;

    public bool IsBusy => phase != Phase.None;
    /// <summary>Siedzi albo kleczy, wiec zanim pojdzie dalej, musi wstac.</summary>
    public bool IsDown => IsBusy && core.IsSeated;
    public ActivitySpot Spot => spot;

    private void Awake()
    {
        core = GetComponent<CharacterCore>();
        animatorFacade = GetComponent<CharacterAnimatorFacade>();
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
        Animator animator = GetComponent<Animator>();
        hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        chest = animator.GetBoneTransform(HumanBodyBones.Chest);
        path = new NavMeshPath();
        seed = Random.Range(0f, 100f);
        core.OnKilled += Core_OnKilled;
    }

    private void OnDestroy()
    {
        if (core != null) core.OnKilled -= Core_OnKilled;
        FreeSpot();
    }

    // ===== Rozkazy =====

    public bool TryBegin()
    {
        if (IsBusy || core.IsOccupied || Time.time < restlessUntil) return false;
        return ActivitySpot.TryPick(transform.position, lastSpot, path, out ActivitySpot picked, out Vector3 point) && Begin(picked, point);
    }

    public bool TryBegin(ActivitySpot wanted)
    {
        if (IsBusy || core.IsOccupied || wanted == null || !wanted.IsAvailable) return false;
        return wanted.TryGetStandPoint(transform.position, path, out Vector3 point) && Begin(wanted, point);
    }

    private bool Begin(ActivitySpot newSpot, Vector3 point)
    {
        spot = lastSpot = newSpot;
        spot.User = this;
        standPoint = point;
        damageTaken = health.DamageTaken;
        phase = Phase.Walking;
        routine = StartCoroutine(ActivityRoutine());
        return true;
    }

    /// <summary>Rozglada sie albo zaciera rece tam, gdzie stoi.</summary>
    public void Fidget()
    {
        if (IsBusy || core.IsOccupied || Time.time < restlessUntil) return;

        damageTaken = health.DamageTaken;
        phase = Phase.Doing;
        routine = StartCoroutine(FidgetRoutine());
    }

    /// <summary>Od razu: inny rozkaz, alarm, przejecie przez gracza. Siedzacy wstaje jeszcze przez chwile (IsSeated).</summary>
    public void Stop()
    {
        if (phase == Phase.None) return;

        if (routine != null) StopCoroutine(routine);
        routine = null;
        bool wasDoing = phase != Phase.Walking;
        EndLook();
        FreeSpot();
        phase = Phase.None;

        if (core.IsSeated) routine = StartCoroutine(QuickStandUpRoutine());
        else if (wasDoing) animatorFacade.PlayStanding(0.25f);
        else core.ResetPath();
    }

    private void Core_OnKilled(object sender, System.EventArgs e)
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        FreeSpot();
        phase = Phase.None;
        if (core.IsSeated) core.SetCarriedWeaponsVisible(true);
        core.IsSeated = false;
        enabled = false;
    }

    private void Update()
    {
        if (phase == Phase.None || Time.time < nextCheck) return;
        nextCheck = Time.time + CheckInterval;

        // mebel rozebrany, zombie blisko albo ktos uderzyl
        bool spotGone = phase == Phase.Doing && core.IsSeated && (spot == null || !spot.IsUsable);
        bool danger = health.DamageTaken > damageTaken || IsThreatened();
        if (danger) restlessUntil = Time.time + RestlessTime;
        if (spotGone || danger) Stop();
    }

    private bool IsThreatened()
    {
        // do domu zombie nie wejda
        if (HouseArea.IsInside(core.StandingPosition)) return false;

        foreach (ZombieAi zombie in FindObjectsByType<ZombieAi>(FindObjectsSortMode.None))
            if (Vector3.Distance(zombie.transform.position, transform.position) < ThreatDistance && !zombie.GetComponent<Health>().IsDead) return true;
        return false;
    }

    // ===== Przebieg =====

    private IEnumerator ActivityRoutine()
    {
        core.MoveTo(standPoint);
        float started = Time.time, movedAt = Time.time;
        Vector3 last = transform.position;
        while (!HasArrived(Time.time - movedAt))
        {
            yield return null;
            if ((transform.position - last).magnitude > 0.2f * Time.deltaTime) movedAt = Time.time;
            last = transform.position;

            if (spot != null && spot.IsUsable && Time.time - started < MaxWalkTime) continue;
            Finish();
            yield break;
        }

        // siekiera w dloni przeszkadza
        core.ResetPath();
        if (core.IsMeleeInHand && !core.IsMeleeChanging) core.HideMelee();
        while (core.IsMeleeChanging) yield return null;
        if (spot == null)
        {
            Finish();
            yield break;
        }

        phase = Phase.Doing;
        ActivitySpot.ActivityKind kind = spot.Kind;
        facing = Quaternion.Euler(0f, spot.transform.eulerAngles.y, 0f);
        feet = spot.transform.position;
        yield return TurnTowardsSpot();

        switch (kind)
        {
            case ActivitySpot.ActivityKind.Chair:
                yield return SitOnChair(spot != null ? spot.SeatOffset : 0f);
                break;
            case ActivitySpot.ActivityKind.Ground:
                yield return SitOnGround();
                break;
            case ActivitySpot.ActivityKind.Garden:
                yield return Kneel();
                yield return Work(gardenWork);
                yield return RiseFromKnees();
                break;
            case ActivitySpot.ActivityKind.Table:
                yield return Work(tableWork);
                break;
            case ActivitySpot.ActivityKind.Shelf:
                yield return Work(shelfWork);
                break;
        }

        if (!core.IsSeated) animatorFacade.PlayStanding(0.4f);
        yield return new WaitForSeconds(0.4f);
        Finish();
    }

    private IEnumerator FidgetRoutine()
    {
        (string state, float time) = fidgets[Random.Range(0, fidgets.Length)];
        animatorFacade.PlaySleepState(state, 0.5f, 0f, 1f);
        yield return new WaitForSeconds(time - 0.5f);
        animatorFacade.PlayStanding(0.5f);
        yield return new WaitForSeconds(0.5f);
        Finish();
    }

    private IEnumerator TurnTowardsSpot()
    {
        Quaternion from = transform.rotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / TurnTime)
        {
            transform.rotation = Quaternion.Slerp(from, facing, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.rotation = facing;
    }

    private IEnumerator Work((string state, float time)[] clips)
    {
        float end = Time.time + Random.Range(WorkTime.x, WorkTime.y);
        int index = Random.Range(0, clips.Length);
        while (Time.time < end)
        {
            // kazdy z tych klipow zaczyna sie i konczy w tej samej pozie
            animatorFacade.PlaySleepState(clips[index].state, 0.45f, 0f, 1f);
            yield return new WaitForSeconds(clips[index].time - 0.45f);
            index = (index + Random.Range(1, clips.Length)) % clips.Length;
        }
    }

    private IEnumerator SitOnChair(float seatOffset)
    {
        GetDown();
        core.SetCarriedWeaponsVisible(false);
        animatorFacade.PlaySleepState(SitDownState, 0.3f, SitDownStart, 1f);
        MoveBody(transform.position, feet, SitDownTime);
        yield return new WaitForSeconds(SitDownTime);

        Vector3 seat = feet - facing * Vector3.forward * SeatDepth + Vector3.up * seatOffset;
        int pose = Random.Range(0, chairPoses.Length);
        animatorFacade.PlaySleepState(chairPoses[pose], 0.5f, Random.Range(0f, 3f), 1f);
        MoveHips(seat, 0.4f);
        yield return Rest(chairPoses, pose);

        phase = Phase.Leaving;
        EndLook();
        animatorFacade.PlaySleepState(StandUpState, 0.3f, StandUpStart, 1f);
        // w klipie wstawania stopy sa z przodu
        MoveBody(transform.position, feet - facing * Vector3.forward * SeatedFeet, 0.3f);
        yield return new WaitForSeconds(StandUpTime);

        animatorFacade.PlayStanding(0.4f);
        MoveHips(standPoint, 0.4f);
        yield return new WaitForSeconds(0.4f);
        GetUp();
    }

    private IEnumerator SitOnGround()
    {
        yield return Kneel();
        int pose = Random.Range(0, groundPoses.Length);
        animatorFacade.PlaySleepState(groundPoses[pose], 0.8f, 0f, 1f);
        yield return Rest(groundPoses, pose);

        EndLook();
        yield return RiseFromKnees();
    }

    private IEnumerator Rest(string[] poses, int pose)
    {
        looksAround = true;
        float end = Time.time + Random.Range(SitTime.x, SitTime.y);
        while (Time.time < end)
        {
            yield return new WaitForSeconds(Mathf.Min(Random.Range(PoseTime.x, PoseTime.y), Mathf.Max(0.5f, end - Time.time)));
            if (Time.time > end - 2f) break;
            pose = (pose + 1) % poses.Length;
            animatorFacade.PlaySleepState(poses[pose], 1.1f, 0f, 1f);
        }
    }

    private IEnumerator Kneel()
    {
        GetDown();
        animatorFacade.PlaySleepState(KneelDownState, 0.3f, KneelDownStart, 1f);
        MoveBody(transform.position, feet, KneelDownTime * 0.6f);
        yield return new WaitForSeconds(KneelDownTime);
    }

    private IEnumerator RiseFromKnees()
    {
        phase = Phase.Leaving;
        animatorFacade.PlaySleepState(KneelUpState, 0.6f, 0f, 1f);
        yield return new WaitForSeconds(0.6f);
        MoveBody(transform.position, standPoint, KneelUpTime - 0.6f);
        yield return new WaitForSeconds(KneelUpTime - 0.6f);
        animatorFacade.PlayStanding(0.4f);
        yield return new WaitForSeconds(0.4f);
        GetUp();
    }

    private IEnumerator QuickStandUpRoutine()
    {
        animatorFacade.PlayStanding(QuickStandUpTime);
        MoveBody(transform.position, standPoint, QuickStandUpTime);
        yield return new WaitForSeconds(QuickStandUpTime);
        GetUp();
        routine = null;
    }

    private void Finish()
    {
        EndLook();
        FreeSpot();
        phase = Phase.None;
        routine = null;
    }

    private void FreeSpot()
    {
        if (spot != null && spot.User == this) spot.User = null;
        spot = null;
    }

    // ===== Cialo =====

    private void GetDown()
    {
        standPoint = agent.nextPosition;
        agent.updatePosition = false;
        agent.updateRotation = false;
        core.IsSeated = true;
        MoveBody(transform.position, transform.position, 0f);
    }

    private void GetUp()
    {
        core.IsSeated = false;
        core.SetCarriedWeaponsVisible(true);
        if (!agent.enabled) return;

        agent.nextPosition = standPoint;
        transform.position = agent.nextPosition;
        agent.updatePosition = true;
        agent.updateRotation = !core.IsDirectControl;
    }

    private void MoveBody(Vector3 from, Vector3 to, float time)
    {
        moveHips = false;
        moveFrom = from;
        moveTo = to;
        moveStarted = Time.time;
        moveTime = time;
    }

    /// <summary>Prowadzi biodra zamiast stop. Wysokosc bioder daje klip, a "to" mowi, na jakiej podlodze.</summary>
    private void MoveHips(Vector3 to, float time)
    {
        MoveBody(new Vector3(hips.position.x, transform.position.y, hips.position.z), to, time);
        moveHips = true;
    }

    // po animacji, zeby znac miejsce bioder w tej klatce
    private void LateUpdate()
    {
        if (!core.IsSeated || (phase == Phase.None && routine == null)) return;

        agent.velocity = Vector3.zero;
        transform.rotation = facing;

        float t = moveTime <= 0f ? 1f : Mathf.SmoothStep(0f, 1f, (Time.time - moveStarted) / moveTime);
        Vector3 position = Vector3.Lerp(moveFrom, moveTo, t);
        if (moveHips)
        {
            Vector3 fromHips = transform.position - hips.position;
            position.x += fromHips.x;
            position.z += fromHips.z;
        }
        transform.position = position;

        if (!looksAround) return;
        LookAround();
        if (chest != null)
            chest.Rotate(transform.right, Mathf.Sin((Time.time * BreathsPerSecond + seed) * 2f * Mathf.PI) * BreathAngle, Space.World);
    }

    // ===== Wzrok =====

    private void EndLook()
    {
        if (!looksAround) return;
        looksAround = false;
        lookAt = null;
        animatorFacade.SetHeadLook(Vector2.zero, 0f);
    }

    private void LookAround()
    {
        if (Time.time >= nextLook)
        {
            nextLook = Time.time + Random.Range(2.5f, 6f);
            lookAt = Random.value < 0.7f ? FindSomeoneToLookAt() : null;
        }

        if (lookAt != null && TryGetAngles(lookAt, out Vector2 angles))
        {
            animatorFacade.SetHeadLook(angles, 0.85f);
            return;
        }

        float time = Time.time * 0.12f + seed;
        float yaw = (Mathf.PerlinNoise(time, 0f) - 0.5f) * 90f;
        float pitch = Mathf.PerlinNoise(0f, time) * 16f;
        animatorFacade.SetHeadLook(new Vector2(pitch, Mathf.Clamp(yaw, -45f, 45f)), 0.7f);
    }

    private Transform FindSomeoneToLookAt()
    {
        if (CommunityManager.Instance == null) return null;

        Transform closest = null;
        float best = LookDistance;
        foreach (PlayableCharacter person in CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values)
        {
            if (person == null || person.gameObject == gameObject) continue;
            float distance = Vector3.Distance(person.transform.position, transform.position);
            if (distance >= best || !TryGetHead(person.transform, out Transform head) || !TryGetAngles(head, out _)) continue;
            best = distance;
            closest = head;
        }
        return closest;
    }

    private static bool TryGetHead(Transform person, out Transform head)
    {
        head = person.TryGetComponent(out Animator animator) && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.Head) : null;
        return head != null;
    }

    private bool TryGetAngles(Transform other, out Vector2 angles)
    {
        // twarz siedzacego jest nizej, wiec liczy sie od bioder
        Vector3 face = hips.position + Vector3.up * (FaceHeight - 1f);
        Vector3 to = Quaternion.Inverse(facing) * (other.position - face);
        float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
        float pitch = -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg;
        angles = new Vector2(Mathf.Clamp(pitch, -25f, 25f), yaw);
        return Mathf.Abs(yaw) < LookAngle && to.magnitude < LookDistance + 1f;
    }

    private bool HasArrived(float standingStill)
    {
        Vector3 to = standPoint - transform.position;
        if (Mathf.Abs(to.y) > 1f) return false;

        to.y = 0f;
        return to.magnitude <= ArriveDistance || (to.magnitude <= BlockedArriveDistance && standingStill > StandingStillTime);
    }
}
