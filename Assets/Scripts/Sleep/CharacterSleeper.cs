using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Droga do lozka, kladzenie sie, sen i wstawanie. Animacje z Mixamo sa zrobione pod inne lozka,
/// wiec skrypt prowadzi biodra postaci po wlasnej sciezce, a klip daje tylko poze.
/// Dodaje sie sam, gdy postac pierwszy raz idzie spac.
/// </summary>
public class CharacterSleeper : MonoBehaviour
{
    private const string LieDownState = "Sleep Lie Down";
    private const string SleepState = "Sleep";
    private const string SitUpState = "Sleep Sit Up";

    // momenty klipu "Lying Down" w sekundach
    private const float ClipSitting = 0.7f;
    private const float ClipLegsUp = 1.25f;
    private const float ClipLeaningBack = 2.3f;
    private const float ClipLying = 4f;

    // wysokosc bioder nad materacem
    private const float SittingHips = 0.25f;
    private const float LyingHips = 0.19f;
    private const float SitUpHips = 0.15f;

    private const float ArriveDistance = 0.3f;
    private const float BlockedArriveDistance = 1f;
    private const float StandingStillTime = 0.8f;
    private const float MaxWalkTime = 60f;
    private const float ClimbTime = 1.8f;
    private const float ClimbWalkSpeed = 1.2f;
    private const float QuickGetUpTime = 0.7f;
    private const float BreathsPerSecond = 0.22f;
    private const float BreathAngle = 1.3f;

    private enum Phase
    {
        None,
        Walking,
        LyingDown,
        Sleeping,
        GettingUp,
    }

    private CharacterCore core;
    private CharacterAnimatorFacade animatorFacade;
    private NavMeshAgent agent;
    private Transform hips;
    private Transform chest;

    private Phase phase;
    private Coroutine routine;
    private SleepSpot spot;
    private SleepSpot.EntryType entry;
    private float side;
    private Vector3 standPoint;
    private float standingHips;
    private float agentRadius;

    // lozko zapamietane w swiecie, bo pokoj moze zniknac razem ze spiacym (rozbiorka, przebudowa)
    private Vector3 bed;
    private Quaternion bedRotation;
    private Vector3 ladder;
    private float edgeOfBed;

    private Vector3 hipsFrom, hipsTo;
    private Quaternion rotationFrom, rotationTo;
    private float moveStarted, moveTime;

    /// <summary>Idzie spac, spi albo wstaje.</summary>
    public bool IsBusy => phase != Phase.None;
    public bool IsAsleep => phase == Phase.Sleeping;

    private void Awake()
    {
        core = GetComponent<CharacterCore>();
        animatorFacade = GetComponent<CharacterAnimatorFacade>();
        agent = GetComponent<NavMeshAgent>();

        Animator animator = GetComponent<Animator>();
        hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        chest = animator.GetBoneTransform(HumanBodyBones.Chest);
        core.OnKilled += Core_OnKilled;
    }

    private void OnDestroy()
    {
        if (core != null) core.OnKilled -= Core_OnKilled;
        FreeSpot();
    }

    private void Update()
    {
        // lozko zniknelo (rozbiorka albo przebudowa pokoju)
        if (spot == null && (phase == Phase.LyingDown || phase == Phase.Sleeping)) GetUp(quick: true);
    }

    public bool TryGoToBed(SleepSpot newSpot)
    {
        if (IsBusy || newSpot == null || newSpot.User != null) return false;
        if (!newSpot.TryGetStandPoint(core.StandingPosition, new NavMeshPath(), out standPoint, out side, out _)) return false;

        spot = newSpot;
        spot.User = this;
        phase = Phase.Walking;
        routine = StartCoroutine(GoToBedRoutine());
        return true;
    }

    /// <summary>Quick: alarm albo przejecie przez gracza, bez siedzenia na lozku.</summary>
    public void GetUp(bool quick)
    {
        if (phase == Phase.None || (phase == Phase.GettingUp && !quick)) return;

        if (routine != null) StopCoroutine(routine);
        if (phase == Phase.Walking)
        {
            Finish();
            return;
        }

        routine = StartCoroutine(GetUpRoutine(quick));
    }

    private IEnumerator GoToBedRoutine()
    {
        // siedzial na lawce albo na ziemi
        while (core.IsSeated) yield return null;
        core.HolsterWeapon();
        core.MoveTo(standPoint);

        float started = Time.time, movedAt = Time.time;
        Vector3 last = transform.position;
        while (!HasArrived(Time.time - movedAt))
        {
            yield return null;
            if ((transform.position - last).magnitude > 0.2f * Time.deltaTime) movedAt = Time.time;
            last = transform.position;

            if (spot != null && Time.time - started < MaxWalkTime) continue;
            Finish();
            yield break;
        }

        // siekiera w dloni przeszkadza w spaniu
        core.ResetPath();
        if (core.IsMeleeInHand && !core.IsMeleeChanging) core.HideMelee();
        while (core.IsMeleeChanging) yield return null;
        if (spot == null)
        {
            Finish();
            yield break;
        }

        StartInBed();
        yield return entry switch
        {
            SleepSpot.EntryType.Side => SitDownOnSide(),
            SleepSpot.EntryType.Floor => SitDownOnMattress(),
            _ => ClimbLadder(),
        };

        MoveHips(OnBed(0f, LyingHips), bedRotation * Quaternion.Euler(0f, 180f, 0f), ClipLying - ClipLeaningBack);
        yield return new WaitForSeconds(ClipLying - ClipLeaningBack);

        animatorFacade.PlaySleepState(SleepState, 0.8f, Random.Range(0f, 1.5f), 1f);
        phase = Phase.Sleeping;
        routine = null;
    }

    private IEnumerator SitDownOnSide()
    {
        // tylem do lozka, siad na brzegu
        Quaternion outwards = bedRotation * Quaternion.Euler(0f, side * 90f, 0f);
        MoveHips(hips.position, outwards, 0.45f);
        yield return new WaitForSeconds(0.45f);

        animatorFacade.PlaySleepState(LieDownState, 0.5f, ClipSitting, 1f);
        MoveHips(OnBed(side * edgeOfBed, SittingHips), outwards, 0.55f);
        yield return new WaitForSeconds(ClipLegsUp - ClipSitting);

        // nogi ida w gore i postac obraca sie wzdluz lozka
        MoveHips(OnBed(side * 0.2f, SittingHips), FeetFirst, ClipLeaningBack - ClipLegsUp);
        yield return new WaitForSeconds(ClipLeaningBack - ClipLegsUp);
    }

    private IEnumerator SitDownOnMattress()
    {
        MoveHips(hips.position, FeetFirst, 0.5f);
        yield return new WaitForSeconds(0.5f);

        animatorFacade.PlaySleepState(LieDownState, 0.8f, ClipLeaningBack - 0.9f, 1f);
        MoveHips(OnBed(0f, SittingHips) - bedRotation * Vector3.forward * 0.25f, FeetFirst, 0.9f);
        yield return new WaitForSeconds(0.9f);
    }

    private IEnumerator ClimbLadder()
    {
        MoveHips(hips.position, bedRotation, 0.4f);
        yield return new WaitForSeconds(0.4f);

        animatorFacade.SetWalkInPlace(ClimbWalkSpeed);
        MoveHips(LadderTop, bedRotation, ClimbTime);
        yield return new WaitForSeconds(ClimbTime);

        animatorFacade.SetWalkInPlace(0f);
        animatorFacade.PlaySleepState(LieDownState, 0.7f, ClipLeaningBack - 0.9f, 1f);
        MoveHips(OnBed(0f, SittingHips) - bedRotation * Vector3.forward * 0.2f, FeetFirst, 0.9f);
        yield return new WaitForSeconds(0.9f);
    }

    private IEnumerator GetUpRoutine(bool quick)
    {
        phase = Phase.GettingUp;
        animatorFacade.SetWalkInPlace(0f);

        float sitUp = quick ? 0.35f : 0.9f;
        animatorFacade.PlaySleepState(SitUpState, sitUp, 0f, 1f);
        MoveHips(OnBed(0f, SitUpHips), FeetFirst, sitUp);
        yield return new WaitForSeconds(quick ? sitUp : sitUp + Random.Range(0.8f, 2f));

        Quaternion standing = FeetFirst;
        if (!quick && entry == SleepSpot.EntryType.Side)
        {
            // kladzenie sie puszczone od tylu: nogi na podloge
            standing = bedRotation * Quaternion.Euler(0f, side * 90f, 0f);
            animatorFacade.PlaySleepState(LieDownState, 0.5f, ClipLeaningBack - 0.2f, -1f);
            MoveHips(OnBed(side * edgeOfBed, SittingHips), standing, 1.2f);
            yield return new WaitForSeconds(1.5f);
        }
        else if (!quick && entry == SleepSpot.EntryType.Ladder)
        {
            standing = bedRotation;
            animatorFacade.PlayStanding(0.6f);
            MoveHips(LadderTop, standing, 0.8f);
            yield return new WaitForSeconds(0.8f);
            animatorFacade.SetWalkInPlace(ClimbWalkSpeed);
        }

        float standTime = quick ? QuickGetUpTime : entry == SleepSpot.EntryType.Ladder ? ClimbTime : 0.8f;
        animatorFacade.PlayStanding(Mathf.Min(standTime, 0.6f));
        MoveHips(standPoint + Vector3.up * standingHips, standing, standTime);
        yield return new WaitForSeconds(standTime);
        Finish();
    }

    private Quaternion FeetFirst => bedRotation * Quaternion.Euler(0f, 180f, 0f);
    // na gorze drabinki biodra sa tuz nad materacem
    private Vector3 LadderTop => new Vector3(ladder.x, bed.y + SittingHips + 0.25f, ladder.z);

    private Vector3 OnBed(float sideways, float height) => bed + bedRotation * new Vector3(sideways, 0f, 0f) + Vector3.up * height;

    private void StartInBed()
    {
        phase = Phase.LyingDown;
        entry = spot.Entry;
        edgeOfBed = spot.EdgeDistance;
        bed = spot.transform.position;
        bedRotation = Quaternion.Euler(0f, spot.transform.eulerAngles.y, 0f);
        if (spot.Ladder != null) ladder = spot.Ladder.position;
        standPoint = agent.nextPosition;
        standingHips = hips.position.y - transform.position.y;

        // agent zostaje przy lozku, a cialo idzie za sciezka bioder
        agent.updatePosition = false;
        agent.updateRotation = false;
        // przejscie miedzy lozkami jest waskie, niech inni przejda
        agentRadius = agent.radius;
        agent.radius = 0.05f;
        core.IsInBed = true;
        core.SetCarriedWeaponsVisible(false);
        MoveHips(hips.position, transform.rotation, 0f);
    }

    private void Finish()
    {
        animatorFacade.SetWalkInPlace(0f);
        if (core.IsInBed)
        {
            core.IsInBed = false;
            core.SetCarriedWeaponsVisible(true);
            agent.radius = agentRadius;
            if (agent.enabled)
            {
                agent.nextPosition = standPoint;
                transform.position = agent.nextPosition;
                agent.updatePosition = true;
                agent.updateRotation = !core.IsDirectControl;
            }
        }
        else if (!core.IsDead) core.ResetPath();

        FreeSpot();
        phase = Phase.None;
        routine = null;
    }

    private void FreeSpot()
    {
        if (spot != null && spot.User == this) spot.User = null;
        spot = null;
    }

    private void Core_OnKilled(object sender, System.EventArgs e)
    {
        if (!IsBusy) return;

        if (routine != null) StopCoroutine(routine);
        if (core.IsInBed) transform.position = standPoint;
        Finish();
    }

    private bool HasArrived(float standingStill)
    {
        Vector3 toStand = standPoint - transform.position;
        // inne pietro
        if (Mathf.Abs(toStand.y) > 1f) return false;

        toStand.y = 0f;
        return toStand.magnitude <= ArriveDistance
            || (toStand.magnitude <= BlockedArriveDistance && standingStill > StandingStillTime);
    }

    private void MoveHips(Vector3 to, Quaternion rotation, float time)
    {
        hipsFrom = hips.position;
        hipsTo = to;
        rotationFrom = transform.rotation;
        rotationTo = rotation;
        moveStarted = Time.time;
        moveTime = time;
    }

    // po animacji, zeby znac miejsce bioder w tej klatce
    private void LateUpdate()
    {
        if (!core.IsInBed) return;

        agent.nextPosition = standPoint;
        agent.velocity = Vector3.zero;

        float t = moveTime <= 0f ? 1f : Mathf.SmoothStep(0f, 1f, (Time.time - moveStarted) / moveTime);
        transform.rotation = Quaternion.Slerp(rotationFrom, rotationTo, t);
        transform.position += Vector3.Lerp(hipsFrom, hipsTo, t) - hips.position;

        // klip spania prawie sie nie rusza, wiec oddech jest stad
        if (IsAsleep && chest != null)
            chest.Rotate(transform.right, Mathf.Sin(Time.time * BreathsPerSecond * 2f * Mathf.PI + standPoint.x) * BreathAngle, Space.World);
    }
}
