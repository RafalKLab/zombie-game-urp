using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(ZombieAnimatorFacade))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(AiTarget))]
public partial class ZombieAi : MonoBehaviour, IStealthVictim
{
    [Header("Debug")]
    [SerializeField] bool debugFreeze = false;

    [SerializeField] EnemyTypeSO enemyTypeSO;
    [SerializeField] private LayerMask targetableMask;
    [SerializeField] private ZombieAnimatorFacade zombieAnimatorFacade;

    private Faction entityFaction;

    private NavMeshAgent agent;

    private State activeState;

    private float idleTimer = 0f;
    private bool isIdling = false;
    private bool turnsWhileIdle;

    private float detectionTimer = 0;

    private float chaseDistanceCheckCooldown = 0.5f; // dwa razy na sekunde
    private float chaseDistanceCheckTimer = 0;

    private float attackCooldownTimer;

    private Transform chaseTarget;
    private Health chaseTargetHealth;

    private Health health;
    private float deathDelay = 0.1f;

    private bool isAttacking;
    private bool isDeathAnimationPlayed = false;
    private float deathTimer = 0f;
    private float deathTimerMax = 10f;

    private ZombieSoundManager zombieSoundManager;

    // cios bronia biala: ogluszenie i odepchniecie
    private const float PushTime = 0.22f;
    private const float AttackDelayAfterStagger = 0.25f;
    private float staggerTimer;
    private Vector3 pushVelocity;
    private float pushTimer;
    private float hitFreeze;
    private bool fallBackwards;
    private bool fallForward;
    private float fallForwardStart = 0.95f;

    // pociski: kazdy szarpie i zwalnia, a kilka szybko po sobie zatrzymuje
    private const float BulletSlowTime = 0.3f;
    private const float BulletSlow = 0.45f;
    private const float BulletStagger = 0.45f;
    private const float BulletPainToStagger = 50f;
    private const float BulletPainFade = 50f;
    private const float BulletStaggerPause = 1f;
    private const float LegPain = 2.5f;
    private float bulletPain;
    private float bulletSlowTimer;
    private float nextBulletStagger;

    private bool heldForStealth;
    private bool parried;

    // nowe ataki (EnemyTypeSO, Attacks)
    private const float AttackTurnSpeed = 300f;
    // tuz przed ciosem juz nie skreca, wtedy mozna zejsc z drogi
    private const float AttackAimLock = 0.12f;
    private const float AttackKeepDistance = 0.95f;
    private const float ChaseRepathTime = 0.2f;
    private const float HouseWallSearch = 10f;
    private ZombieAttack currentAttack;
    // cel jest w domu, wiec mozna tylko stac pod sciana
    private bool targetInHouse;
    private float attackClock;
    private int nextHit;
    private float chaseSpeed;

    public bool IsStaggered => staggerTimer > 0f;
    /// <summary>Ogluszony idealnym blokiem gracza.</summary>
    public bool IsParried => parried && IsStaggered;
    private bool HasNewAttacks => enemyTypeSO.attacks != null && enemyTypeSO.attacks.Length > 0;

    private enum State {
        Wander,
        Investigate,
        Chase,
        Dead,
        Asleep,
        WakingUp,
        Lured,
        KnockedDown,
    }

    private void Awake()
    {
        health = GetComponent<Health>();
        health.Initialize(enemyTypeSO.maxHealth);

        agent = GetComponent<NavMeshAgent>();
        agent.speed = enemyTypeSO.wanderSpeed;
        // dom jest tylko dla ludzi
        agent.areaMask &= ~HouseArea.Mask;
        activeState = State.Wander;
        chaseSpeed = enemyTypeSO.chaseSpeed * (1f + UnityEngine.Random.Range(-enemyTypeSO.chaseSpeedSpread, enemyTypeSO.chaseSpeedSpread));

        entityFaction = GetComponent<AiTarget>().GetFaction();

        attackCooldownTimer = 0f;
        detectionTimer = UnityEngine.Random.Range(0f, SightInterval);

        zombieSoundManager = GetComponent<ZombieSoundManager>();
        if (zombieSoundManager != null)
            zombieSoundManager.EnableSounds();
    }

    private void Start()
    {
        if (startsAsleep && activeState == State.Wander) FallAsleep();
    }

    private void OnEnable()
    {
        health.OnDied += Health_OnDied;
        Noise.OnNoise += HearNoise;

        zombieAnimatorFacade.AttackHit += ZombieAnimatorFacade_AttackHit;
        zombieAnimatorFacade.AttackEnd += ZombieAnimatorFacade_AttackEnd;
        // wylaczony i wlaczony Animator zaczyna od stania
        if (activeState == State.Asleep) FallAsleep();
        if (IsKnockedDown) zombieAnimatorFacade.PlaySleep(KnockdownPose, 0f);
    }

    private void OnDisable()
    {
        health.OnDied -= Health_OnDied;
        Noise.OnNoise -= HearNoise;
        LeaveLure();

        zombieAnimatorFacade.AttackHit -= ZombieAnimatorFacade_AttackHit;
        zombieAnimatorFacade.AttackEnd -= ZombieAnimatorFacade_AttackEnd;
    }


    private void Update()
    {
        if (heldForStealth) return;
        if (UpdateMeleeHit()) return;
        if (debugFreeze) return;
        UpdateBulletPain();
        UpdateHearing();
        if (lure != null && activeState != State.Lured) LeaveLure();

        switch (activeState)
        {
            default:
            case State.Wander:
                HandleWanderState();
                break;
            case State.Investigate:
                HandleInvestigateState();
                break;
            case State.Chase:
                HandleChaseState();
                break;
            case State.Dead:
                HandleDeadState();
                break;
            case State.Asleep:
                HandleAsleepState();
                break;
            case State.WakingUp:
                HandleWakingUpState();
                break;
            case State.Lured:
                HandleLuredState();
                break;
            case State.KnockedDown:
                HandleKnockedDownState();
                break;
        }

        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Trafienie bronia biala: przerywa atak, oglusza i odpycha. Wolac po TakeDamage,
    /// wtedy mocny cios, ktory zabil, przewraca na plecy.
    /// </summary>
    public void TakeMeleeHit(Vector3 push, float staggerTime, float freeze, bool heavy, Transform attacker, bool inFace = false)
    {
        if (IsDefenceless) KillAsleep();
        if (diedLying) return;
        if (IsDown)
        {
            HitWhileDown(attacker);
            return;
        }

        pushVelocity = push / PushTime;
        pushTimer = PushTime;
        hitFreeze = freeze;
        zombieAnimatorFacade.Freeze(freeze);

        if (health.IsDead)
        {
            fallBackwards = heavy;
            return;
        }

        CancelAttack();
        if (activeState == State.WakingUp) StandReady();
        staggerTimer = Mathf.Max(staggerTimer, staggerTime);
        zombieAnimatorFacade.PlayHit(staggerTimer, inFace);

        // uderzony od tylu tez rusza na napastnika
        NoticeAttacker(attacker);
    }

    // ===== Pociski =====

    /// <summary>Trafienie pociskiem, po TakeDamage. Trafiony od razu rusza na strzelca.</summary>
    public void TakeBulletHit(Vector3 direction, float damage, bool leg, Transform shooter)
    {
        if (diedLying) return;
        if (IsDown)
        {
            HitWhileDown(shooter);
            return;
        }

        Vector3 flat = new Vector3(direction.x, 0f, direction.z).normalized;
        Vector3 push = flat * Mathf.Clamp(damage * 0.0015f, 0.03f, 0.5f);
        pushVelocity = push / PushTime;
        pushTimer = PushTime;

        if (health.IsDead)
        {
            // pada w te strone, w ktora lecial pocisk
            fallForward = Vector3.Dot(transform.forward, flat) > 0f;
            fallBackwards = !fallForward;
            return;
        }

        bulletSlowTimer = BulletSlowTime;
        bulletPain += damage * (leg ? LegPain : 1f);
        if (bulletPain >= BulletPainToStagger && Time.time >= nextBulletStagger)
        {
            bulletPain = 0f;
            nextBulletStagger = Time.time + BulletStagger + BulletStaggerPause;
            TakeMeleeHit(push * 2f, BulletStagger, 0f, false, shooter);
        }
        else NoticeAttacker(shooter);
    }

    private void UpdateBulletPain()
    {
        bulletPain = Mathf.MoveTowards(bulletPain, 0f, BulletPainFade * Time.deltaTime);
        if (bulletSlowTimer <= 0f) return;

        bulletSlowTimer -= Time.deltaTime;
        if (activeState == State.Chase) agent.speed = bulletSlowTimer > 0f ? chaseSpeed * BulletSlow : chaseSpeed;
    }

    private void NoticeAttacker(Transform attacker)
    {
        if (debugFreeze || activeState == State.Chase || activeState == State.WakingUp || attacker == null || !attacker.TryGetComponent(out Health attackerHealth)) return;

        chaseTarget = attacker;
        chaseTargetHealth = attackerHealth;
        SetStateChase();
    }

    // ===== Ciche zabojstwo =====

    public bool CanBeStealthKilledBy(CharacterCore attacker)
    {
        // lezacego nie da sie zlapac od tylu, ale spiacego zabija zwykly cios
        return !health.IsDead && !heldForStealth && !IsDown && activeState != State.WakingUp && chaseTarget != attacker.transform;
    }

    public void HoldForStealth(bool held)
    {
        heldForStealth = held;
        if (health.IsDead || !agent.isOnNavMesh) return;

        CancelAttack();
        agent.isStopped = held;
        if (held) agent.velocity = Vector3.zero;
    }

    public void KillByStealth(float fallStart)
    {
        fallForwardStart = fallStart;
        heldForStealth = false;
        fallForward = true;
        health.TakeDamage(health.CurrentHealth + health.MaxHealth);
    }

    // ===== Nowe ataki =====

    /// <summary>Losuje atak pasujacy do odleglosci: z bliska zamach albo dwa ciosy, z dalszej rzut na gracza.</summary>
    private bool TryStartNewAttack(float distance)
    {
        if (!IsAttackCooldownReady() || chaseTargetHealth == null || chaseTargetHealth.IsDead) return false;

        float total = 0f;
        foreach (ZombieAttack attack in enemyTypeSO.attacks)
            if (distance >= attack.minDistance && distance <= attack.maxDistance) total += attack.weight;
        if (total <= 0f) return false;

        float pick = UnityEngine.Random.Range(0f, total);
        foreach (ZombieAttack attack in enemyTypeSO.attacks)
        {
            if (distance < attack.minDistance || distance > attack.maxDistance) continue;

            currentAttack = attack;
            pick -= attack.weight;
            if (pick <= 0f) break;
        }

        isAttacking = true;
        attackClock = currentAttack.startTime;
        nextHit = 0;
        agent.isStopped = true;
        agent.ResetPath();
        zombieAnimatorFacade.PlayAttackState(currentAttack);
        if (zombieSoundManager != null) zombieSoundManager.PlayAttack();
        return true;
    }

    private void UpdateNewAttack()
    {
        ZombieAttack attack = currentAttack;
        attackClock += Time.deltaTime * attack.speed;

        Vector3 toTarget = chaseTarget.position - transform.position;
        toTarget.y = 0f;

        bool hitsLeft = nextHit < attack.hitTimes.Length;
        if (hitsLeft && toTarget.sqrMagnitude > 0.01f && attackClock < attack.hitTimes[nextHit] - AttackAimLock * attack.speed)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(toTarget), AttackTurnSpeed * Time.deltaTime);
        }

        agent.velocity = Vector3.zero;
        if (hitsLeft && attack.lungeSpeed > 0f && toTarget.magnitude > AttackKeepDistance && agent.isOnNavMesh)
            agent.Move(transform.forward * (attack.lungeSpeed * Time.deltaTime));

        if (hitsLeft && attackClock >= attack.hitTimes[nextHit])
        {
            nextHit++;
            NewAttackHit(attack, toTarget);
            // idealny blok przerwal atak
            if (currentAttack == null) return;
        }

        if (attackClock >= attack.endTime) EndNewAttack();
    }

    private void NewAttackHit(ZombieAttack attack, Vector3 toTarget)
    {
        if (chaseTargetHealth == null || chaseTargetHealth.IsDead || HouseArea.IsInside(chaseTarget.position)) return;
        if (toTarget.magnitude > attack.reach) return;
        if (toTarget.magnitude > 0.4f && Vector3.Angle(transform.forward, toTarget) > attack.arc * 0.5f) return;

        if (!chaseTargetHealth.TryGetComponent(out CharacterCore character))
        {
            chaseTargetHealth.TakeDamage(attack.damage);
            return;
        }

        Vector3 direction = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : transform.forward;
        MeleeStrikeResult result = character.ReceiveMeleeStrike(new MeleeStrike
        {
            attacker = transform,
            damage = attack.damage,
            push = direction * attack.push,
            stun = attack.stun,
            blockCost = attack.blockCost,
        });

        if (result != MeleeStrikeResult.Parried) return;

        MeleeBlock block = character.IsMeleeInHand && character.MeleeType != null ? character.MeleeType.block
            : UnarmedStyleSO.Current != null ? UnarmedStyleSO.Current.skilledBlock : null;
        TakeMeleeHit(-direction * 0.8f, block != null ? block.parryStun : 2f, 0.1f, false, null);
        parried = true;
    }

    private void EndNewAttack()
    {
        currentAttack = null;
        isAttacking = false;
        agent.isStopped = false;
        chaseDistanceCheckTimer = 0f;
        attackCooldownTimer = UnityEngine.Random.Range(enemyTypeSO.attackPause.x, enemyTypeSO.attackPause.y);
        zombieAnimatorFacade.EndHit();

        if (chaseTargetHealth == null || chaseTargetHealth.IsDead) SetStateWander();
    }

    /// <summary>Zwraca true, gdy zombie jest ogluszone i nic innego nie robi.</summary>
    private bool UpdateMeleeHit()
    {
        if (hitFreeze > 0f)
        {
            hitFreeze -= Time.deltaTime;
            return activeState != State.Dead;
        }

        if (pushTimer > 0f)
        {
            pushTimer -= Time.deltaTime;
            // na poczatku szybko, na koncu wolno; razem dokladnie tyle metrow, ile ma cios
            float strength = 2f * Mathf.Clamp01(pushTimer / PushTime);
            if (agent.isOnNavMesh) agent.Move(pushVelocity * (strength * Time.deltaTime));
        }

        if (staggerTimer <= 0f || activeState == State.Dead) return false;

        staggerTimer -= Time.deltaTime;
        if (agent.isOnNavMesh) agent.isStopped = true;
        agent.velocity = Vector3.zero;

        if (staggerTimer <= 0f)
        {
            parried = false;
            if (agent.isOnNavMesh) agent.isStopped = false;
            attackCooldownTimer = Mathf.Max(attackCooldownTimer, AttackDelayAfterStagger);
            zombieAnimatorFacade.EndHit();
        }

        return true;
    }

    private void HandleWanderState()
    {
        if (TrySpotTarget()) return;

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("[EnemyAi] Agent is NOT on NavMesh!");
            return;
        }

        if (isIdling)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                isIdling = false;
                agent.isStopped = false;
            }
            else
            {
                if (turnsWhileIdle) LookAround(IdleTurnSpeed, true);
                return;
            }
        }

        if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            if (UnityEngine.Random.value < 0.4f)
            {
                isIdling = true;
                idleTimer = UnityEngine.Random.Range(enemyTypeSO.idleTimeMin, enemyTypeSO.idleTimeMax);
                turnsWhileIdle = UnityEngine.Random.value < enemyTypeSO.idleTurnChance;
                StartLookAround(UnityEngine.Random.Range(0.3f, 1.2f));
                agent.ResetPath();
                agent.isStopped = true;

                return;
            }

            if (TryGetRandomPointOnNavMesh(transform.position, enemyTypeSO.wanderRadius, out Vector3 point))
            {
                agent.isStopped = false;
                agent.speed = enemyTypeSO.wanderSpeed;
                agent.SetDestination(point);
            }
        }

    }

    private void HandleChaseState()
    {

        if (chaseTarget == null)
        {
            SetStateWander();

            return;
        }

        if (!TryGetTargetSqrDistance(out float sqrTargetDistance))
        {
            SetStateWander();

            return;
        }

        // uciekl za daleko albo schowal sie: idzie tam, gdzie ostatnio go widzialo lub slyszalo
        bool tracked = KeepsTrackOfTarget();
        if (currentAttack == null && !isAttacking && (!tracked || !IsTargetInDetectRange(sqrTargetDistance)))
        {
            StartInvestigating(lastSensedPosition, true);

            return;
        }

        if (currentAttack != null)
        {
            UpdateNewAttack();
            return;
        }

        if (isAttacking)
        {
            agent.isStopped = true;
            agent.ResetPath();
            return;
        }

        if (targetInHouse)
        {
            WaitOutsideHouse();
            return;
        }

        if (HasNewAttacks && TryStartNewAttack(Mathf.Sqrt(sqrTargetDistance))) return;

        if (IsTargetInAttackRange(sqrTargetDistance))
        {
            agent.isStopped = true;
            agent.ResetPath();

            if (HasNewAttacks) FaceTarget();
            else if (IsAttackCooldownReady() && chaseTargetHealth != null && !isAttacking)
            {

                // check before attack
                if (chaseTargetHealth.IsDead)
                {
                    SetStateWander();

                    return;
                }

                StartAttack();
            }

            // dont chase because we are in attack range
            return; 
        }

        if (agent.isStopped)
        {
            agent.isStopped = false;
            chaseDistanceCheckTimer = 0f;
        }

        if (chaseDistanceCheckTimer <= 0f)
        {
            agent.SetDestination(chaseTarget.position);
            chaseDistanceCheckTimer = HasNewAttacks ? ChaseRepathTime : chaseDistanceCheckCooldown;
        }
        else
        {
            chaseDistanceCheckTimer -= Time.deltaTime;
        }
    }

    /// <summary>Podchodzi pod sciane najblizej celu i stoi tam przodem do niego. Przez sciane nie bije.</summary>
    private void WaitOutsideHouse()
    {
        agent.isStopped = false;
        chaseDistanceCheckTimer -= Time.deltaTime;
        if (chaseDistanceCheckTimer <= 0f)
        {
            chaseDistanceCheckTimer = chaseDistanceCheckCooldown;
            if (!WatchPost.TryGetSiegePoint(chaseTarget.position, transform.position, out Vector3 goal)) goal = chaseTarget.position;
            if (NavMesh.SamplePosition(goal, out NavMeshHit hit, HouseWallSearch, agent.areaMask)) agent.SetDestination(hit.position);
        }

        if (!agent.pathPending && agent.velocity.sqrMagnitude < 0.05f) FaceTarget();
    }

    private void HandleDeadState()
    {
        if (!isDeathAnimationPlayed)
        {
            if (diedLying) zombieAnimatorFacade.PlaySleep(sleepPose, 0.35f);
            else if (knockedOut) zombieAnimatorFacade.PlayDeathKnockedOut();
            else if (fallForward) zombieAnimatorFacade.PlayDeathForward(fallForwardStart);
            else if (fallBackwards) zombieAnimatorFacade.PlayDeathBackwards();
            else zombieAnimatorFacade.PlayDeath();
            isDeathAnimationPlayed = true;
        }

        if (deathTimer >= deathTimerMax)
        {
            Destroy(gameObject);
        }

        deathTimer += Time.deltaTime;
    }

    private bool TryGetRandomPointOnNavMesh(Vector3 center, float radius, out Vector3 result)
    {
        // try more times to not get invalid position
        for (int i = 0; i < 10; i++)
        {
            Vector3 random = center + UnityEngine.Random.insideUnitSphere * radius;
            if (NavMesh.SamplePosition(random, out NavMeshHit hit, 2f, agent.areaMask))
            {
                result = hit.position;

                return true;
            }
        }


        result = center;

        return false;
    }

    //private void OnDrawGizmosSelected()
    //{
    //    if (enemyTypeSO == null) return;

    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, enemyTypeSO.detectRadius);

    //    Gizmos.color = Color.green;
    //    Gizmos.DrawWireSphere(transform.position, enemyTypeSO.wanderRadius);

    //    Gizmos.color = Color.blue;
    //    Gizmos.DrawWireSphere(transform.position, enemyTypeSO.attackRange);
    //}

    private void SetStateWander()
    {
        CancelAttack();
        isIdling = false;
        agent.isStopped = false;

        agent.ResetPath();
        agent.speed = enemyTypeSO.wanderSpeed;
        chaseTarget = null;
        chaseTargetHealth = null;
        activeState = State.Wander;
        if (zombieSoundManager != null) zombieSoundManager.SetChasing(false);
    }

    private void FaceTarget()
    {
        Vector3 toTarget = chaseTarget.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude < 0.01f) return;

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, Quaternion.LookRotation(toTarget), AttackTurnSpeed * Time.deltaTime);
    }

    private void SetStateChase()
    {
        SenseTarget(chaseTarget.position);
        targetInHouse = HouseArea.IsInside(chaseTarget.position);
        reactAt = -1f;
        isIdling = false;
        agent.isStopped = false;

        agent.speed = chaseSpeed;
        if (zombieSoundManager != null) zombieSoundManager.SetChasing(true);
        agent.SetDestination(chaseTarget.position);
        chaseDistanceCheckTimer = chaseDistanceCheckCooldown;
        activeState = State.Chase;
    }

    private void SetStateDead()
    {
        diedLying = IsDown;
        CancelAttack();
        isIdling = false;
        agent.isStopped = false;
        agent.ResetPath();
        chaseTarget = null;
        chaseTargetHealth = null;
        activeState = State.Dead;

        if (zombieSoundManager != null)
            zombieSoundManager.DisableSounds();
    }

    private bool TryGetTargetSqrDistance(out float sqrTargetDistance)
    {
        sqrTargetDistance = 0f;
        if (chaseTarget == null) return false;

        Vector3 delta = chaseTarget.position - transform.position;
        delta.y = 0f;

        sqrTargetDistance = delta.sqrMagnitude;
        return true;
    }

    private bool IsTargetInDetectRange(float sqrTargetDistance)
    {
        // raz zauwazonego goni dalej niz go zobaczyl
        float radius = Mathf.Max(enemyTypeSO.detectRadius, enemyTypeSO.loseRadius);
        float detectSqr = radius * radius;
        return sqrTargetDistance <= detectSqr;
    }

    private bool IsTargetInAttackRange(float sqrTargetDistance)
    {
        float attackSqr = enemyTypeSO.attackRange * enemyTypeSO.attackRange;
        return sqrTargetDistance <= attackSqr;
    }

    private bool IsAttackCooldownReady()
    {
        return attackCooldownTimer <= 0;
    }

    private void Health_OnDied(object sender, System.EventArgs e)
    {
        SetStateDead();
    }

    private IEnumerator HandleDeath()
    {
        yield return new WaitForSeconds(deathDelay);

        Destroy(gameObject);
    }

    private void StartAttack()
    {

        if (chaseTargetHealth == null) return;

        if (chaseTargetHealth.IsDead)
        {
            SetStateWander();
            return;
        }

        isAttacking = true;
        agent.isStopped = true;

        zombieAnimatorFacade.PlayAttack();
    }

    private void ZombieAnimatorFacade_AttackHit()
    {
        // nowe ataki maja wlasny zegar, zdarzenia z klipu sa dla starego ciosu
        if (!isAttacking || currentAttack != null) return;

        if (chaseTargetHealth != null && !chaseTargetHealth.IsDead && !HouseArea.IsInside(chaseTarget.position))
        {
            float hitRange = enemyTypeSO.attackRange + enemyTypeSO.attackRangeBonus;
            float hitSqr = hitRange * hitRange;

            if (TryGetTargetSqrDistance(out float sqrDist) && sqrDist <= hitSqr)
            {
                chaseTargetHealth.TakeDamage(enemyTypeSO.attackDamage);
            }
        }
    }

    private void ZombieAnimatorFacade_AttackEnd()
    {
        if (!isAttacking || currentAttack != null) return;
        EndAttack();
    }

    private void EndAttack()
    {
        isAttacking = false;
        agent.isStopped = false;

        attackCooldownTimer = enemyTypeSO.attackCooldown;

        if (chaseTargetHealth == null || chaseTargetHealth.IsDead)
            SetStateWander();
    }

    private void CancelAttack()
    {
        isAttacking = false;
        currentAttack = null;

        if (agent != null)
            agent.isStopped = false;
    }

    private Collider[] GetHitsSortedByDistance(Vector3 origin, float radius, LayerMask mask)
    {
        var hits = Physics.OverlapSphere(origin, radius, mask);

        Array.Sort(hits, (a, b) =>
        {
            float da = (a.transform.position - origin).sqrMagnitude;
            float db = (b.transform.position - origin).sqrMagnitude;
            return da.CompareTo(db);
        });

        return hits;
    }
}
