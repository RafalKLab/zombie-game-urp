using System;
using UnityEngine;

[RequireComponent(typeof(CharacterCore))]
[RequireComponent(typeof(AiTarget))]
public class CharacterAi : MonoBehaviour, ICharacterController
{
    public bool IsIdle => mainState == MainState.Idle;
    public bool IsDead => mainState == MainState.Dead;
    public bool IsAiSuspended => isAiSuspended;

    /// <summary>Idzie do lozka, spi albo spokojnie wstaje.</summary>
    public bool IsSleeping => mainState == MainState.Sleep;
    public bool IsAsleep => IsSleeping && sleeper != null && sleeper.IsAsleep;
    /// <summary>Od odpoczynku i od budowy mozna odejsc spac, od obrony nie.</summary>
    public bool CanGoToBed => !isDead && !isAiSuspended && (!characterCore.IsOccupied || IsRelaxing)
        && (mainState == MainState.Idle || mainState == MainState.Build);

    /// <summary>Siedzi albo kleczy bez zadania. Kazdy rozkaz moze mu przerwac.</summary>
    private bool IsRelaxing => mainState == MainState.Idle && characterAiStateIdleHelper != null && characterAiStateIdleHelper.IsDown;

    /// <summary>Idzie na wieze, wartuje albo z niej schodzi.</summary>
    public bool IsOnWatch => mainState == MainState.Guard || (IsFighting && stateAfterFight == MainState.Guard);
    /// <summary>Na warte mozna tez kogos obudzic.</summary>
    public bool CanGoOnWatch => CanGoToBed || (!isDead && !isAiSuspended && IsSleeping);

    /// <summary>Idzie w wyznaczone miejsce i nic innego nie robi, np. wyrusza na eksploracje.</summary>
    public bool IsWalking => mainState == MainState.Walk;

    /// <summary>Zaczepiony przez gracza: stoi, patrzy na niego i czeka.</summary>
    public bool IsWaiting => mainState == MainState.Wait;
    /// <summary>Kto spi, wartuje na wiezy, walczy albo ma obok zombie, nie da sie zaczepic.</summary>
    public bool CanWait => !isDead && !isAiSuspended && (!characterCore.IsOccupied || IsRelaxing)
        && (mainState is MainState.Idle or MainState.Build || (mainState == MainState.Defend && hostileAiTarget == null))
        && !waitHelper.IsThreatened();

    /// <summary>Walczy, ucieka albo pilnuje zombie w poblizu.</summary>
    public bool IsFighting => mainState == MainState.Fight;

    [Header("States")]
    [SerializeField] private MainState mainState;

    [Header("Idle Helper")]
    [SerializeField] private CharacterAiStateIdleHelper characterAiStateIdleHelper;

    [Header("Defend Helper")]
    [SerializeField] private CharacterAiStateDefendHelper characterAiStateDefendHelper;

    [Header("Build Helper")]
    [SerializeField] private CharacterAiStateBuildHelper characterAiStateBuildHelper = new();

    [Header("Base")]
    [SerializeField] private BaseManager baseManager;

    private CharacterCore characterCore;
    private AiTarget entityAiTarget;

    private Health hostileTargetHealth;
    private AiTarget hostileAiTarget;
    private bool attackTargetWasSet;

    private PlayableCharacter playableCharacter;

    private bool isAiSuspended = false;
    private bool isDead = false;
    private bool startsAfterStandingUp;
    private MainState lastMainStateBeforeSuspend;

    private Vector3 defendPointPosition;
    private ConstructionSite buildSite;
    private CharacterSleeper sleeper;
    private SleepSpot sleepSpot;
    private CharacterGuard guard;
    private WatchPost watchPost;
    private CharacterAiStateWaitHelper waitHelper;
    private CharacterCore waitPartner;
    private MainState stateAfterWait;
    private Vector3 walkPoint;
    private float walkUntil;
    private Action walkFinished;
    private CharacterFighter fighter;
    private MainState stateAfterFight;

    private enum MainState
    {
        Idle,
        Defend,
        Dead,
        Build,
        Sleep,
        Guard,
        Wait,
        Walk,
        Fight,
    }

    private const float WalkArriveDistance = 1.5f;
    // gdy droga jest zablokowana, nie probuje bez konca
    private const float MaxWalkTime = 60f;

    private void Awake()
    {
        characterCore = GetComponent<CharacterCore>();
        entityAiTarget = GetComponent<AiTarget>();
        playableCharacter = GetComponent<PlayableCharacter>();
        waitHelper = new CharacterAiStateWaitHelper(characterCore);

        lastMainStateBeforeSuspend = MainState.Idle;

        if (characterCore != null)
            characterCore.OnKilled += CharacterCore_OnKilled;
    }

    private void Start()
    {
        SubscribeToActiveCharacterManager();

        hostileAiTarget = null;
        hostileTargetHealth = null;
        attackTargetWasSet = false;

        if (FactionBaseRegistry.Instance != null && entityAiTarget != null)
            baseManager = FactionBaseRegistry.Instance.GetBaseManagerByFaction(entityAiTarget.GetFaction());

        if (baseManager != null)
        {
            if (characterAiStateIdleHelper != null)
                characterAiStateIdleHelper.SetBaseManager(baseManager);

            if (characterAiStateDefendHelper != null)
                characterAiStateDefendHelper.SetBaseManager(baseManager);
        }

        if (!TryGetComponent(out fighter)) fighter = gameObject.AddComponent<CharacterFighter>();
        if (characterAiStateDefendHelper != null) characterAiStateDefendHelper.HoldsFire = fighter.SavesAmmo;

        SetMainState(MainState.Idle);

        // gracz mogl przejac te postac, zanim AI zaczelo sluchac zmian (tak jest na starcie sceny)
        if (characterCore.IsDirectControl) SuspendAiControl();
    }

    private void Update()
    {
        if (isDead) return;
        if (isAiSuspended) return;
        // najpierw musi wstac z lozka, dopiero potem robi cos innego
        if (characterCore.IsInBed && mainState != MainState.Sleep) return;
        if (characterCore.IsClimbing) return;
        // siedzial, gdy dostal rozkaz: najpierw wstaje, a potem zaczyna od poczatku
        if (characterCore.IsSeated && (mainState is MainState.Defend or MainState.Build or MainState.Walk or MainState.Fight))
        {
            startsAfterStandingUp = true;
            return;
        }
        if (startsAfterStandingUp)
        {
            startsAfterStandingUp = false;
            ForceReenterMainState();
        }

        if (mainState == MainState.Fight)
        {
            if (!fighter.Tick()) SetMainState(stateAfterFight);
            return;
        }
        bool canFight = mainState is MainState.Idle or MainState.Build or MainState.Defend or MainState.Wait
            || (mainState == MainState.Guard && guard.IsOnGround);
        if (canFight && fighter.ShouldFight(mainState == MainState.Defend))
        {
            MainState before = mainState == MainState.Wait ? stateAfterWait : mainState;
            stateAfterFight = before is MainState.Defend or MainState.Guard ? before : MainState.Idle;
            SetMainState(MainState.Fight);
            return;
        }

        UpdateCombatTargetAndShooting();

        switch (mainState)
        {
            default:
            case MainState.Idle:
                if (characterAiStateIdleHelper != null)
                    characterAiStateIdleHelper.Tick(characterCore, transform);
                break;

            case MainState.Defend:
                if (characterAiStateDefendHelper != null)
                    characterAiStateDefendHelper.Tick(characterCore, entityAiTarget, transform, ref hostileAiTarget, ref hostileTargetHealth);
                break;

            case MainState.Build:
                if (!characterAiStateBuildHelper.Tick(characterCore, transform)) SetMainState(MainState.Idle);
                break;

            case MainState.Sleep:
                if (!sleeper.IsBusy) SetMainState(MainState.Idle);
                break;

            case MainState.Guard:
                if (!guard.IsBusy) SetMainState(MainState.Idle);
                break;

            case MainState.Wait:
                if (!waitHelper.Tick()) CommandEndWait();
                break;

            case MainState.Walk:
                TickWalk();
                break;

            case MainState.Dead:
                break;
        }
    }

    private void TickWalk()
    {
        if (Vector3.Distance(transform.position, walkPoint) > WalkArriveDistance && Time.time < walkUntil) return;

        Action finished = walkFinished;
        SetMainState(MainState.Idle);
        finished?.Invoke();
    }

    // ===== Commands =====

    public void CommandIdle()
    {
        // walki nie da sie przerwac, wroci do tego po niej
        if (IsFighting)
        {
            stateAfterFight = MainState.Idle;
            fighter.MoveAnchor(false, default);
            return;
        }

        SetMainState(MainState.Idle);
    }

    public void CommandDefendPoint(Transform point)
    {
        if (isDead) return;

        if (point == null) return;
        CommandDefendPoint(point.position);
    }

    public void CommandDefendPoint(Vector3 point)
    {
        if (isDead) return;

        defendPointPosition = point;
        if (IsFighting)
        {
            stateAfterFight = MainState.Defend;
            fighter.MoveAnchor(true, point);
            return;
        }
        SetMainState(MainState.Defend);
    }

    /// <summary>Idzie budowac i sam wraca do odpoczynku, gdy praca sie skonczy. Przyjmuje tylko wolna postac.</summary>
    public void CommandBuild(ConstructionSite site)
    {
        if (isDead || isAiSuspended || !IsIdle || site == null) return;

        buildSite = site;
        SetMainState(MainState.Build);
    }

    public void CommandSleep(SleepSpot spot)
    {
        if (!CanGoToBed || spot == null) return;

        sleepSpot = spot;
        SetMainState(MainState.Sleep);
    }

    /// <summary>Budzi sie i spokojnie wstaje. Potem sam wraca do odpoczynku.</summary>
    public void CommandWakeUp()
    {
        if (IsSleeping) sleeper.GetUp(quick: false);
    }

    /// <summary>Idzie na wieze i wartuje, dopoki nie dostanie CommandEndWatch.</summary>
    public void CommandGuard(WatchPost post)
    {
        if (!CanGoOnWatch || post == null) return;

        watchPost = post;
        SetMainState(MainState.Guard);
    }

    /// <summary>Schodzi z wiezy, a potem sam wraca do odpoczynku.</summary>
    public void CommandEndWatch()
    {
        if (IsFighting)
        {
            if (stateAfterFight == MainState.Guard) stateAfterFight = MainState.Idle;
        }
        else if (IsOnWatch) guard.End();
    }

    /// <summary>Staje i czeka przy tej osobie, dopoki nie dostanie CommandEndWait albo innego rozkazu.</summary>
    public void CommandWait(CharacterCore partner)
    {
        if (!CanWait || partner == null) return;

        waitPartner = partner;
        // kto pilnowal miejsca, potem na nie wraca. Budowniczy sam znajdzie sobie prace
        stateAfterWait = mainState == MainState.Defend ? MainState.Defend : MainState.Idle;
        SetMainState(MainState.Wait);
    }

    public void CommandEndWait()
    {
        if (IsWaiting) SetMainState(stateAfterWait);
    }

    /// <summary>Idzie w to miejsce, a zombie go po drodze nie widza. Finished wola sie na miejscu, a gdy cos mu przerwie, wcale.</summary>
    public void CommandWalk(Vector3 point, Action finished)
    {
        if (!CanGoToBed) return;

        walkPoint = point;
        walkFinished = finished;
        SetMainState(MainState.Walk);
    }

    // ===== Active character suspend/resume =====

    private void SubscribeToActiveCharacterManager()
    {
        if (ActiveCharacterManager.Instance == null) return;
        ActiveCharacterManager.Instance.OnActiveCharacterChanged += ActiveCharacterManager_OnActiveCharacterChanged;
    }

    private void UnsubscribeFromActiveCharacterManager()
    {
        if (ActiveCharacterManager.Instance == null) return;
        ActiveCharacterManager.Instance.OnActiveCharacterChanged -= ActiveCharacterManager_OnActiveCharacterChanged;
    }

    private void ActiveCharacterManager_OnActiveCharacterChanged(object sender, ActiveCharacterManager.OnActiveCharacterChangedEventArgs e)
    {
        if (e.playableCharacter == null)
        {
            ResumeAiControl();
            return;
        }

        if (playableCharacter == null)
            playableCharacter = GetComponent<PlayableCharacter>();

        if (playableCharacter != null && playableCharacter == e.playableCharacter)
        {
            SuspendAiControl();
            return;
        }

        ResumeAiControl();
    }

    public void RefreshBase()
    {
        baseManager = null;

        if (FactionBaseRegistry.Instance != null && entityAiTarget != null)
            baseManager = FactionBaseRegistry.Instance.GetBaseManagerByFaction(entityAiTarget.GetFaction());

        if (baseManager != null)
        {
            if (characterAiStateIdleHelper != null)
                characterAiStateIdleHelper.SetBaseManager(baseManager);

            if (characterAiStateDefendHelper != null)
                characterAiStateDefendHelper.SetBaseManager(baseManager);
        }
    }

    private void SuspendAiControl()
    {
        if (isAiSuspended) return;

        // przejety budowniczy zwalnia miejsce, a po oddaniu sterowania sam znajdzie sobie prace
        // a spiacy sie budzi. Wartownika zastapi ktos inny
        if (mainState is MainState.Build or MainState.Sleep or MainState.Guard or MainState.Wait or MainState.Walk) SetMainState(MainState.Idle);

        // zadnego nowego stanu tu nie zaczyna, cialo juz nalezy do gracza
        if (mainState == MainState.Fight)
        {
            fighter.End();
            mainState = stateAfterFight == MainState.Defend ? MainState.Defend : MainState.Idle;
        }

        if (mainState == MainState.Idle && characterAiStateIdleHelper != null) characterAiStateIdleHelper.Exit();

        lastMainStateBeforeSuspend = mainState;
        isAiSuspended = true;

        hostileAiTarget = null;
        hostileTargetHealth = null;
        attackTargetWasSet = false;

        characterCore.ClearAttackTarget();
        characterCore.ResetPath();
    }

    private void ResumeAiControl()
    {
        if (!isAiSuspended)
            return;

        isAiSuspended = false;

        mainState = lastMainStateBeforeSuspend;

        ForceReenterMainState();
    }

    private void ForceReenterMainState()
    {
        ExitMainState(mainState);
        EnterMainState(mainState);
    }

    // ===== Combat upkeep =====

    private void UpdateCombatTargetAndShooting()
    {
        // --- 0) Check if Core reported a rejected target (one-shot event) ---
        if (characterCore.TryGetRejectedAiTarget(out AiTarget rejected))
        {
            // If Core rejected the same target we are currently trying to use, drop it on AI side
            if (rejected != null && hostileAiTarget == rejected)
            {
                // Drop AI memory of this target so DefendHelper can pick a new one next tick
                characterAiStateDefendHelper.ClearCurrentTarget(ref hostileAiTarget, ref hostileTargetHealth);
                hostileAiTarget = null;
                hostileTargetHealth = null;
                attackTargetWasSet = false;
            }
        }

        // --- 1) Validate current hostile target ---
        bool hasValidHostileTarget =
            hostileAiTarget != null &&
            hostileTargetHealth != null &&
            !hostileTargetHealth.IsDead;

        // If no valid target -> ensure Core is cleared and exit
        if (!hasValidHostileTarget)
        {
            hostileAiTarget = null;
            hostileTargetHealth = null;

            if (attackTargetWasSet)
            {
                characterCore.ClearAttackTarget();
                attackTargetWasSet = false;
            }

            return;
        }

        // --- 2) We have a valid target -> try to set it in Core ---
        characterCore.TrySetAttackTarget(hostileAiTarget, false);
        attackTargetWasSet = true;

        // --- 3) Safety: if Core does not hold the target right after setting it, drop it ---
        // (covers any immediate rejection paths)
        if (!characterCore.HasAttackTarget())
        {
            hostileAiTarget = null;
            hostileTargetHealth = null;
            attackTargetWasSet = false;

            // Also clear helper memory so next detection can pick a different contact
            if (characterAiStateDefendHelper != null)
            {
                characterAiStateDefendHelper.ClearCurrentTarget(ref hostileAiTarget, ref hostileTargetHealth);
            }

            return;
        }

        // --- 4) Core accepted the target -> nothing else to do this frame ---
    }

    public void ClearAttackTarget()
    {
        hostileAiTarget = null;
        hostileTargetHealth = null;
        characterCore.ClearAttackTarget();
        attackTargetWasSet = false;
    }

    public void MoveTo(Vector3 target)
    {
        characterCore.MoveTo(target);
    }

    public void SetAttackTarget(AiTarget target)
    {
        hostileAiTarget = target;
        hostileTargetHealth = target != null ? target.GetComponentInParent<Health>() : null;
        characterCore.SetAttackTarget(target);
        attackTargetWasSet = (target != null);
    }

    // ===== State machine =====

    private void SetMainState(MainState newMainState)
    {
        if (mainState == newMainState)
            return;

        ExitMainState(mainState);
        mainState = newMainState;
        EnterMainState(mainState);
    }

    private void EnterMainState(MainState enteredMainState)
    {
        switch (enteredMainState)
        {
            case MainState.Idle:
                hostileAiTarget = null;
                hostileTargetHealth = null;
                attackTargetWasSet = false;

                characterCore.ClearAttackTarget();
                characterCore.HolsterWeapon();

                // Stop defending order when we go idle
                if (characterAiStateDefendHelper != null)
                    characterAiStateDefendHelper.ClearOrder();

                if (characterAiStateIdleHelper != null)
                    characterAiStateIdleHelper.Enter(characterCore, transform);
                break;

            case MainState.Defend:
                if (characterAiStateDefendHelper != null)
                    characterAiStateDefendHelper.EnterDefendPoint(characterCore, transform, defendPointPosition);
                break;

            case MainState.Build:
                characterCore.HolsterWeapon();
                // bez miejsca przy budowie Tick od razu odda postac do odpoczynku
                if (!characterAiStateBuildHelper.TryEnter(characterCore, buildSite)) characterAiStateBuildHelper.Exit();
                break;

            case MainState.Sleep:
                if (sleeper == null && !TryGetComponent(out sleeper)) sleeper = gameObject.AddComponent<CharacterSleeper>();
                sleeper.TryGoToBed(sleepSpot);
                break;

            case MainState.Guard:
                if (guard == null && !TryGetComponent(out guard)) guard = gameObject.AddComponent<CharacterGuard>();
                guard.Begin(watchPost);
                break;

            case MainState.Wait:
                ClearAttackTarget();
                characterCore.HolsterWeapon();
                waitHelper.Enter(waitPartner);
                break;

            case MainState.Walk:
                ClearAttackTarget();
                characterCore.HolsterWeapon();
                entityAiTarget.IsHidden = true;
                walkUntil = Time.time + MaxWalkTime;
                characterCore.MoveTo(walkPoint);
                break;

            case MainState.Fight:
                ClearAttackTarget();
                fighter.Begin(stateAfterFight == MainState.Defend, defendPointPosition);
                break;

            case MainState.Dead:
                break;
        }
    }

    private void ExitMainState(MainState exitedMainState)
    {
        if (exitedMainState == MainState.Idle && characterAiStateIdleHelper != null) characterAiStateIdleHelper.Exit();
        if (exitedMainState == MainState.Build) characterAiStateBuildHelper.Exit();
        if (exitedMainState == MainState.Sleep) sleeper.GetUp(quick: true);
        if (exitedMainState == MainState.Guard) guard.Stop();
        if (exitedMainState == MainState.Wait) waitHelper.Exit();
        if (exitedMainState == MainState.Fight) fighter.End();
        if (exitedMainState == MainState.Walk)
        {
            entityAiTarget.IsHidden = false;
            characterCore.ResetPath();
        }
    }

    // np. napad albo scena testowa zabiera cialo w srodku walki
    private void OnDisable()
    {
        if (mainState != MainState.Fight) return;

        mainState = stateAfterFight;
        fighter.End();
    }

    // osoba, ktora wyszla z bazy, znika ze sceny zywa
    private void OnDestroy() => UnsubscribeFromActiveCharacterManager();

    private void CharacterCore_OnKilled(object sender, EventArgs e)
    {
        isDead = true;

        UnsubscribeFromActiveCharacterManager();

        if (characterCore != null)
            characterCore.OnKilled -= CharacterCore_OnKilled;

        // Clear combat state
        hostileAiTarget = null;
        hostileTargetHealth = null;
        attackTargetWasSet = false;

        // Optional: clear defend order
        if (characterAiStateDefendHelper != null)
            characterAiStateDefendHelper.ClearOrder();

        characterAiStateBuildHelper.Exit();
        if (fighter != null) fighter.End();

        mainState = MainState.Dead;
        enabled = false;
    }
}