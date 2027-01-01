using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Warta jednej postaci: droga na wieze, stanie z bronia, siedzenie na krzesle, strzelanie do zombie i zejscie.
/// Kto i kiedy wartuje, decyduje NightWatch. Dodaje sie sam przy pierwszej warcie.
/// </summary>
public class CharacterGuard : MonoBehaviour
{
    private const string SitDownState = "Watch Sit Down";
    private const string SitState = "Watch Sit";
    private const string StandUpState = "Watch Stand Up";

    // klipy z Mixamo: siadajacy cofa biodra o tyle, a w klipie siedzenia i wstawania stopy sa o tyle z przodu
    private const float SitDownStart = 0.45f;
    private const float SitDownTime = 1.35f;
    private const float SeatDepth = 0.47f;
    private const float SeatedFeet = 0.5f;
    private const float StandUpStart = 0.4f;
    private const float StandUpTime = 1.5f;
    private const float QuickStandUpTime = 0.5f;

    private const float WatchRange = 28f;
    private const float LookInterval = 0.4f;
    private const float ShoulderHeight = 1.4f;
    private const float ArriveDistance = 0.35f;
    // do strzalu staje dokladnie przy balustradzie
    private const float FireArriveDistance = 0.08f;
    private const float RailCheckHeight = 0.5f;
    private const float RailCheckDistance = 3f;
    private const float GunSide = 0.27f;
    // tyle blizej krawedzi musi byc inne miejsce, zeby w trakcie walki tam przejsc
    private const float WorthMoving = 0.3f;
    // o tyle dalej od krawedzi moze stanac, zeby oszczedzic metr drogi
    private const float WalkCost = 0.08f;
    private const float BlockedTime = 0.7f;
    private const float IgnoreTime = 3f;
    private const float RetryWalkTime = 3f;
    private const float CalmTime = 4f;
    private const float SitChance = 0.45f;
    private static readonly Vector2 StandTime = new(14f, 32f);
    private static readonly Vector2 SitTime = new(25f, 55f);

    private enum Phase
    {
        None,
        GoingUp,
        Standing,
        SittingDown,
        Sitting,
        StandingUp,
        GoingDown,
    }

    private CharacterCore core;
    private CharacterAnimatorFacade animatorFacade;
    private NavMeshAgent agent;
    private Transform hips;

    private Phase phase;
    private WatchPost post;
    private Coroutine routine;
    private Transform place;
    private float changeAt;
    private float nextLook;
    private float lastFight;
    private float walkStarted;
    private float lookSeed;
    private AiTarget target;
    private Health targetHealth;
    private float clearSince;
    private float nextPlaceCheck;
    private readonly HashSet<Transform> blockedPoints = new();
    private AiTarget ignored;
    private float ignoredUntil;

    // siedzenie: agent stoi przed krzeslem, a cialo ustawia LateUpdate
    private Vector3 feet;
    private Quaternion facing;
    private bool pinHips;
    private Vector3 hipsFrom, hipsTo;
    private float pinStarted, pinTime;
    private Vector3 body;

    public bool IsBusy => phase != Phase.None;
    public bool IsOnTower => phase is Phase.Standing or Phase.SittingDown or Phase.Sitting or Phase.StandingUp;
    /// <summary>Dopiero idzie do drabiny, wiec moze sie jeszcze bronic jak kazdy inny.</summary>
    public bool IsOnGround => phase == Phase.GoingUp && !core.IsClimbing && post != null && !post.Ladder.IsAbove(core);
    public bool IsSitting => phase == Phase.Sitting;

    private void Awake()
    {
        core = GetComponent<CharacterCore>();
        animatorFacade = GetComponent<CharacterAnimatorFacade>();
        agent = GetComponent<NavMeshAgent>();
        hips = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips);
        lookSeed = Random.Range(0f, 100f);
        core.OnKilled += Core_OnKilled;
    }

    private void OnDestroy()
    {
        if (core != null) core.OnKilled -= Core_OnKilled;
    }

    public void Begin(WatchPost newPost)
    {
        if (IsBusy) Stop();
        post = newPost;
        core.IsOnWatch = true;
        phase = Phase.GoingUp;
        routine = StartCoroutine(GoUpRoutine());
    }

    /// <summary>Koniec warty: spokojnie wstaje i schodzi. Potem IsBusy gasnie.</summary>
    public void End()
    {
        if (phase is Phase.None or Phase.GoingDown) return;

        if (phase == Phase.GoingUp && !core.IsClimbing && !post.Ladder.IsAbove(core))
        {
            Stop();
            return;
        }

        if (routine != null) StopCoroutine(routine);
        Phase before = phase;
        phase = Phase.GoingDown;
        routine = StartCoroutine(GoDownRoutine(before));
    }

    /// <summary>Od razu: przejecie przez gracza, inny rozkaz, smierc albo rozbiorka wiezy.</summary>
    public void Stop()
    {
        if (phase == Phase.None) return;

        if (routine != null) StopCoroutine(routine);
        routine = null;
        ForgetTarget();
        animatorFacade.SetHeadLook(Vector2.zero, 0f);
        core.IsOnWatch = false;
        phase = Phase.None;
        core.TakeWeaponBack();
        if (core.IsSeated) routine = StartCoroutine(QuickStandUpRoutine());
    }

    private void Core_OnKilled(object sender, System.EventArgs e)
    {
        Stop();
        if (routine != null) StopCoroutine(routine);
        core.IsSeated = false;
    }

    private void Update()
    {
        if (phase != Phase.None && phase != Phase.GoingDown && post == null) Stop();
        if (phase is not (Phase.Standing or Phase.Sitting)) return;

        if (Time.time >= nextLook)
        {
            nextLook = Time.time + LookInterval;
            LookForZombies();
        }

        if (phase == Phase.Sitting)
        {
            LookAround();
            if (target != null || Time.time >= changeAt) routine = StartCoroutine(StandUpRoutine(target != null));
            return;
        }

        if (target != null) Fight();
        else Watch();
    }

    // ===== Droga =====

    private IEnumerator GoUpRoutine()
    {
        // obudzony najpierw wstaje z lozka
        while (core.IsOccupied) yield return null;

        TowerLadder ladder = post.Ladder;
        if (!ladder.IsAbove(core))
        {
            core.HolsterWeapon();
            while (true)
            {
                float retryAt = Time.time + RetryWalkTime;
                core.MoveTo(ladder.Bottom);
                while (Time.time < retryAt && !IsAt(ladder.Bottom, ArriveDistance)) yield return null;
                if (IsAt(ladder.Bottom, 1f) && ladder.TryClimb(core, true)) break;
                yield return null;
            }
            while (core.IsClimbing) yield return null;
        }

        yield return null;
        phase = Phase.Standing;
        routine = null;
        HoldWeapon();
        GoTo(ChooseStandPoint());
    }

    private IEnumerator GoDownRoutine(Phase before)
    {
        ForgetTarget();
        while (core.IsClimbing) yield return null;
        if (core.IsSeated) yield return before == Phase.StandingUp ? QuickStandUp() : StandUp();
        animatorFacade.SetHeadLook(Vector2.zero, 0f);

        TowerLadder ladder = post.Ladder;
        core.MoveTo(ladder.Top);
        float giveUpAt = Time.time + RetryWalkTime;
        while (Time.time < giveUpAt && !IsAt(ladder.Top, ArriveDistance)) yield return null;
        core.ResetPath();
        while (ladder != null && ladder.IsAbove(core) && !ladder.TryClimb(core, false)) yield return null;
        while (core.IsClimbing) yield return null;

        routine = null;
        Stop();
    }

    // ===== Warta =====

    private void Watch()
    {
        if (Time.time >= changeAt)
        {
            if (place != post.Seat && post.Seat != null && Time.time - lastFight > CalmTime && Random.value < SitChance) GoTo(post.Seat);
            else GoTo(ChooseStandPoint());
        }

        if (IsWalking) return;

        if (place == post.Seat)
        {
            routine = StartCoroutine(SitDownRoutine());
            return;
        }

        core.TurnTowards(transform.position + place.forward);
        LookAround();
        // dopiero gdy zrobi sie spokojnie
        if (Time.time - lastFight > CalmTime && !core.IsReloading) core.Reload();
    }

    private Transform ChooseStandPoint()
    {
        int count = post.StandPoints.Count;
        int index = Random.Range(0, count);
        if (post.StandPoints[index] == place) index = (index + 1) % count;
        return post.StandPoints[index];
    }

    private void GoTo(Transform newPlace)
    {
        place = newPlace;
        changeAt = Time.time + Random.Range(StandTime.x, StandTime.y);
        walkStarted = Time.time;
        core.WalkArmed(place.position);
    }

    private void HoldWeapon()
    {
        if (!core.TryEquipRangedOfType(WeaponType.Rifle) && !core.TryEquipRangedOfType(WeaponType.Pistol)) return;
        core.PrepareWeapon();
        core.DisableAim();
        core.EnableRifleIdle();
    }

    /// <summary>Wolno wodzi wzrokiem po okolicy.</summary>
    private void LookAround()
    {
        float t = Time.time * 0.13f + lookSeed;
        float yaw = (Mathf.PerlinNoise(t, 0f) - 0.5f) * 130f;
        float pitch = Mathf.PerlinNoise(0f, t) * 18f;
        animatorFacade.SetHeadLook(new Vector2(pitch, Mathf.Clamp(yaw, -55f, 55f)), 0.8f);
    }

    // zaraz po rozkazie sciezka jeszcze nie jest policzona
    private bool IsWalking => !IsAt(place.position, target != null ? FireArriveDistance : ArriveDistance) && (agent.pathPending || agent.hasPath || Time.time - walkStarted < 0.3f);

    private bool IsAt(Vector3 point, float distance)
    {
        Vector3 to = point - transform.position;
        if (Mathf.Abs(to.y) > 1f) return false;
        to.y = 0f;
        return to.magnitude <= distance;
    }

    // ===== Zombie =====

    private void LookForZombies()
    {
        if (target != null && (targetHealth == null || targetHealth.IsDead)) ForgetTarget();
        if (!core.HasWeapon()) return;
        // ten, do ktorego strzela, znikl za przeszkoda
        if (target != null && !CanShootFromAnywhere(target, out _)) ForgetTarget();
        if (target != null) return;

        float closest = WatchRange;
        foreach (ZombieAi zombie in FindObjectsByType<ZombieAi>(FindObjectsSortMode.None))
        {
            Vector3 to = zombie.transform.position - post.transform.position;
            to.y = 0f;
            if (to.magnitude >= closest) continue;

            Health health = zombie.GetComponent<Health>();
            if (health.IsDead || !zombie.TryGetComponent(out AiTarget info)) continue;
            if (info == ignored && Time.time < ignoredUntil) continue;
            if (!CanShootFromAnywhere(info, out _)) continue;

            closest = to.magnitude;
            target = info;
            targetHealth = health;
            blockedPoints.Clear();
        }
    }

    /// <summary>Najlepsze jest miejsce najblizej krawedzi wiezy od strony celu, a z rownych to, do ktorego jest blizej.</summary>
    private bool CanShootFromAnywhere(AiTarget enemy, out Transform best)
    {
        best = null;
        float bestCost = float.MaxValue;
        foreach (Transform point in post.FirePoints)
        {
            if (blockedPoints.Contains(point)) continue;

            float cost = DistanceToRail(point.position, enemy) + Vector3.Distance(transform.position, point.position) * WalkCost;
            if (cost >= bestCost || !core.CanSee(enemy, point.position, post.transform.parent)) continue;

            bestCost = cost;
            best = point;
        }
        return best != null;
    }

    /// <summary>Ile jest z tego miejsca do konca balustrady na linii strzalu. Bron jest po prawej stronie ciala.</summary>
    private float DistanceToRail(Vector3 from, AiTarget enemy)
    {
        Vector3 to = enemy.transform.position - from;
        to.y = 0f;
        to.Normalize();
        Vector3 gun = from + Vector3.up * RailCheckHeight + Vector3.Cross(Vector3.up, to) * GunSide;

        // od zewnatrz, zeby trafic w dalsza strone balustrady
        float closest = RailCheckDistance;
        foreach (RaycastHit hit in Physics.RaycastAll(gun + to * RailCheckDistance, -to, RailCheckDistance, ~0, QueryTriggerInteraction.Ignore))
            if (hit.collider is BoxCollider && hit.transform.IsChildOf(post.transform.parent)) closest = Mathf.Min(closest, hit.distance);
        return RailCheckDistance - closest;
    }

    private void Fight()
    {
        if (targetHealth == null || targetHealth.IsDead)
        {
            ForgetTarget();
            return;
        }

        if (!core.HasAttackTarget())
        {
            if (!CanShootFromAnywhere(target, out Transform best))
            {
                IgnoreTarget();
                return;
            }
            // w drodze nie zmienia zdania przy kazdym kroku zombie
            if (!IsFirePoint(place) || blockedPoints.Contains(place) || IsWorthMoving(best)) GoTo(best);
            if (IsWalking) return;

            animatorFacade.SetHeadLook(Vector2.zero, 0f);
            core.DisableRifleIdle();
            core.PrepareWeapon();
            core.EnableAim();
            core.OwnCover = post.transform.parent;
            core.SetAttackTarget(target, false);
            clearSince = Time.time;
        }
        else if (!KeepsGoodPlace()) return;

        Vector3 to = target.GetAimPoint().position - (transform.position + Vector3.up * ShoulderHeight);
        float flat = new Vector2(to.x, to.z).magnitude;
        animatorFacade.SetAimPitch(-Mathf.Atan2(to.y, flat) * Mathf.Rad2Deg);
    }

    private bool IsFirePoint(Transform point)
    {
        foreach (Transform fire in post.FirePoints)
            if (fire == point) return true;
        return false;
    }

    private bool IsWorthMoving(Transform best) =>
        best != place && DistanceToRail(best.position, target) + WorthMoving < DistanceToRail(place.position, target);

    /// <summary>W trakcie strzelania: zombie obeszlo wieze albo balustrada zaslania lufe, wiec trzeba przejsc.</summary>
    private bool KeepsGoodPlace()
    {
        // przeladowanie opuszcza lufe
        if (core.IsReloading || core.IsMuzzleClear(target)) clearSince = Time.time;
        bool blocked = Time.time - clearSince > BlockedTime;
        if (blocked) blockedPoints.Add(place);

        if (!blocked && (Time.time < nextPlaceCheck || core.IsReloading)) return true;
        nextPlaceCheck = Time.time + LookInterval;
        if (!CanShootFromAnywhere(target, out Transform best))
        {
            if (!blocked) return true;
            IgnoreTarget();
            return false;
        }
        if (!blocked && !IsWorthMoving(best)) return true;

        core.OwnCover = null;
        core.ClearAttackTarget();
        animatorFacade.SetAimPitch(0f);
        HoldWeapon();
        GoTo(best);
        return false;
    }

    /// <summary>Z zadnego miejsca nie da sie go trafic, przez chwile szuka innych.</summary>
    private void IgnoreTarget()
    {
        ignored = target;
        ignoredUntil = Time.time + IgnoreTime;
        ForgetTarget();
    }

    private void ForgetTarget()
    {
        blockedPoints.Clear();
        if (target == null && targetHealth == null) return;

        lastFight = Time.time;
        target = null;
        targetHealth = null;
        core.OwnCover = null;
        core.ClearAttackTarget();
        core.TryGetRejectedAiTarget(out _);
        animatorFacade.SetAimPitch(0f);
        if (phase == Phase.Standing) HoldWeapon();
        changeAt = Time.time + Random.Range(StandTime.x, StandTime.y);
    }

    // ===== Krzeslo =====

    private IEnumerator SitDownRoutine()
    {
        phase = Phase.SittingDown;
        core.ResetPath();
        feet = post.Seat.position;
        facing = post.Seat.rotation;
        Vector3 from = transform.position;
        Quaternion rotationFrom = transform.rotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
        {
            transform.rotation = Quaternion.Slerp(rotationFrom, facing, t);
            agent.Warp(Vector3.Lerp(from, feet, t));
            yield return null;
        }
        feet = transform.position;

        core.CancelReload();
        core.DisableRifleIdle();
        core.DisableAim();
        core.LeaveWeaponAt(post.WeaponRest);
        core.SetCarriedWeaponsVisible(false);
        core.IsSeated = true;
        agent.updatePosition = false;
        agent.updateRotation = false;
        body = feet;
        pinHips = false;

        animatorFacade.PlaySleepState(SitDownState, 0.3f, SitDownStart, 1f);
        yield return new WaitForSeconds(SitDownTime);

        animatorFacade.PlaySleepState(SitState, 0.4f, Random.Range(0f, 3f), 1f);
        PinHips(hips.position, SeatHips, 0.4f);
        yield return new WaitForSeconds(0.4f);

        phase = Phase.Sitting;
        changeAt = Time.time + Random.Range(SitTime.x, SitTime.y);
        routine = null;
    }

    private IEnumerator StandUpRoutine(bool quick)
    {
        phase = Phase.StandingUp;
        animatorFacade.SetHeadLook(Vector2.zero, 0f);
        yield return quick ? QuickStandUp() : StandUp();
        phase = Phase.Standing;
        routine = null;
        HoldWeapon();
        GoTo(ChooseStandPoint());
    }

    private IEnumerator StandUp()
    {
        pinHips = false;
        body = feet - facing * Vector3.forward * SeatedFeet;
        animatorFacade.PlaySleepState(StandUpState, 0.3f, StandUpStart, 1f);
        yield return new WaitForSeconds(StandUpTime);

        animatorFacade.PlayStanding(0.4f);
        PinHips(hips.position, feet, 0.4f);
        yield return new WaitForSeconds(0.4f);
        FinishStandingUp();
    }

    private IEnumerator QuickStandUp()
    {
        animatorFacade.PlayStanding(QuickStandUpTime);
        PinHips(hips.position, feet, QuickStandUpTime);
        yield return new WaitForSeconds(QuickStandUpTime);
        FinishStandingUp();
    }

    private IEnumerator QuickStandUpRoutine()
    {
        yield return QuickStandUp();
        routine = null;
    }

    private void FinishStandingUp()
    {
        core.IsSeated = false;
        core.SetCarriedWeaponsVisible(true);
        core.TakeWeaponBack();
        if (!agent.enabled) return;

        // wieza mogla w tym czasie zniknac i agent juz stoi w pokoju
        Vector3 stand = agent.nextPosition;
        transform.position = stand;
        agent.updatePosition = true;
        agent.updateRotation = !core.IsDirectControl;
    }

    private Vector3 SeatHips => feet - facing * Vector3.forward * SeatDepth;

    private void PinHips(Vector3 from, Vector3 to, float time)
    {
        hipsFrom = from;
        hipsTo = to;
        pinStarted = Time.time;
        pinTime = time;
        pinHips = true;
    }

    // po animacji, zeby znac miejsce bioder w tej klatce
    private void LateUpdate()
    {
        if (!core.IsSeated) return;

        agent.velocity = Vector3.zero;
        transform.rotation = facing;
        Vector3 position = body;
        if (pinHips)
        {
            float t = Mathf.SmoothStep(0f, 1f, (Time.time - pinStarted) / pinTime);
            position = transform.position + Vector3.Lerp(hipsFrom, hipsTo, t) - hips.position;
        }
        position.y = feet.y;
        transform.position = position;
    }
}
