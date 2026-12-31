using UnityEngine;

/// <summary>
/// Spiacy zombie: lezy, dopoki nie obudzi go halas, dotyk albo ktos, kto podejdzie blisko i nie kuca.
/// Wstaje kilka sekund i dopiero wtedy rusza. Jeden cios bronia biala w spiacego zabija.
/// </summary>
public partial class ZombieAi
{
    [Header("Sleep")]
    [Tooltip("Na start lezy i spi.")]
    [SerializeField] private bool startsAsleep = false;
    [Tooltip("Poza i sposob wstawania: 0, 1 albo 2.")]
    [SerializeField, Range(0, 2)] private int sleepPose = 0;

    // spiacy slyszy slabiej niz czuwajacy
    private const float SleepHearing = 0.75f;
    private const float WakeRadius = 2.2f;
    private const float LyingBloodHeight = 0.3f;

    // sam zamach robi halas, wiec ofiara moze sie ocknac tuz przed ciosem
    private const float DefencelessTime = 0.8f;

    private float wakeAt = -1f;
    private float wakeClock;
    private Transform wokenBy;
    private bool diedLying;

    /// <summary>Lezy albo dopiero sie podnosi.</summary>
    public bool IsDown => activeState == State.Asleep || IsKnockedDown
        || (activeState == State.WakingUp && wakeClock < zombieAnimatorFacade.GetDownTime(sleepPose));

    private bool IsDefenceless => activeState == State.Asleep || (IsKnockedDown && knockdownClock > StillFalling) || (activeState == State.WakingUp && wakeClock < DefencelessTime);

    /// <summary>Wysokosc rany, gdy lezy. Null = stoi.</summary>
    public float? LyingWoundHeight => diedLying || IsDown ? LyingBloodHeight : null;

    private void FallAsleep()
    {
        activeState = State.Asleep;
        agent.isStopped = true;
        zombieAnimatorFacade.PlaySleep(sleepPose, 0f);
        if (zombieSoundManager != null) zombieSoundManager.DisableSounds();
    }

    private void HandleAsleepState()
    {
        if (wakeAt < 0f) LookForStepsNearby();
        if (wakeAt >= 0f && Time.time >= wakeAt) StartWakingUp();
    }

    private void LookForStepsNearby()
    {
        detectionTimer -= Time.deltaTime;
        if (detectionTimer > 0f) return;
        detectionTimer = SightInterval;

        foreach (Collider hit in GetHitsSortedByDistance(transform.position, WakeRadius, targetableMask))
        {
            AiTarget target = hit.GetComponentInParent<AiTarget>();
            if (target == null || target.IsSneaking || target.IsHidden || target.GetFaction() == entityFaction) continue;
            Health targetHealth = target.GetComponentInParent<Health>();
            if (targetHealth == null || targetHealth.IsDead || !HasClearView(target.transform, false)) continue;

            WakeSoon(target.transform.position, false, 0.3f, 0.9f);
            return;
        }
    }

    private void HearWhileAsleep(Vector3 position, float distance, float radius, Transform source)
    {
        if (distance > radius * enemyTypeSO.hearing * SleepHearing) return;
        if (source != null && source.TryGetComponent(out AiTarget maker) && maker.GetFaction() == entityFaction) return;

        WakeSoon(position, radius >= Noise.LoudRadius, 0.2f, 1.6f);
    }

    /// <summary>Kazdy budzi sie w innym momencie, a po wstaniu idzie sprawdzic to miejsce.</summary>
    private void WakeSoon(Vector3 reason, bool loud, float delayMin, float delayMax)
    {
        heardPosition = reason;
        heardLoud |= loud;
        if (wakeAt < 0f) wakeAt = Time.time + Random.Range(delayMin, delayMax);
    }

    private void StartWakingUp()
    {
        wakeAt = -1f;
        wakeClock = 0f;
        activeState = State.WakingUp;
        zombieAnimatorFacade.PlayStandUp(sleepPose);
        if (zombieSoundManager == null) return;

        zombieSoundManager.EnableSounds();
        zombieSoundManager.PlayAttack();
    }

    private void HandleWakingUpState()
    {
        wakeClock += Time.deltaTime;
        agent.velocity = Vector3.zero;
        if (wakeClock < zombieAnimatorFacade.GetStandUpTime(sleepPose)) return;

        zombieAnimatorFacade.EndHit();
        Transform attacker = wokenBy;
        StandReady();
        if (attacker != null) NoticeAttacker(attacker);
        if (activeState == State.Wander) StartInvestigating(heardPosition, heardLoud);
    }

    /// <summary>Juz na nogach: od teraz zachowuje sie jak kazdy inny.</summary>
    private void StandReady()
    {
        wakeAt = -1f;
        wokenBy = null;
        SetStateWander();
    }

    /// <summary>Trafiony, gdy lezy albo sie podnosi: nie zatacza sie, tylko szybciej zaczyna wstawac.</summary>
    private void HitWhileDown(Transform attacker)
    {
        if (attacker != null)
        {
            wokenBy = attacker;
            heardPosition = attacker.position;
        }
        heardLoud = true;
        if (activeState == State.Asleep) StartWakingUp();
    }

    private void KillAsleep() => health.TakeDamage(health.CurrentHealth + health.MaxHealth);
}
