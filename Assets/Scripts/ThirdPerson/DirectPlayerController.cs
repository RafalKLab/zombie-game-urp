using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Bezposrednie sterowanie wybrana postacia: WASD, kamera third person, celownik, bron pod 1/2/3.
/// Stare sterowanie kliknieciem (MovementHandler, AttackHandler) zostaje w projekcie.
/// Zeby do niego wrocic, wylacz ten komponent, a tamte dwa wlacz.
/// </summary>
public class DirectPlayerController : MonoBehaviour
{
    private enum Held { None, Pistol, Rifle, Melee }

    [Header("References")]
    [SerializeField] private CinemachineCamera thirdPersonCamera;
    [SerializeField] private CinemachineThirdPersonFollow thirdPersonFollow;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private GameObject crosshair;
    [Tooltip("Okno ekwipunku. Gdy jest otwarte, kursor jest wolny, a postac stoi.")]
    [SerializeField] private GameObject inventoryPanel;

    [Header("Movement")]
    [Tooltip("Lekki bieg, domyslne tempo.")]
    [SerializeField] private float runSpeed = 4.2f;
    [Tooltip("Chod. Ctrl przelacza miedzy biegiem a chodem.")]
    [SerializeField] private float walkSpeed = 2f;
    [Tooltip("Sprint z wcisnietym Shift.")]
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float aimMoveSpeed = 2f;
    [Tooltip("Chod w kucki. C kuca i wstaje, sprint tez wstaje.")]
    [SerializeField] private float crouchSpeed = 1.6f;
    [SerializeField] private float crouchAimSpeed = 1.2f;
    [Tooltip("Tyle sekund po strzale albo zwyklym ciosie kucajacy nie jest ukryty.")]
    [SerializeField] private float noiseTime = 1.5f;
    [SerializeField] private float acceleration = 20f;

    [Header("Noise (z ilu metrow slysza zombie)")]
    [Tooltip("Chod i kucanie sa bezglosne. Halas strzalu jest w WeaponTypeSO.")]
    [SerializeField] private float sprintNoise = 18f;
    [SerializeField] private float runNoise = 8f;
    [Tooltip("Zwykle ciosy. Ciche zabojstwo jest bezglosne.")]
    [SerializeField] private float meleeNoise = 6f;
    [SerializeField] private float turnSpeed = 720f;

    [Header("Camera")]
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float aimSensitivityMultiplier = 0.6f;
    [SerializeField] private float minPitch = -35f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private float pivotHeight = 1.5f;
    [SerializeField] private float crouchPivotHeight = 1.05f;
    [SerializeField] private float normalDistance = 3.6f;
    [SerializeField] private float armedDistance = 2.6f;
    [SerializeField] private float aimDistance = 1.5f;
    [SerializeField] private float normalFov = 60f;
    [SerializeField] private float aimFov = 45f;
    [SerializeField] private float sprintDistance = 4f;
    [SerializeField] private float sprintFov = 68f;
    [SerializeField] private float cameraBlendSpeed = 8f;
    [Tooltip("Wymiana rzeczy z druga osoba: kamera podjezdza blizej i w bok, zeby okno plecakow nie zaslanialo rozmowcy.")]
    [SerializeField] private float transferDistance = 2.3f;
    [SerializeField] private float transferFov = 45f;
    [SerializeField] private float transferShoulder = -1.3f;
    [SerializeField] private float transferBlendSpeed = 4f;
    [SerializeField] private int activeCameraPriority = 50;

    [Header("Shooting")]
    [Tooltip("Mnoznik rozrzutu przy strzelaniu bez celowania.")]
    [SerializeField] private float hipFireSpread = 2.5f;
    [Tooltip("Mnoznik rozrzutu przy celowaniu prawym przyciskiem.")]
    [SerializeField] private float aimedSpread = 0.5f;
    [Tooltip("Jak dlugo po strzale postac trzyma bron w gorze.")]
    [SerializeField] private float keepAimAfterShot = 0.8f;
    [Tooltip("Wysokosc barkow, od ktorej liczy sie kat celowania w gore i w dol.")]
    [SerializeField] private float shoulderHeight = 1.4f;
    [SerializeField] private float crouchShoulderHeight = 0.95f;

    [Header("Recoil")]
    [Tooltip("Mnoznik odrzutu przy celowaniu. Sila odrzutu kazdej broni jest w jej WeaponTypeSO.")]
    [SerializeField] private float aimedRecoil = 0.7f;
    [Tooltip("Ile po ostatnim strzale celownik zaczyna wracac.")]
    [SerializeField] private float recoilRecoveryDelay = 0.15f;

    [Header("Building")]
    [Tooltip("Jak daleko od sciany staje postac, zeby mlotek w nia trafial.")]
    [SerializeField] private float buildDistance = 0.55f;

    [Header("Rozgladanie sie glowa (gdy postac stoi)")]
    [Tooltip("Jak mocno glowa idzie za wzrokiem: 1 = dokladnie tam, gdzie patrzysz.")]
    [SerializeField, Range(0f, 1f)] private float headFollow = 0.7f;
    [Tooltip("Ile z ruchu glowy zabiera wzrok, a ile zostaje animacji (rozgladanie sie w idle).")]
    [SerializeField, Range(0f, 1f)] private float headLookWeight = 0.85f;
    [SerializeField] private float maxHeadYaw = 60f;
    [SerializeField] private float maxHeadPitch = 30f;
    [Tooltip("Od tego kata miedzy cialem a kamera glowa zaczyna wracac do przodu, a przy drugim patrzy juz neutralnie.")]
    [SerializeField] private float headNeutralFrom = 100f;
    [SerializeField] private float headNeutralAt = 140f;

    private const float NoiseInterval = 0.4f;
    private const float RecoilKickSpeed = 30f;
    // zwykle pochylenie kamery za plecami: wtedy glowa patrzy prosto
    private const float RestPitch = 12f;
    private const float RaiseWeaponTime = 0.15f;
    private const float AnimationTimeout = 2f;
    private const float MeleeKickRecovery = 12f;
    // po chwycie broni animacja jeszcze chwile opuszcza reke
    private const float FinishDrawTime = 0.3f;
    // gdy cos blokuje dojscie do sciany, postac buduje stamtad, gdzie stoi
    private const float BuildApproachTime = 1.2f;

    private PlayableCharacter character;
    private CharacterCore core;
    private Interactor interactor;
    private CharacterAnimatorFacade animatorFacade;

    private float yaw;
    private float pitch;
    private Vector3 velocity;

    // odrzut: x = w bok, y = w gore
    private Vector2 recoil;
    private Vector2 pendingRecoil;
    private float recoilRecovery;
    private float lastShotTime;

    private float normalShoulder;

    private float ViewYaw => yaw + recoil.x;
    private float ViewPitch => Mathf.Clamp(pitch - recoil.y, minPitch - 10f, maxPitch);

    private Held wanted = Held.None;
    private bool weaponRaised;
    private float raisedSince;
    private float keepRaisedUntil;
    private float handChangeStarted = -1f;
    private bool drawingRanged;
    private WeaponItemSO lastRanged;

    // nowe ciosy (seria i mocny); meleeAttacking to stary cios: noz i rozbijanie mebli pod E
    private PlayerMeleeCombat combat;
    // gole rece i kopniaki
    private PlayerUnarmedCombat unarmed;
    private PlayerMeleeDefense defense;
    private PlayerStealthKill stealth;
    // klikniecie, ktore zaczelo ciche zabojstwo, nie moze potem wywolac zwyklego ciosu
    private bool stealthClick;
    private bool Swinging => meleeAttacking || (combat != null && combat.IsAttacking) || (unarmed != null && unarmed.IsAttacking);
    private bool HandsFree => wanted == Held.None && !core.IsRangedInHand && !core.IsMeleeInHand && !core.IsMeleeChanging && !core.IsRangedChanging;
    private bool Attacking => Swinging || (stealth != null && stealth.IsActive);
    private bool meleeAttacking;
    private float meleeAttackStarted;
    private float nextMeleeTime;
    // F przy meblu do rozbicia: wyciagnij bron biala i uderz w niego
    private Transform demolishTarget;

    // przytrzymane E przy placu budowy
    private CharacterBuilder builder;
    private ConstructionSite buildSite;
    private float buildApproachStarted;

    // przelacznik: zostaje do nastepnego wcisniecia
    private bool walking;
    private bool crouching;
    private float noisyUntil;
    private float nextNoise;
    private Vector3 previousPosition;
    private float currentPivotHeight;
    private AiTarget myTarget;
    private bool sprinting;
    private CharacterStamina stamina;
    // kondycja sie skonczyla: do nastepnego sprintu trzeba puscic Shift
    private bool sprintSpent;
    // cyfra wcisnieta od ostatniej klatki, do listy akcji
    private int pressedSlot = -1;
    private bool cursorLockedByMe;

    /// <summary>Scenka: postac sama idzie prosto, a kamera stoi za plecami.</summary>
    public bool AutoWalk { get; set; }

    private PlayableCharacter sceneCharacter;

    /// <summary>Scenka prowadzi postac sama. Po niej gracz dostaje ja z powrotem, z kamera za plecami.</summary>
    public void SetScene(bool playing)
    {
        if (playing)
        {
            if (character == null) return;

            sceneCharacter = character;
            Release();
            // bez tego przejelaby ja AI
            sceneCharacter.GetCharacterCore().SetDirectControl(true);
        }
        else if (sceneCharacter != null)
        {
            Take(sceneCharacter);
            sceneCharacter = null;
        }
    }

    private static InputActions.CharacterActions Controls => GameInput.Instance.Character;

    private void Start()
    {
        normalShoulder = thirdPersonFollow.ShoulderOffset.x;
        GameInput.Instance.OnInteractActionSlot += GameInput_OnInteractActionSlot;
        ActiveCharacterManager.Instance.OnActiveCharacterChanged += OnActiveCharacterChanged;
        ReleaseCamera();
    }

    private void OnDestroy()
    {
        if (GameInput.Instance != null)
            GameInput.Instance.OnInteractActionSlot -= GameInput_OnInteractActionSlot;

        if (ActiveCharacterManager.Instance != null)
            ActiveCharacterManager.Instance.OnActiveCharacterChanged -= OnActiveCharacterChanged;

        Release();
    }

    private void OnActiveCharacterChanged(object sender, ActiveCharacterManager.OnActiveCharacterChangedEventArgs e)
    {
        Release();
        if (e.playableCharacter != null) Take(e.playableCharacter);
    }

    private void Take(PlayableCharacter newCharacter)
    {
        character = newCharacter;
        core = character.GetCharacterCore();
        interactor = character.GetComponent<Interactor>();
        animatorFacade = character.GetComponent<CharacterAnimatorFacade>();
        builder = character.GetComponent<CharacterBuilder>();

        core.OnKilled += Core_OnKilled;
        animatorFacade.OnMeleeAttackHit += MeleeAttackHit;
        animatorFacade.OnMeleeAttackEnd += MeleeAttackEnd;
        stamina = core.GetComponent<CharacterStamina>();
        sprintSpent = false;
        combat = new PlayerMeleeCombat(core, animatorFacade);
        combat.OnHit += MeleeCombatHit;
        unarmed = new PlayerUnarmedCombat(core, animatorFacade);
        unarmed.OnHit += MeleeCombatHit;
        defense = new PlayerMeleeDefense(core, animatorFacade);
        defense.OnShake += ShakeCamera;
        stealth = new PlayerStealthKill(core, animatorFacade);
        stealth.OnHit += StealthHit;
        myTarget = core.GetComponent<AiTarget>();
        defense.OnStunned += Defense_OnStunned;
        core.MeleeDefender = defense.Receive;
        core.SetDirectControl(true);
        Interactable.InteractKeyLabel = Controls.Interact.GetBindingDisplayString(0);

        wanted = core.IsMeleeInHand ? Held.Melee : Held.None;
        weaponRaised = false;
        drawingRanged = false;
        handChangeStarted = -1f;
        lastRanged = core.GetWeaponItemSO();
        meleeAttacking = false;
        demolishTarget = null;
        velocity = Vector3.zero;
        walking = false;
        sprinting = false;
        crouching = false;
        stealthClick = false;
        noisyUntil = 0f;
        previousPosition = core.transform.position;
        currentPivotHeight = pivotHeight;
        yaw = character.transform.eulerAngles.y;
        pitch = RestPitch;
        recoil = pendingRecoil = Vector2.zero;

        thirdPersonFollow.CameraDistance = normalDistance;
        UpdateCameraPivot();
        // kamera od razu wskakuje za plecy, bez lotu z poprzedniego miejsca
        thirdPersonCamera.PreviousStateIsValid = false;
    }

    private void Release()
    {
        if (core != null)
        {
            core.OnKilled -= Core_OnKilled;
            animatorFacade.OnMeleeAttackHit -= MeleeAttackHit;
            animatorFacade.OnMeleeAttackEnd -= MeleeAttackEnd;
            if (!core.IsDead)
            {
                stealth.Cancel();
                combat.Cancel();
                unarmed.Cancel();
                defense.Stop();
            }
            StopCrouch();
            stealth = null;
            core.MeleeDefender = null;
            combat = null;
            unarmed = null;
            defense = null;
            animatorFacade.SetPlayerRun(false, false, false);
            animatorFacade.SetAimPitch(0f);
            animatorFacade.SetHeadLook(Vector2.zero, 0f);
            StopBuilding();
            core.SetDirectControl(false);
            Interactable.InteractKeyLabel = "F";
        }

        character = null;
        core = null;
        ReleaseCamera();
    }

    private void ReleaseCamera()
    {
        if (thirdPersonCamera != null) thirdPersonCamera.Priority = 0;
        if (crosshair != null) crosshair.SetActive(false);
        SetCursorLocked(false);
    }

    private void Core_OnKilled(object sender, EventArgs e)
    {
        // kamera zostaje przy postaci, a kursor sie zwalnia, zeby mozna bylo wejsc w menu
        crosshair.SetActive(false);
        SetCursorLocked(false);
        animatorFacade.SetHeadLook(Vector2.zero, 0f);
        StopBuilding();
        defense.Stop();
        // cialo przejmuje animacja smierci, wiec reka nie moze dalej ciagnac do wroga
        unarmed.Yield();
        stealth.Cancel();
        StopCrouch();
    }

    private void Update()
    {
        if (core == null) return;

        bool gameplay = UiEventsManager.Instance.IsGameplayUi();
        thirdPersonCamera.Priority = gameplay || UiEventsManager.Instance.KeepsPlayerCamera() ? activeCameraPriority : 0;

        if (core.IsDead)
        {
            UpdateCameraPivot();
            return;
        }

        bool inventoryOpen = inventoryPanel != null && inventoryPanel.activeInHierarchy;
        bool playing = gameplay && !inventoryOpen && !PauseMenuUI.IsOpen;
        // aktywna postac jest ustawiana dopiero po przelocie kamery z menu
        bool canControl = playing && !IsCameraBlending()
            && ActiveCharacterManager.Instance.GetActivePlayableCharacter() == character;

        SetCursorLocked(playing);

        // przejety spiacy najpierw wstaje z lozka, a wartownik z krzesla
        if (core.IsInBed || core.IsSeated)
        {
            if (canControl) Look(Controls.Look.ReadValue<Vector2>(), false);
            previousPosition = core.transform.position;
            UpdateCameraPivot();
            return;
        }

        // na drabinie rece sa zajete, bron wraca na plecy
        if (core.IsClimbing)
        {
            if (canControl) Look(Controls.Look.ReadValue<Vector2>(), false);
            StopBuilding();
            // bez powrotu do stania, bo cialo ma juz animacje wchodzenia
            unarmed.Yield();
            defense.Stop();
            wanted = Held.None;
            crouching = sprinting = false;
            velocity = Vector3.zero;
            UpdateHeldWeapon();
            animatorFacade.SetPlayerRun(false, false, false);
            animatorFacade.SetCrouch(false, false, false);
            animatorFacade.SetHeadLook(Vector2.zero, 0f);
            crosshair.SetActive(false);
            previousPosition = core.transform.position;
            UpdateCameraPivot();
            return;
        }

        InputActions.CharacterActions controls = Controls;
        // ogluszony po ciosie moze sie tylko rozgladac
        bool canAct = canControl && !defense.IsStunned && !stealth.IsActive;
        if (canAct)
        {
            HandleWeaponKeys(controls);
            if (controls.ToggleWalk.WasPressedThisFrame()) walking = !walking;
            if (controls.Crouch.WasPressedThisFrame()) crouching = !crouching;
            if (controls.Interact.WasPressedThisFrame() && !TryStartDemolish()) character.TryInteract();
        }
        pressedSlot = -1;

        UpdateHeldWeapon();

        bool rangedReady = core.IsRangedInHand && !core.IsRangedChanging;
        bool aimHeld = canAct && controls.Aim.IsPressed();
        bool aiming = aimHeld && rangedReady;
        if (!controls.Attack.IsPressed()) stealthClick = false;
        bool attackPressed = canAct && controls.Attack.WasPressedThisFrame();
        if (UpdateStealth(attackPressed)) canAct = aimHeld = aiming = attackPressed = false;
        bool attackHeld = canAct && controls.Attack.IsPressed() && !stealthClick;

        if (canControl) Look(controls.Look.ReadValue<Vector2>(), aiming);
        else if (InventoryUI.TransferPerson != null) LookAtTransferPerson();
        UpdateRecoil();
        if (attackHeld || wanted != Held.Melee) demolishTarget = null;

        Vector2 moveInput = AutoWalk ? Vector2.up : canAct ? Vector2.ClampMagnitude(controls.Move.ReadValue<Vector2>(), 1f) : Vector2.zero;
        bool blockPressed = canAct && controls.Aim.WasPressedThisFrame();
        // blok przerywa zamach
        if (blockPressed && defense.CanBlock && !meleeAttacking)
        {
            combat.Cancel();
            unarmed.Cancel();
        }
        if (!stealth.IsActive)
        {
            UpdateUnarmed(attackPressed, attackHeld, canAct && controls.Kick.WasPressedThisFrame(), moveInput);
            if (!unarmed.IsAttacking) UpdateMeleeAttack(attackPressed, attackHeld, moveInput);
            else if (combat.CanUse) combat.Listen(attackPressed, attackHeld);
        }

        defense.ViewYaw = ViewYaw;
        defense.Tick(blockPressed, aimHeld, Attacking);
        bool guarding = defense.IsBlocking;

        if (rangedReady && attackHeld) keepRaisedUntil = Time.time + keepAimAfterShot;
        bool faceCamera = rangedReady && (aiming || Time.time < keepRaisedUntil);

        bool buildPressed = canAct && controls.Interact.WasPressedThisFrame();
        // przelot kamery nie przerywa, bo E juz nie jest trzymane i budowa by sama nie wrocila
        bool buildInterrupted = !playing || defense.IsStunned || stealth.IsActive || moveInput.sqrMagnitude > 0.01f || attackHeld || aimHeld;
        UpdateBuilding(buildPressed, buildInterrupted);

        UpdateSprint(controls.Sprint.IsPressed(), canAct && !guarding && CanSprint(moveInput, faceCamera, attackHeld));
        // sprint i budowanie wstaja
        if (sprinting || buildSite != null) crouching = false;
        animatorFacade.SetCrouch(crouching, core.IsRangedInHand, core.IsRangedInHand && core.HasRangedOfType(WeaponType.Rifle));
        if (Swinging) noisyUntil = Time.time + noiseTime;
        myTarget.IsSneaking = crouching && Time.time >= noisyUntil;

        bool running = moveInput.sqrMagnitude > 0.01f && !faceCamera && !guarding && !Attacking && !crouching;
        animatorFacade.SetPlayerRun(running, rangedReady && wanted == Held.Rifle, sprinting);
        if (guarding) animatorFacade.HoldGuard(!core.IsMeleeInHand);

        if (buildSite != null) MoveToBuildSite();
        else if (defense.IsStunned) MoveStunned();
        else if (stealth.IsActive) MoveStealth();
        else Move(moveInput, faceCamera || guarding);
        MakeMoveNoise();
        UpdateWeaponPose(rangedReady, faceCamera);
        animatorFacade.SetAimPitch(faceCamera ? GetAimPitch() : 0f);
        bool standing = moveInput.sqrMagnitude <= 0.01f && !faceCamera && !guarding && !defense.IsStunned && !Attacking && buildSite == null;
        UpdateHeadLook(standing);

        if (rangedReady && attackHeld && !unarmed.IsAttacking) TryShoot(aiming);

        crosshair.SetActive(playing && rangedReady);
        UpdateCameraPivot();
        UpdateCameraZoom(rangedReady, aiming);
    }

    // ===== Kamera =====

    private static bool IsCameraBlending()
    {
        CinemachineBrain brain = CinemachineBrain.ActiveBrainCount > 0 ? CinemachineBrain.GetActiveBrain(0) : null;
        return brain != null && brain.IsBlending;
    }

    private void Look(Vector2 mouseDelta, bool aiming)
    {
        Vector2 delta = mouseDelta * (mouseSensitivity * GameSettings.MouseSensitivity);
        if (aiming) delta *= aimSensitivityMultiplier;

        // sciaganie myszy w dol najpierw zbija odrzut, zeby celownik nie opadl potem za nisko
        if (delta.y < 0f && recoil.y > 0f)
        {
            float countered = Mathf.Min(recoil.y, -delta.y);
            recoil.y -= countered;
            delta.y += countered;
        }

        yaw += delta.x;
        pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);
    }

    private void UpdateCameraPivot()
    {
        currentPivotHeight = Mathf.Lerp(
            currentPivotHeight, crouching ? crouchPivotHeight : pivotHeight, 1f - Mathf.Exp(-cameraBlendSpeed * Time.deltaTime));
        cameraPivot.SetPositionAndRotation(
            core.transform.position + Vector3.up * currentPivotHeight,
            Quaternion.Euler(ViewPitch, ViewYaw, 0f));
    }

    private void LookAtTransferPerson()
    {
        Vector3 to = InventoryUI.TransferPerson.transform.position - core.transform.position;
        float t = 1f - Mathf.Exp(-transferBlendSpeed * Time.deltaTime);
        yaw = Mathf.LerpAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, t);
        pitch = Mathf.Lerp(pitch, RestPitch, t);
    }

    private void UpdateCameraZoom(bool armed, bool aiming)
    {
        bool transferring = InventoryUI.TransferPerson != null;
        // wprawny strzelec szybciej sklada sie do strzalu
        float blendSpeed = transferring ? transferBlendSpeed : aiming ? cameraBlendSpeed / SkillEffects.Aiming(core) : cameraBlendSpeed;
        float t = 1f - Mathf.Exp(-blendSpeed * Time.deltaTime);
        float distance = transferring ? transferDistance : aiming ? aimDistance : sprinting ? sprintDistance : armed ? armedDistance : normalDistance;
        float fov = transferring ? transferFov : aiming ? aimFov : sprinting ? sprintFov : normalFov;

        thirdPersonFollow.CameraDistance = Mathf.Lerp(thirdPersonFollow.CameraDistance, distance, t);
        thirdPersonCamera.Lens.FieldOfView =
            Mathf.Lerp(thirdPersonCamera.Lens.FieldOfView, fov, t);

        Vector3 shoulder = thirdPersonFollow.ShoulderOffset;
        shoulder.x = Mathf.Lerp(shoulder.x, transferring ? transferShoulder : normalShoulder, t);
        thirdPersonFollow.ShoulderOffset = shoulder;
    }

    private void SetCursorLocked(bool locked)
    {
        if (locked)
        {
            if (Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            cursorLockedByMe = true;
        }
        else if (cursorLockedByMe)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            cursorLockedByMe = false;
        }
    }

    // ===== Ruch =====

    private void UpdateSprint(bool keyHeld, bool allowed)
    {
        if (!keyHeld) sprintSpent = false;

        bool wasSprinting = sprinting;
        sprinting = keyHeld && allowed && !sprintSpent;
        if (!sprinting || stamina == null) return;

        if (!wasSprinting && !stamina.CanStartSprint) sprinting = false;
        else if (!stamina.DrainSprint())
        {
            sprinting = false;
            sprintSpent = true;
        }
    }

    /// <summary>Sprint tylko do przodu lub w bok. Celowanie, strzal, cios i przeladowanie go przerywaja.</summary>
    private bool CanSprint(Vector2 input, bool faceCamera, bool attackHeld)
    {
        return input.sqrMagnitude > 0.01f && input.y > -0.01f
            && !faceCamera && !attackHeld && !Attacking && !core.IsReloading;
    }

    private void Move(Vector2 input, bool faceCamera)
    {
        Quaternion cameraYaw = Quaternion.Euler(0f, ViewYaw, 0f);
        Vector3 direction = cameraYaw * new Vector3(input.x, 0f, input.y);

        float speed = faceCamera ? aimMoveSpeed : sprinting ? sprintSpeed : walking || AutoWalk ? walkSpeed : runSpeed;
        if (crouching) speed = faceCamera ? crouchAimSpeed : crouchSpeed;
        if (meleeAttacking) speed *= 0.4f;

        PlayerMeleeCombat active = unarmed.IsAttacking ? unarmed : combat;
        bool inCombo = active.IsAttacking;
        Vector3 wantedVelocity = inCombo ? active.LungeVelocity : direction * speed;
        velocity = Vector3.MoveTowards(velocity, wantedVelocity, acceleration * Time.deltaTime);
        core.DirectMove(velocity + defense.PushVelocity);

        Quaternion? facing = null;
        if (inCombo) facing = active.Facing;
        else if (meleeAttacking && demolishTarget != null)
        {
            Vector3 toTarget = demolishTarget.position - core.transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.01f) facing = Quaternion.LookRotation(toTarget);
        }
        else if (faceCamera || meleeAttacking) facing = cameraYaw;
        else if (direction.sqrMagnitude > 0.01f) facing = Quaternion.LookRotation(direction);

        if (facing.HasValue)
        {
            core.transform.rotation = Quaternion.RotateTowards(
                core.transform.rotation, facing.Value, turnSpeed * Time.deltaTime);
        }
    }

    /// <summary>Sprint slychac daleko, lekki bieg blisko, a chod i kucanie wcale.</summary>
    private void MakeMoveNoise()
    {
        // liczy sie prawdziwy ruch, wiec bieg w miejscu przy scianie jest cichy
        Vector3 position = core.transform.position;
        float speed = Vector3.Distance(position, previousPosition) / Mathf.Max(Time.deltaTime, 0.0001f);
        previousPosition = position;
        if (Time.time < nextNoise) return;

        float radius = Swinging ? meleeNoise : 0f;
        if (!crouching && speed > (walkSpeed + runSpeed) * 0.5f)
            radius = Mathf.Max(radius, sprinting ? sprintNoise : runNoise);
        if (radius <= 0f) return;

        nextNoise = Time.time + NoiseInterval;
        Noise.Make(position, radius, core.transform);
    }

    /// <summary>Podejscie za plecy ofiary i cios.</summary>
    private void MoveStealth()
    {
        velocity = stealth.Velocity;
        core.DirectMove(velocity);
        core.transform.rotation = Quaternion.RotateTowards(core.transform.rotation, stealth.Facing, turnSpeed * Time.deltaTime);
    }

    private void StopCrouch()
    {
        crouching = false;
        animatorFacade.SetCrouch(false, false, false);
        if (myTarget != null) myTarget.IsSneaking = false;
        core.StealthKillReady = false;
    }

    /// <summary>Ogluszony: leci tam, gdzie pchnal go cios.</summary>
    private void MoveStunned()
    {
        velocity = Vector3.MoveTowards(velocity, Vector3.zero, acceleration * Time.deltaTime);
        core.DirectMove(velocity + defense.PushVelocity);
    }

    // ===== Budowanie =====

    /// <summary>E zaczyna budowe i ona trwa sama. Drugie E, ruch, celowanie albo wyciagniecie broni przerywa, a postep zostaje.</summary>
    private void UpdateBuilding(bool pressed, bool interrupted)
    {
        if (builder == null) return;

        if (buildSite != null)
        {
            if (pressed || interrupted || wanted != Held.None) StopBuilding();
            return;
        }

        // budowa skonczona albo anulowana
        if (builder.IsWorking) StopBuilding();
        if (!pressed || interrupted) return;
        if (!(interactor.GetCurrentInteractable() is ConstructionSite site) || site == null) return;

        buildSite = site;
        buildApproachStarted = Time.time;
        wanted = Held.None;
    }

    private void StopBuilding()
    {
        buildSite = null;
        if (builder != null) builder.StopWork();
    }

    /// <summary>Podchodzi na odleglosc mlotka, odwraca sie do sciany i dopiero wtedy zaczyna uderzac.</summary>
    private void MoveToBuildSite()
    {
        Vector3 toWall = buildSite.GetWorkPoint(core.transform.position) - core.transform.position;
        toWall.y = 0f;
        if (toWall.sqrMagnitude < 0.01f) toWall = core.transform.forward * 0.1f;

        float missing = toWall.magnitude - buildDistance;
        bool inPlace = builder.IsWorking || Mathf.Abs(missing) < 0.08f || Time.time - buildApproachStarted > BuildApproachTime;

        Vector3 wantedVelocity = inPlace ? Vector3.zero : toWall.normalized * Mathf.Clamp(missing * 6f, -aimMoveSpeed, aimMoveSpeed);
        velocity = Vector3.MoveTowards(velocity, wantedVelocity, acceleration * Time.deltaTime);
        core.DirectMove(velocity);

        Quaternion facing = Quaternion.LookRotation(toWall);
        core.transform.rotation = Quaternion.RotateTowards(core.transform.rotation, facing, turnSpeed * Time.deltaTime);

        bool handsFree = !core.IsRangedInHand && !core.IsMeleeInHand && !core.IsMeleeChanging && !core.IsRangedChanging;
        if (inPlace && handsFree && Quaternion.Angle(core.transform.rotation, facing) < 10f) builder.StartWork(buildSite);
    }

    // ===== Wybor broni =====

    private void GameInput_OnInteractActionSlot(object sender, GameInput.OnInteractActionSlotEventArgs e)
    {
        pressedSlot = e.index;
    }

    private void HandleWeaponKeys(InputActions.CharacterActions controls)
    {
        // otwarta lista akcji (np. skrzynia z bronia) ma pierwszenstwo przed zmiana broni
        if (interactor.IsChoosing && interactor.GetCurrentInteractable() != null)
        {
            if (pressedSlot >= 0) character.TryInteractAction(pressedSlot);
        }
        else if (controls.Pistol.WasPressedThisFrame()) Toggle(Held.Pistol);
        else if (controls.Rifle.WasPressedThisFrame()) Toggle(Held.Rifle);
        else if (controls.Melee.WasPressedThisFrame()) Toggle(Held.Melee);

        if (controls.Reload.WasPressedThisFrame() && core.IsRangedInHand && !core.IsRangedChanging) core.Reload();
        if (controls.Drop.WasPressedThisFrame()) DropHeldWeapon();
    }

    /// <summary>Wyrzuca to, co postac trzyma w rece. Schowanej broni nie rusza.</summary>
    private void DropHeldWeapon()
    {
        if (core.IsMeleeChanging || core.IsRangedChanging) return;

        bool melee = core.IsMeleeInHand;
        if (!melee && !core.IsRangedInHand) return;

        meleeAttacking = false;
        combat.Cancel();
        drawingRanged = false;
        weaponRaised = false;
        wanted = Held.None;
        core.TryDropEquipped(melee);
    }

    private void Toggle(Held weapon)
    {
        if (wanted == weapon)
        {
            wanted = Held.None;
            return;
        }

        bool available = weapon switch
        {
            Held.Pistol => core.HasOrCarriesRangedOfType(WeaponType.Pistol),
            Held.Rifle => core.HasOrCarriesRangedOfType(WeaponType.Rifle),
            _ => core.TryEquipAnyMelee(),
        };

        if (available) wanted = weapon;
    }

    private static WeaponType RangedTypeOf(Held weapon)
    {
        return weapon == Held.Pistol ? WeaponType.Pistol : WeaponType.Rifle;
    }

    /// <summary>
    /// Doprowadza to, co postac trzyma w rece, do tego, co wybral gracz.
    /// Zmiana broni idzie po kolei: schowaj stara, zaloz nowa, wyciagnij nowa.
    /// </summary>
    private void UpdateHeldWeapon()
    {
        bool wantsRanged = wanted == Held.Pistol || wanted == Held.Rifle;

        // gracz zalozyl inna bron palna w ekwipunku (I): trzymamy te nowa
        WeaponItemSO ranged = core.GetWeaponItemSO();
        if (ranged != lastRanged)
        {
            lastRanged = ranged;
            if (wantsRanged && ranged != null)
                wanted = core.HasRangedOfType(WeaponType.Pistol) ? Held.Pistol : Held.Rifle;
        }

        if (wanted == Held.Melee && !core.HasMeleeWeapon()) wanted = Held.None;

        if (core.IsMeleeChanging || core.IsRangedChanging)
        {
            if (handChangeStarted < 0f) handChangeStarted = Time.time;
            else if (Time.time - handChangeStarted > AnimationTimeout)
            {
                if (core.IsMeleeChanging) core.ForceFinishMeleeChange(wanted == Held.Melee);
                else core.FinishRangedChange(drawingRanged);
            }
            return;
        }
        handChangeStarted = -1f;

        if (drawingRanged && core.IsRangedInHand)
        {
            drawingRanged = false;
            weaponRaised = true;
            raisedSince = Time.time + (core.HasRangedOfType(WeaponType.Pistol) ? animatorFacade.PistolDrawTail : FinishDrawTime);
        }

        if (core.IsRangedInHand)
        {
            if (wantsRanged && core.HasRangedOfType(RangedTypeOf(wanted))) return;

            drawingRanged = false;
            weaponRaised = false;
            core.HideRanged();
            return;
        }

        if (core.IsMeleeInHand)
        {
            if (wanted == Held.Melee) return;

            meleeAttacking = false;
            combat.Cancel();
            core.HideMelee();
            return;
        }

        if (wantsRanged)
        {
            if (!core.TryEquipRangedOfType(RangedTypeOf(wanted)))
            {
                wanted = Held.None;
                return;
            }

            lastRanged = core.GetWeaponItemSO();
            drawingRanged = true;
            core.DrawRanged();
        }
        else if (wanted == Held.Melee)
        {
            core.DrawMelee();
        }
    }

    /// <summary>Bron w gorze przy celowaniu i strzelaniu. W biegu jest opuszczona, karabin trzymany oburacz.</summary>
    private void UpdateWeaponPose(bool rangedReady, bool faceCamera)
    {
        if (!rangedReady) return;

        if (faceCamera == weaponRaised) return;

        weaponRaised = faceCamera;
        if (faceCamera)
        {
            raisedSince = Time.time;
            core.DisableRifleIdle();
            core.EnableAim();
        }
        else
        {
            core.DisableAim();
            core.EnableRifleIdle();
        }
    }

    // ===== Strzelanie =====

    private void TryShoot(bool aiming)
    {
        if (!weaponRaised || Time.time - raisedSince < RaiseWeaponTime) return;
        if (Mathf.Abs(Mathf.DeltaAngle(core.transform.eulerAngles.y, ViewYaw)) > 10f) return;

        if (core.DirectShoot(GetAimPoint(), aiming ? aimedSpread : hipFireSpread))
        {
            AddRecoil(core.RangedType, aiming ? aimedRecoil : 1f);
            noisyUntil = Time.time + noiseTime;
        }
    }

    private void AddRecoil(WeaponTypeSO weapon, float multiplier)
    {
        float randomness = weapon.recoilRandomness;
        float up = weapon.recoilUp * UnityEngine.Random.Range(1f - randomness, 1f + randomness);
        float side = UnityEngine.Random.Range(-weapon.recoilSide, weapon.recoilSide);

        pendingRecoil += new Vector2(side, up) * multiplier;
        recoilRecovery = weapon.recoilRecovery;
        lastShotTime = Time.time;
    }

    private void UpdateRecoil()
    {
        // szybkie, ale plynne szarpniecie
        Vector2 kick = pendingRecoil * (1f - Mathf.Exp(-RecoilKickSpeed * Time.deltaTime));
        recoil += kick;
        pendingRecoil -= kick;

        if (Time.time - lastShotTime > recoilRecoveryDelay)
            recoil = Vector2.MoveTowards(recoil, Vector2.zero, recoilRecovery * Time.deltaTime);
    }

    /// <summary>Glowa idzie lagodnie za wzrokiem. Gdy kamera patrzy postaci w twarz, glowa zostaje neutralna.</summary>
    private void UpdateHeadLook(bool standing)
    {
        float side = Mathf.DeltaAngle(character.transform.eulerAngles.y, ViewYaw);
        float inFront = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(headNeutralFrom, headNeutralAt, Mathf.Abs(side)));

        Vector2 look = new Vector2(
            Mathf.Clamp((ViewPitch - RestPitch) * headFollow, -maxHeadPitch, maxHeadPitch),
            Mathf.Clamp(side * headFollow, -maxHeadYaw, maxHeadYaw));

        animatorFacade.SetHeadLook(look, standing ? headLookWeight * inFront : 0f);
    }

    /// <summary>Kat od barkow postaci do punktu pod celownikiem: minus w gore, plus w dol.</summary>
    private float GetAimPitch()
    {
        Vector3 shoulders = core.transform.position + Vector3.up * (crouching ? crouchShoulderHeight : shoulderHeight);
        Vector3 toAim = GetAimPoint() - shoulders;
        float flat = new Vector2(toAim.x, toAim.z).magnitude;

        // bardzo blisko (np. sciana przy lufie) kat z punktu skacze, wtedy liczy sie sam kierunek patrzenia
        float fromPoint = -Mathf.Atan2(toAim.y, flat) * Mathf.Rad2Deg;
        return Mathf.Lerp(ViewPitch, fromPoint, Mathf.InverseLerp(1f, 3f, flat));
    }

    private Vector3 GetAimPoint()
    {
        Transform cam = Camera.main.transform;
        Ray ray = new Ray(cam.position, cam.forward);

        // pomija wszystko, co jest miedzy kamera a postacia
        float skip = Mathf.Max(0f, Vector3.Dot(cameraPivot.position - cam.position, cam.forward));
        ray.origin += ray.direction * skip;

        RaycastHit[] hits = Physics.RaycastAll(ray, 200f, core.RangedLayerMask, QueryTriggerInteraction.Ignore);
        Vector3 point = ray.GetPoint(100f);
        float best = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].distance >= best || hits[i].transform.root == core.transform.root) continue;
            Health target = hits[i].collider.GetComponentInParent<Health>();
            if (target != null && target.IsDead) continue;

            best = hits[i].distance;
            point = hits[i].point;
        }

        return point;
    }

    // ===== Ciche zabojstwo =====

    /// <summary>Zwraca true, gdy trwa ciche zabojstwo. Wtedy gracz moze sie tylko rozgladac.</summary>
    private bool UpdateStealth(bool attackPressed)
    {
        if (stealth.IsActive)
        {
            stealth.Tick();
            core.StealthKillReady = false;
            return stealth.IsActive;
        }

        Vector3 view = Quaternion.Euler(0f, ViewYaw, 0f) * Vector3.forward;
        bool canKill = crouching && !Swinging && !defense.IsStunned && !defense.IsBlocking && wanted == Held.Melee;
        core.StealthKillReady = canKill && stealth.HasVictim(view);
        if (!core.StealthKillReady || !attackPressed || !stealth.TryStart(view)) return false;

        combat.Cancel();
        unarmed.Cancel();
        stealthClick = true;
        core.StealthKillReady = false;
        return true;
    }

    private void StealthHit(StealthAttack attack) => ShakeCamera(attack.cameraKick);

    // ===== Walka wrecz =====

    /// <summary>Bron z seria (siekiera): klikniecia i mocny cios. Bez serii (noz) oraz rozbijanie mebla pod E: stary cios.</summary>
    private void UpdateMeleeAttack(bool pressed, bool held, Vector2 moveInput)
    {
        bool demolish = demolishTarget != null;
        bool newAttacks = !demolish && !meleeAttacking && wanted == Held.Melee && combat.CanUse;

        if (newAttacks)
        {
            bool moving = moveInput.sqrMagnitude > 0.01f;
            Vector3 side = moving ? new Vector3(moveInput.x, 0f, moveInput.y).normalized : Vector3.forward;
            combat.Tick(pressed, held, Quaternion.Euler(0f, ViewYaw, 0f) * side, moving);
        }
        else combat.Cancel();

        UpdateOldMeleeAttack(!newAttacks && (held || demolish));
    }

    /// <summary>Lewy przycisk z pustymi rekami to piesci, a kopniak dziala zawsze, takze z bronia w rece.</summary>
    private void UpdateUnarmed(bool pressed, bool held, bool kick, Vector2 moveInput)
    {
        // siekiera juz czeka z ciosem: kopniak oddaje jej cialo, gdy tylko trafil
        if (unarmed.CanChain && combat.HasRequest && combat.CanUse) unarmed.Yield();

        // tak samo w druga strone: kopniak wcisniety w czasie zamachu siekiery wyjdzie zaraz po nim
        if (combat.IsAttacking)
        {
            if (kick || unarmed.HasRequest) unarmed.AskKick();
            if (!combat.CanChain || !unarmed.HasRequest) return;

            combat.Cancel();
            kick = true;
        }

        if (buildSite != null || demolishTarget != null || meleeAttacking || defense.IsStunned || !unarmed.CanUse)
        {
            unarmed.Cancel();
            return;
        }

        bool moving = moveInput.sqrMagnitude > 0.01f;
        Vector3 side = moving ? new Vector3(moveInput.x, 0f, moveInput.y).normalized : Vector3.forward;
        unarmed.Tick(pressed, held, kick, HandsFree, Quaternion.Euler(0f, ViewYaw, 0f) * side, moving, crouching);
    }

    private void MeleeCombatHit(MeleeAttack attack, int count)
    {
        ShakeCamera(new Vector2(attack.cameraKick.x * (UnityEngine.Random.value < 0.5f ? -1f : 1f), attack.cameraKick.y));
    }

    private void Defense_OnStunned()
    {
        stealth.Cancel();
        combat.Cancel();
        unarmed.Cancel();
        meleeAttacking = false;
        demolishTarget = null;
        StopBuilding();
    }

    private void ShakeCamera(Vector2 kick)
    {
        // to samo szarpniecie kamery co przy strzale
        pendingRecoil += kick;
        recoilRecovery = MeleeKickRecovery;
        lastShotTime = Time.time - recoilRecoveryDelay;
    }

    private void UpdateOldMeleeAttack(bool attackHeld)
    {
        if (meleeAttacking && Time.time - meleeAttackStarted > AnimationTimeout) MeleeAttackEnd();

        if (!attackHeld || meleeAttacking || Time.time < nextMeleeTime) return;
        if (!core.IsMeleeInHand || core.IsMeleeChanging) return;

        meleeAttacking = true;
        meleeAttackStarted = Time.time;
        core.PlayMeleeAttackAnimation();
    }

    private bool TryStartDemolish()
    {
        if (interactor.IsChoosing) return false;
        if (!(interactor.GetCurrentInteractable() is Interactable target) || target == null) return false;

        var actions = target.GetExecutableActions(interactor);
        if (actions.Count != 1 || !(actions[0] is InteractableActionDemolish demolish) || !demolish.CanDemolish(interactor)) return false;

        wanted = Held.Melee;
        demolishTarget = target.transform;
        return true;
    }

    private void MeleeAttackHit()
    {
        if (core != null && meleeAttacking) core.DirectMeleeHit();
    }

    private void MeleeAttackEnd()
    {
        if (core == null || !meleeAttacking) return;

        meleeAttacking = false;
        demolishTarget = null;
        nextMeleeTime = Time.time + core.MeleeCooldown;
    }
}
