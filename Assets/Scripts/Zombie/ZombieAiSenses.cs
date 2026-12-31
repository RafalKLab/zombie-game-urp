using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Zmysly zombie: widzi tylko przed soba i nie przez sciany, slyszy dookola.
/// Uslyszany halas idzie sprawdzic, a na miejscu sie rozglada. Liczby: EnemyTypeSO, sekcja Senses.
/// </summary>
public partial class ZombieAi
{
    private const float EyeHeight = 1.6f;
    private const float TargetHeadHeight = 1.5f;
    private const float SneakingHeadHeight = 0.95f;
    private const float TargetBodyHeight = 0.6f;
    private const float SightInterval = 0.25f;
    private const float LookTurnSpeed = 150f;
    // bez powodu odwraca sie powoli, wiec skradajacy sie ma chwile, zeby zejsc mu z oczu
    private const float IdleTurnSpeed = 80f;
    // dalekiego dzwieku nie umie wskazac dokladnie
    private const float HearingErrorPerMeter = 0.08f;
    private const float MaxHearingError = 3f;
    private const float InvestigateTimeout = 40f;

    private static int wallMask;

    // uslyszane, ale jeszcze nie zareagowal
    private float reactAt = -1f;
    private Vector3 heardPosition;
    private bool heardLoud;

    private Vector3 investigatePoint;
    private bool investigateRun;
    private float investigateUntil;
    private bool lookingAround;
    private float lookAroundTimer;
    private float nextLookTurn;
    private Quaternion lookRotation;

    // pogon: kiedy i gdzie ostatnio widzial albo slyszal cel
    private float nextSightCheck;
    private float lastSensedTime;
    private Vector3 lastSensedPosition;

    // ===== Wzrok =====

    /// <summary>Czy cel jest przed zombie, dosc blisko i nic go nie zaslania.</summary>
    private bool CanSee(AiTarget target)
    {
        Vector3 toTarget = target.transform.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.magnitude > target.GetNoticeRadius(enemyTypeSO.detectRadius)) return false;
        if (Vector3.Angle(transform.forward, toTarget) > enemyTypeSO.viewAngle * 0.5f) return false;

        return HasClearView(target.transform, target.IsSneaking);
    }

    private bool HasClearView(Transform target, bool sneaking)
    {
        if (wallMask == 0) wallMask = LayerMask.GetMask("Environment");

        Vector3 eyes = transform.position + Vector3.up * EyeHeight;
        float headHeight = sneaking ? SneakingHeadHeight : TargetHeadHeight;
        return IsClear(eyes, target.position + Vector3.up * headHeight)
            || IsClear(eyes, target.position + Vector3.up * TargetBodyHeight);
    }

    private static bool IsClear(Vector3 from, Vector3 to)
    {
        return !Physics.Linecast(from, to, wallMask, QueryTriggerInteraction.Ignore);
    }

    /// <summary>Szuka najblizszego widocznego wroga i rusza na niego.</summary>
    private bool TrySpotTarget(float maxDistance = float.MaxValue)
    {
        detectionTimer -= Time.deltaTime;
        if (detectionTimer > 0f) return false;
        detectionTimer = SightInterval;

        AiTarget last = null;
        foreach (Collider hit in GetHitsSortedByDistance(transform.position, Mathf.Min(maxDistance, enemyTypeSO.detectRadius), targetableMask))
        {
            AiTarget target = hit.GetComponentInParent<AiTarget>();
            if (target == null || target == last) continue;
            last = target;

            if (target.GetFaction() == entityFaction) continue;
            Health targetHealth = target.GetComponentInParent<Health>();
            if (targetHealth == null || targetHealth.IsDead || !CanSee(target)) continue;

            chaseTarget = target.transform;
            chaseTargetHealth = targetHealth;
            SetStateChase();
            return true;
        }

        return false;
    }

    /// <summary>Pogon trwa, poki zombie widzi albo slyszy cel. Zwraca false, gdy go zgubilo.</summary>
    private bool KeepsTrackOfTarget()
    {
        if (Time.time >= nextSightCheck)
        {
            nextSightCheck = Time.time + SightInterval;
            targetInHouse = HouseArea.IsInside(chaseTarget.position);
            // w pogoni patrzy na cel, wiec licza sie tylko przeszkody
            if (HasClearView(chaseTarget, false)) SenseTarget(chaseTarget.position);
        }

        return Time.time - lastSensedTime <= enemyTypeSO.loseSightTime;
    }

    private void SenseTarget(Vector3 position)
    {
        lastSensedTime = Time.time;
        lastSensedPosition = position;
    }

    // ===== Sluch =====

    private void HearNoise(Vector3 position, float radius, Transform source)
    {
        if (debugFreeze || health.IsDead || heldForStealth || IsKnockedDown) return;

        float distance = Vector3.Distance(position, transform.position);
        if (activeState == State.Asleep || activeState == State.WakingUp)
        {
            HearWhileAsleep(position, distance, radius, source);
            return;
        }

        if (distance > radius * enemyTypeSO.hearing || activeState == State.Lured) return;

        if (activeState == State.Chase)
        {
            if (source == chaseTarget) SenseTarget(position);
            return;
        }

        if (source != null && source.TryGetComponent(out SoundLure newLure) && newLure.IsActive)
        {
            StartLure(newLure);
            return;
        }

        if (source != null && source.TryGetComponent(out AiTarget maker) && maker.GetFaction() == entityFaction) return;

        Vector2 error = Random.insideUnitCircle * Mathf.Min(distance * HearingErrorPerMeter, MaxHearingError);
        heardPosition = position + new Vector3(error.x, 0f, error.y);
        if (reactAt < 0f)
        {
            heardLoud = false;
            // kazde reaguje w innym momencie; kto juz idzie za dzwiekiem, od razu poprawia kierunek
            reactAt = Time.time + (activeState == State.Investigate ? 0f : Random.Range(0.2f, 0.7f));
        }
        heardLoud |= radius >= Noise.LoudRadius;
    }

    private void UpdateHearing()
    {
        if (reactAt < 0f || Time.time < reactAt) return;

        reactAt = -1f;
        if (activeState == State.Wander || activeState == State.Investigate)
            StartInvestigating(heardPosition, heardLoud);
    }

    private void StartInvestigating(Vector3 point, bool run)
    {
        // idac do strzalu, nie zwalnia, gdy po drodze uslyszy kroki
        bool alreadyGoing = activeState == State.Investigate && !lookingAround;
        investigateRun = run || (alreadyGoing && investigateRun);

        if (activeState == State.Chase)
        {
            CancelAttack();
            chaseTarget = null;
            chaseTargetHealth = null;
            if (zombieSoundManager != null) zombieSoundManager.SetChasing(false);
        }

        activeState = State.Investigate;
        isIdling = false;
        lookingAround = false;
        investigateUntil = Time.time + InvestigateTimeout;
        if (WatchPost.TryGetSiegePoint(point, transform.position, out Vector3 underTower)) point = underTower;
        investigatePoint = NavMesh.SamplePosition(point, out NavMeshHit hit, 10f, agent.areaMask) ? hit.position : point;
        if (!agent.isOnNavMesh) return;

        agent.isStopped = false;
        agent.speed = investigateRun ? enemyTypeSO.investigateRunSpeed : enemyTypeSO.investigateWalkSpeed;
        agent.SetDestination(investigatePoint);
    }

    private void HandleInvestigateState()
    {
        if (TrySpotTarget()) return;

        if (lookingAround)
        {
            LookAround(LookTurnSpeed, false);
            lookAroundTimer -= Time.deltaTime;
            if (lookAroundTimer <= 0f) SetStateWander();
            return;
        }

        // gdy dojsc sie nie da (plot, zamkniety dom), sciezka konczy sie najblizej, jak sie da
        bool arrived = !agent.pathPending && (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + 0.5f);
        if (!arrived && Time.time < investigateUntil) return;

        agent.ResetPath();
        agent.isStopped = true;
        lookingAround = true;
        lookAroundTimer = Random.Range(enemyTypeSO.lookAroundTime.x, enemyTypeSO.lookAroundTime.y);
        StartLookAround(0.5f);
    }

    // ===== Rozgladanie sie =====

    private void StartLookAround(float delay)
    {
        lookRotation = transform.rotation;
        nextLookTurn = Time.time + delay;
    }

    /// <summary>Odkreca sie w losowa strone, raz albo co chwile, wiec moze zobaczyc kogos za soba.</summary>
    private void LookAround(float turnSpeed, bool once)
    {
        if (Time.time >= nextLookTurn)
        {
            float turn = Random.Range(50f, 180f) * (Random.value < 0.5f ? -1f : 1f);
            lookRotation = Quaternion.Euler(0f, transform.eulerAngles.y + turn, 0f);
            nextLookTurn = once ? float.MaxValue : Time.time + Mathf.Abs(turn) / turnSpeed + Random.Range(0.8f, 1.8f);
        }

        transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, turnSpeed * Time.deltaTime);
    }
}
