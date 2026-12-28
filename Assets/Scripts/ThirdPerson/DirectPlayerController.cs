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
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float turnSpeed = 720f;

    [Header("Camera")]
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float aimSensitivityMultiplier = 0.6f;
    [SerializeField] private float minPitch = -35f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private float pivotHeight = 1.5f;
    [SerializeField] private float normalDistance = 3.6f;
    [SerializeField] private float armedDistance = 2.6f;
    [SerializeField] private float aimDistance = 1.5f;
    [SerializeField] private float normalFov = 60f;
    [SerializeField] private float aimFov = 45f;
    [SerializeField] private float sprintDistance = 4f;
    [SerializeField] private float sprintFov = 68f;
    [SerializeField] private float cameraBlendSpeed = 8f;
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
    private PlayerMeleeDefense defense;
    private bool Attacking => meleeAttacking || (combat != null && combat.IsAttacking);
    private bool meleeAttacking;
    private float meleeAttackStarted;
    private float nextMeleeTime;
    // F przy meblu do rozbicia: wyciagnij bron biala i uderz w niego
    private Transform demolishTarget;

    // przytrzymane E przy placu budowy
    private CharacterBuilder builder;
    private ConstructionSite buildSite;
    private float buildApproachStarted;
    private bool buildKeyBlocked;

    // przelacznik: zostaje do nastepnego wcisniecia
    private bool walking;
    private bool sprinting;
    private CharacterStamina stamina;
    // kondycja sie skonczyla: do nastepnego sprintu trzeba puscic Shift
    private bool sprintSpent;
    // cyfra wcisnieta od ostatniej klatki, do listy akcji
    private int pressedSlot = -1;
    private bool cursorLockedByMe;

    private static InputActions.CharacterActions Controls => GameInput.Instance.Character;

    private void Start()
    {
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
        defense = new PlayerMeleeDefense(core, animatorFacade);
        defense.OnShake += ShakeCamera;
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
                combat.Cancel();
                defense.Stop();
            }
            core.MeleeDefender = null;
            combat = null;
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
    }

    private void Update()
    {
        if (core == null) return;

        bool gameplay = UiEventsManager.Instance.IsGameplayUi();
        thirdPersonCamera.Priority = gameplay ? activeCameraPriority : 0;

        if (core.IsDead)
        {
            UpdateCameraPivot();
            return;
        }

        bool inventoryOpen = inventoryPanel != null && inventoryPanel.activeInHierarchy;
        bool playing = gameplay && !inventoryOpen;
        // aktywna postac jest ustawiana dopiero po przelocie kamery z menu
        bool canControl = playing && !IsCameraBlending()
            && ActiveCharacterManager.Instance.GetActivePlayableCharacter() == character;

        SetCursorLocked(playing);

        InputActions.CharacterActions controls = Controls;
        // ogluszony po ciosie moze sie tylko rozgladac
        bool canAct = canControl && !defense.IsStunned;
        if (canAct)
        {
            HandleWeaponKeys(controls);
            if (controls.ToggleWalk.WasPressedThisFrame()) walking = !walking;
            if (controls.Interact.WasPressedThisFrame() && !TryStartDemolish()) character.TryInteract();
        }
        pressedSlot = -1;

        UpdateHeldWeapon();

        bool rangedReady = core.IsRangedInHand && !core.IsRangedChanging;
        bool aimHeld = canAct && controls.Aim.IsPressed();
        bool aiming = aimHeld && rangedReady;
        bool attackHeld = canAct && controls.Attack.IsPressed();

        if (canControl) Look(controls.Look.ReadValue<Vector2>(), aiming);
        UpdateRecoil();
        if (attackHeld || wanted != Held.Melee) demolishTarget = null;

        Vector2 moveInput = canAct ? Vector2.ClampMagnitude(controls.Move.ReadValue<Vector2>(), 1f) : Vector2.zero;
        bool blockPressed = canAct && controls.Aim.WasPressedThisFrame();
        // blok przerywa zamach
        if (blockPressed && defense.CanBlock && !meleeAttacking) combat.Cancel();
        UpdateMeleeAttack(canAct && controls.Attack.WasPressedThisFrame(), attackHeld, moveInput);

        defense.ViewYaw = ViewYaw;
        defense.Tick(blockPressed, aimHeld, Attacking);
        bool guarding = defense.IsBlocking;

        if (rangedReady && attackHeld) keepRaisedUntil = Time.time + keepAimAfterShot;
        bool faceCamera = rangedReady && (aiming || Time.time < keepRaisedUntil);

        bool buildHeld = canAct && controls.Interact.IsPressed();
        bool buildInterrupted = moveInput.sqrMagnitude > 0.01f || attackHeld || aimHeld;
        UpdateBuilding(buildHeld, buildInterrupted);

        UpdateSprint(controls.Sprint.IsPressed(), canAct && !guarding && CanSprint(moveInput, faceCamera, attackHeld));
        bool running = moveInput.sqrMagnitude > 0.01f && !faceCamera && !guarding && !Attacking;
        animatorFacade.SetPlayerRun(running, rangedReady && wanted == Held.Rifle, sprinting);

        if (buildSite != null) MoveToBuildSite();
        else if (defense.IsStunned) MoveStunned();
        else Move(moveInput, faceCamera || guarding);
        UpdateWeaponPose(rangedReady, faceCamera);
        animatorFacade.SetAimPitch(faceCamera ? GetAimPitch() : 0f);
        bool standing = moveInput.sqrMagnitude <= 0.01f && !faceCamera && !guarding && !defense.IsStunned && !Attacking && buildSite == null;
        UpdateHeadLook(standing);

        if (rangedReady && attackHeld) TryShoot(aiming);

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
        Vector2 delta = mouseDelta * mouseSensitivity;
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
        cameraPivot.SetPositionAndRotation(
            core.transform.position + Vector3.up * pivotHeight,
            Quaternion.Euler(ViewPitch, ViewYaw, 0f));
    }

    private void UpdateCameraZoom(bool armed, bool aiming)
    {
        float t = 1f - Mathf.Exp(-cameraBlendSpeed * Time.deltaTime);
        float distance = aiming ? aimDistance : sprinting ? sprintDistance : armed ? armedDistance : normalDistance;
        float fov = aiming ? aimFov : sprinting ? sprintFov : normalFov;

        thirdPersonFollow.CameraDistance = Mathf.Lerp(thirdPersonFollow.CameraDistance, distance, t);
        thirdPersonCamera.Lens.FieldOfView =
            Mathf.Lerp(thirdPersonCamera.Lens.FieldOfView, fov, t);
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

        float speed = faceCamera ? aimMoveSpeed : sprinting ? sprintSpeed : walking ? walkSpeed : runSpeed;
        if (meleeAttacking) speed *= 0.4f;

        bool inCombo = combat.IsAttacking;
        Vector3 wantedVelocity = inCombo ? combat.LungeVelocity : direction * speed;
        velocity = Vector3.MoveTowards(velocity, wantedVelocity, acceleration * Time.deltaTime);
        core.DirectMove(velocity + defense.PushVelocity);

        Quaternion? facing = null;
        if (inCombo) facing = combat.Facing;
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

    /// <summary>Ogluszony: leci tam, gdzie pchnal go cios.</summary>
    private void MoveStunned()
    {
        velocity = Vector3.MoveTowards(velocity, Vector3.zero, acceleration * Time.deltaTime);
        core.DirectMove(velocity + defense.PushVelocity);
    }

    // ===== Budowanie =====

    /// <summary>Trzymanie E buduje. Puszczenie, ruch, celowanie albo wyciagniecie broni przerywa, a postep zostaje.</summary>
    private void UpdateBuilding(bool held, bool interrupted)
    {
        if (builder == null) return;

        if (!held) buildKeyBlocked = false;
        // bron wyciagnieta w czasie budowania: dalej buduje dopiero po ponownym wcisnieciu E
        else if (buildSite != null && wanted != Held.None) buildKeyBlocked = true;

        if (!held || interrupted || buildKeyBlocked)
        {
            StopBuilding();
            return;
        }

        if (buildSite != null) return;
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
            raisedSince = Time.time + FinishDrawTime;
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
            AddRecoil(core.RangedType, aiming ? aimedRecoil : 1f);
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
        Vector3 shoulders = core.transform.position + Vector3.up * shoulderHeight;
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

    private void MeleeCombatHit(MeleeAttack attack, int count)
    {
        ShakeCamera(new Vector2(attack.cameraKick.x * (UnityEngine.Random.value < 0.5f ? -1f : 1f), attack.cameraKick.y));
    }

    private void Defense_OnStunned()
    {
        combat.Cancel();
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
        if (actions.Count != 1 || !(actions[0] is InteractableActionDemolish)) return false;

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
