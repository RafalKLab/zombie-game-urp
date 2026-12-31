using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(NavMeshAgent))]
public class CharacterAnimatorFacade : MonoBehaviour
{
    // Events
    public event Action OnMeleeEquiped;
    public event Action OnMeleeDisarm;
    public event Action OnRangedEquiped;
    public event Action OnRangedDisarm;
    public event Action OnMeleeAttackHit;
    public event Action OnMeleeAttackEnd;

    [Header("Animator")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string aimAnimationIndexParam = "AimAnimationIndex";
    [SerializeField] private string meleeDeathParam = "MeleeDeath";
    [SerializeField] private string weaponDeathParam = "WeaponDeath";
    [SerializeField] private string rifleIdle = "RifleIdle";
    [SerializeField] private string meleeEquip = "MeleeEquip";
    [SerializeField] private string meleeDisarm = "MeleeDisarm";
    [SerializeField] private string meleeAttack = "MeleeAttack";
    [SerializeField] private string meleeAttackIndex = "MeleeAttackIndex";
    [SerializeField] private string playerRun = "PlayerRun";
    [SerializeField] private string playerRunRifle = "PlayerRunRifle";
    [SerializeField] private string building = "Building";
    [SerializeField] private string buildSpeed = "BuildSpeed";

    [SerializeField] private float movingSpeedThreshold = 0.05f;
    [SerializeField] private float dampTime = 0.10f;

    [Header("Tune")]
    [SerializeField] private float aimLerpSpeed = 8f;
    [SerializeField]  private int animatorAimLayer = 1;

    [Header("Rifle Run")]
    [Tooltip("Warstwa z tulowiem i rekami trzymajacymi karabin, nogi biegna wtedy jak bez broni.")]
    [SerializeField] private string rifleCarryLayerName = "RifleCarry";
    [Tooltip("1 = gora ciala sztywno trzyma karabin, mniej = bardziej buja sie w rytm biegu.")]
    [SerializeField, Range(0f, 1f)] private float rifleCarryWeight = 0.85f;

    [Header("Crouch")]
    [Tooltip("Warstwa z tulowiem i rekami w kucaniu bez broni palnej. Karabin i pistolet w celowaniu maja wlasne.")]
    [SerializeField] private string crouchArmsLayerName = "CrouchArms";
    [SerializeField] private float crouchBlendSpeed = 6f;

    [Header("Melee Grip")]
    [Tooltip("Warstwa z samymi palcami prawej dloni, zacisnietymi na trzonku broni bialej.")]
    [SerializeField] private string meleeGripLayerName = "MeleeGrip";

    [Header("Pistol Draw")]
    [Tooltip("Tempo wyciagania. Klip ma ruch od reki przy boku, przez pasek na plecach, do pistoletu przed soba.")]
    [SerializeField, Min(0.1f)] private float pistolDrawSpeed = 1.4f;
    [Tooltip("Tempo chowania. Ten sam klip, tylko od tylu.")]
    [SerializeField, Min(0.1f)] private float pistolHolsterSpeed = 1.4f;
    [Tooltip("Sekunda klipu, w ktorej dlon jest na pistolecie za paskiem.")]
    [SerializeField, Min(0f)] private float pistolGrabTime = 0.57f;
    [Tooltip("Uzywany kawalek klipu, w sekundach. Dalej rece przejmuje celowanie albo zwykly ruch.")]
    [SerializeField, Min(0f)] private float pistolClipStart = 0.1f;
    [SerializeField, Min(0f)] private float pistolClipEnd = 1.05f;

    [Header("Aim Up/Down")]
    [Tooltip("Jak szybko cialo podaza za celownikiem.")]
    [SerializeField] private float aimFollowSpeed = 14f;
    [SerializeField] private float maxAimUp = 45f;
    [SerializeField] private float maxAimDown = 45f;
    [Tooltip("Cele BodyAim stoja skosem do postaci, wiec tulow musi obrocic sie mocniej, zeby lufa doszla do kata celownika.")]
    [SerializeField] private float aimPitchGain = 1.4f;

    [Header("Head Look")]
    [Tooltip("Czas, w jakim glowa dogania wzrok. Wiecej = lagodniej.")]
    [SerializeField] private float headLookSmoothTime = 0.25f;
    [Tooltip("Jaka czesc obrotu wykonuje szyja, reszte robi glowa.")]
    [SerializeField, Range(0f, 1f)] private float neckShare = 0.4f;

    [Header("Static Rigs")]
    [SerializeField] private Rig rifleIdleRig;

    [Header("Animation Config")]
    [SerializeField] private List<WeaponAimConfig> weaponAimConfigs;

    private int speedHash;
    private int aimAnimationIndexHash;
    private int meleeDeathParamHash;
    private int weaponDeathParamHash;
    private int rifleIdleHash;

    private int meleeEquipHash;
    private int meleeDisarmHash;
    private int meleeAttackHash;
    private int meleeAttackIndexHash;
    private int playerRunHash;
    private int playerRunRifleHash;
    private int buildingHash;
    private int buildSpeedHash;
    private int meleeSpeedHash;
    private const string MeleeLayer = "MeleeTopBody";
    // sekunda klipu, w ktorej rece zaslaniaja glowe; stan stoi w miejscu
    private const float FistBlockPose = 1.15f;
    private const float FistBlockHitStart = 1f;
    private const float FistBlockHighStart = 0.85f;
    private Coroutine freezeRoutine;

    private Dictionary<WeaponType, WeaponAimConfig> aimConfigMap;

    private Rig currentRig;
    private Rig previousRig;

    private Animator animator;
    private NavMeshAgent agent;

    private bool isAiming = false;
    private bool isRifleIdle = false;

    // ta sama animacja wyciagania/chowania sluzy broni bialej i palnej
    private bool handAnimationIsRanged = false;

    // cele BodyAim: obiekty Aim...CorrectionTarget, za ktorymi obraca sie tulow
    private class BodyAimTarget
    {
        public Transform spine;
        public Transform target;
        public Vector3 restPosition;
        // od kregoslupa stojacej postaci do celu
        public Vector3 fromSpine;
    }

    private readonly List<BodyAimTarget> bodyAimTargets = new List<BodyAimTarget>();
    private float wantedAimPitch;
    private float aimPitch;
    private bool crouchMovedTargets;

    private int meleeGripLayer = -1;
    private bool meleeGrip;
    private int rifleCarryLayer = -1;
    private bool carryRifle = false;

    private enum PistolMove { None, Draw, Holster }

    private const string PistolState = "Pistol Draw";
    private const float PistolBlendIn = 0.12f;
    private const float PistolBlendOut = 0.25f;
    private static readonly int pistolSpeedHash = Animator.StringToHash("PistolSpeed");
    private PistolMove pistolMove;
    private bool pistolMoved;
    private int pistolStartFrame;
    private float pistolStartedAt;
    // gdyby animator stal, np. poza kadrem
    private const float PistolTimeout = 2f;

    private const string CrouchState = "Crouch";
    private static readonly int crouchHash = Animator.StringToHash("Crouch");
    private static readonly int crouchArmedHash = Animator.StringToHash("CrouchArmed");
    private static readonly int crouchXHash = Animator.StringToHash("CrouchX");
    private static readonly int crouchZHash = Animator.StringToHash("CrouchZ");
    private int crouchArmsLayer = -1;
    private bool crouching;
    private bool crouchArmed;
    private bool crouchLongGun;
    // 0 = stoi, 1 = kuca
    private float crouchBlend;

    private static readonly int climbTimeHash = Animator.StringToHash("ClimbTime");
    private static readonly int sleepSpeedHash = Animator.StringToHash("SleepSpeed");
    private float walkInPlace;

    // rozgladanie sie: x = gora/dol, y = na boki
    private class LookBone
    {
        public Transform bone;
        public Quaternion animated;
        public Quaternion written;
    }

    private GuardBody guardBody;
    private LookBone neck;
    private LookBone head;
    private Vector2 wantedHeadLook;
    private Vector2 headLook;
    private Vector2 headLookVelocity;
    private float wantedHeadLookWeight;
    private float headLookWeight;
    private float headLookWeightVelocity;

    public bool IsAiming => isAiming;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        speedHash = Animator.StringToHash(speedParam);
        aimAnimationIndexHash = Animator.StringToHash(aimAnimationIndexParam);
        meleeDeathParamHash = Animator.StringToHash(meleeDeathParam);
        weaponDeathParamHash = Animator.StringToHash(weaponDeathParam);
        rifleIdleHash = Animator.StringToHash(rifleIdle);

        meleeEquipHash = Animator.StringToHash(meleeEquip);
        meleeDisarmHash = Animator.StringToHash(meleeDisarm);
        meleeAttackHash = Animator.StringToHash(meleeAttack);
        meleeAttackIndexHash = Animator.StringToHash(meleeAttackIndex);
        meleeSpeedHash = Animator.StringToHash("MeleeSpeed");

        playerRunHash = Animator.StringToHash(playerRun);
        playerRunRifleHash = Animator.StringToHash(playerRunRifle);
        buildingHash = Animator.StringToHash(building);
        buildSpeedHash = Animator.StringToHash(buildSpeed);

        rifleCarryLayer = animator.GetLayerIndex(rifleCarryLayerName);
        crouchArmsLayer = animator.GetLayerIndex(crouchArmsLayerName);
        meleeGripLayer = animator.GetLayerIndex(meleeGripLayerName);

        neck = CreateLookBone(HumanBodyBones.Neck);
        head = CreateLookBone(HumanBodyBones.Head);

        SetupAimConfigDictionary();
        SetupBodyAimTargets();
    }

    private void Update()
    {
        float targetSpeed = 0f;

        if (!agent.pathPending)
        {
            float agentVelocity = agent.velocity.magnitude;
            if (agentVelocity > movingSpeedThreshold)
                targetSpeed = agentVelocity;
        }

        if (walkInPlace > 0f) targetSpeed = walkInPlace;

        animator.SetFloat(speedHash, targetSpeed, dampTime, Time.deltaTime);

        // --- AIM LAYER (guard na layer index)
        if (animatorAimLayer >= 0 && animatorAimLayer < animator.layerCount)
        {
            float aimLayer = animator.GetLayerWeight(animatorAimLayer);
            float targetLayerWeight = isAiming ? 1f : 0f;

            animator.SetLayerWeight(
                animatorAimLayer,
                Mathf.MoveTowards(aimLayer, targetLayerWeight, aimLerpSpeed * Time.deltaTime)
            );
        }

        if (rifleCarryLayer >= 0)
        {
            // w kucki rece trzymaja karabin tak samo jak w staniu, z klipu kucania sa tylko nogi
            float carryWeight = crouching && crouchLongGun && !isAiming ? 1f : carryRifle ? rifleCarryWeight : 0f;
            animator.SetLayerWeight(
                rifleCarryLayer,
                Mathf.MoveTowards(animator.GetLayerWeight(rifleCarryLayer), carryWeight, aimLerpSpeed * Time.deltaTime)
            );
        }

        if (meleeGripLayer >= 0)
        {
            animator.SetLayerWeight(
                meleeGripLayer,
                Mathf.MoveTowards(animator.GetLayerWeight(meleeGripLayer), meleeGrip ? 1f : 0f, aimLerpSpeed * Time.deltaTime)
            );
        }

        UpdatePistolMove();
        UpdateCrouch();
        UpdateBodyAimTargets();

        float currentRigTarget = isAiming ? 1f : 0f;

        BlendRig(currentRig, currentRigTarget);

        if (previousRig != null && previousRig != currentRig)
        {
            BlendRig(previousRig, 0f);
            if (previousRig.weight <= 0.001f)
                previousRig = null;
        }
    }


    // po animacji i rigach, wiec glowa obraca sie juz w gotowej pozie
    private void LateUpdate()
    {
        headLook = Vector2.SmoothDamp(headLook, wantedHeadLook, ref headLookVelocity, headLookSmoothTime);
        headLookWeight = Mathf.SmoothDamp(headLookWeight, wantedHeadLookWeight, ref headLookWeightVelocity, headLookSmoothTime);
        if (neck == null || head == null) return;
        if (wantedHeadLookWeight <= 0f && headLookWeight < 0.001f)
        {
            headLookWeight = 0f;
            return;
        }

        RestoreAnimatedPose(neck);
        RestoreAnimatedPose(head);

        // animacja sama tez rusza glowa (np. rozglada sie), wiec liczy sie roznica do celu, a nie suma
        Vector3 face = transform.InverseTransformDirection(head.bone.forward);
        float faceYaw = Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg;
        float facePitch = -Mathf.Asin(Mathf.Clamp(face.y, -1f, 1f)) * Mathf.Rad2Deg;
        float turnYaw = (headLook.y - faceYaw) * headLookWeight;
        float turnPitch = (headLook.x - facePitch) * headLookWeight;

        TurnLookBone(neck, faceYaw, turnYaw * neckShare, turnPitch * neckShare);
        TurnLookBone(head, faceYaw + turnYaw * neckShare, turnYaw * (1f - neckShare), turnPitch * (1f - neckShare));
    }

    private LookBone CreateLookBone(HumanBodyBones humanBone)
    {
        Transform bone = animator.GetBoneTransform(humanBone);
        return bone == null ? null : new LookBone { bone = bone, animated = bone.localRotation, written = bone.localRotation };
    }

    // gdy Animator nie odswiezyl kosci (np. postac poza kadrem), obrot nie moze sie sumowac
    private static void RestoreAnimatedPose(LookBone look)
    {
        if (look.bone.localRotation != look.written) look.animated = look.bone.localRotation;
        look.bone.localRotation = look.animated;
    }

    private void TurnLookBone(LookBone look, float fromYaw, float yaw, float pitch)
    {
        Quaternion turn = Quaternion.Euler(0f, fromYaw + yaw, 0f) * Quaternion.Euler(pitch, 0f, 0f) * Quaternion.Euler(0f, -fromYaw, 0f);
        look.bone.rotation = transform.rotation * turn * Quaternion.Inverse(transform.rotation) * look.bone.rotation;
        look.written = look.bone.localRotation;
    }

    /// <summary>
    /// Gdzie patrzy glowa wzgledem ciala: x w gore (minus) i w dol (plus), y na boki.
    /// Waga 0 = neutralnie, glowa rusza sie tylko z animacji (tak jest w AI).
    /// </summary>
    public void SetHeadLook(Vector2 angles, float weight)
    {
        wantedHeadLook = angles;
        wantedHeadLookWeight = weight;
    }

    public void EnableAim(WeaponTypeSO weaponTypeSO)
    {
        if (aimConfigMap == null) return;
        if (weaponTypeSO == null) return;

        previousRig = currentRig;

        if (aimConfigMap.TryGetValue(weaponTypeSO.weaponType, out var cfg))
        {
            currentRig = cfg.aimRig;
            animator.SetFloat(aimAnimationIndexHash, cfg.animationIndex);
        }
        else
        {
            currentRig = null;
            Debug.LogWarning($"No aim config for {weaponTypeSO.weaponType}");
        }

        isAiming = true;
    }

    public void DisableAim()
    {
        isAiming = false;
    }

    private void SetupAimConfigDictionary()
    {
        if (weaponAimConfigs == null) return;
        aimConfigMap = new Dictionary<WeaponType, WeaponAimConfig>();

        foreach (var cfg in weaponAimConfigs)
        {
            if (aimConfigMap.ContainsKey(cfg.weaponType))
            {
                Debug.LogWarning($"Duplicate aim config for {cfg.weaponType}");
                continue;
            }
            aimConfigMap.Add(cfg.weaponType, cfg);
        }
    }

    private void SetupBodyAimTargets()
    {
        if (weaponAimConfigs == null) return;

        foreach (var cfg in weaponAimConfigs)
        {
            if (cfg.aimRig == null) continue;

            foreach (var bodyAim in cfg.aimRig.GetComponentsInChildren<MultiAimConstraint>(true))
            {
                var sources = bodyAim.data.sourceObjects;
                if (sources.Count == 0 || sources[0].transform == null || bodyAim.data.constrainedObject == null) continue;

                bodyAimTargets.Add(new BodyAimTarget
                {
                    spine = bodyAim.data.constrainedObject,
                    target = sources[0].transform,
                    restPosition = transform.InverseTransformPoint(sources[0].transform.position),
                    fromSpine = transform.InverseTransformPoint(sources[0].transform.position)
                        - transform.InverseTransformPoint(bodyAim.data.constrainedObject.position),
                });
            }
        }
    }

    /// <summary>Kat w gore (minus) i w dol (plus), pod jakim celuje postac. Zero = prosto, jak w AI.</summary>
    public void SetAimPitch(float pitch)
    {
        wantedAimPitch = Mathf.Clamp(pitch, -maxAimUp, maxAimDown) * aimPitchGain;
    }

    /// <summary>Przesuwa cele tulowia po luku wokol kregoslupa, wiec bron, rece i glowa ida za celownikiem.</summary>
    private void UpdateBodyAimTargets()
    {
        if (aimPitch == 0f && wantedAimPitch == 0f && crouchBlend <= 0f && !crouchMovedTargets) return;
        crouchMovedTargets = crouchBlend > 0f;

        aimPitch = Mathf.Lerp(aimPitch, wantedAimPitch, 1f - Mathf.Exp(-aimFollowSpeed * Time.deltaTime));
        if (Mathf.Abs(aimPitch - wantedAimPitch) < 0.01f) aimPitch = wantedAimPitch;

        Quaternion rotation = Quaternion.Euler(aimPitch, 0f, 0f);
        foreach (var bodyAim in bodyAimTargets)
        {
            Vector3 pivot = transform.InverseTransformPoint(bodyAim.spine.position);
            Vector3 standing = aimPitch == 0f ? bodyAim.restPosition : pivot + rotation * (bodyAim.restPosition - pivot);
            // w kucaniu cel schodzi razem z kregoslupem, inaczej postac celowalaby w gore
            Vector3 crouched = pivot + rotation * bodyAim.fromSpine;
            bodyAim.target.position = transform.TransformPoint(Vector3.Lerp(standing, crouched, crouchBlend));
        }
    }

    private void BlendRig(Rig rig, float targetWeight)
    {
        if (rig == null) return;
        rig.weight = Mathf.MoveTowards(rig.weight, targetWeight, aimLerpSpeed * Time.deltaTime);
    }

    public void PlayMeleeDeath()
    {
        if (!animator) return;

        animator.SetTrigger(meleeDeathParamHash);
    }

    public void PlayWeaponDeath()
    {
        if (!animator) return;

        animator.SetTrigger(weaponDeathParamHash);
    }

    /// <summary>Upadek na twarz po cichym zabojstwie, bez dlugiego zataczania sie.</summary>
    public void PlayDeathForward(float startTime)
    {
        if (animator) animator.CrossFadeInFixedTime("Death from weapon", 0.12f, 0, startTime);
    }

    /// <summary>Animacja, w ktorej postac teraz jest albo do ktorej wlasnie przechodzi.</summary>
    public int CurrentPose
    {
        get
        {
            if (!animator) return 0;
            return animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0).fullPathHash : animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
        }
    }

    public bool HasPose(int pose) => animator && pose != 0 && animator.HasState(0, pose);

    /// <summary>Od razu ostatnia klatka upadku.</summary>
    public void LieDown(int pose)
    {
        if (animator) animator.Play(pose, 0, 1f);
    }

    public void EnableRifleIdle()
    {
        if (isRifleIdle) return;

        isRifleIdle = true;
        animator.SetBool(rifleIdleHash, true);

        if (rifleIdleRig != null)
        {
            rifleIdleRig.weight = 1;
        }
    }

    public void DisableRifleIdle()
    {
        if (!isRifleIdle) return;

        isRifleIdle = false;
        animator.SetBool(rifleIdleHash, false);

        if (rifleIdleRig != null)
        {
            rifleIdleRig.weight = 0;
        }
    }

    /// <summary>Chod, bieg i sprint gracza (o tym, ktory z nich, decyduje parametr Speed). AI go nie wlacza, wiec jej animacje zostaja bez zmian.</summary>
    public void SetPlayerRun(bool running, bool withRifle, bool sprinting)
    {
        if (!animator) return;

        // sprint z karabinem ma wlasna animacje calego ciala
        carryRifle = running && withRifle && !sprinting;

        animator.SetBool(playerRunHash, running);
        // po biegu zostaje ostatnia poza, zeby nie mignela inna w czasie przejscia
        if (running) animator.SetFloat(playerRunRifleHash, withRifle ? 1f : 0f, 0.1f, Time.deltaTime);
    }

    /// <summary>Wolac co klatke w bloku: nogi ida w bok i do tylu, a cialo patrzy przed siebie. Kucanie ma na to wlasne animacje.</summary>
    public void HoldGuard(bool fists)
    {
        if (guardBody == null && !TryGetComponent(out guardBody)) guardBody = gameObject.AddComponent<GuardBody>();
        guardBody.Hold(fists, !crouching);
    }

    /// <summary>Kucanie gracza. Armed: bron palna w rece (przykleka na kolano). LongGun: karabin trzymany oburacz.</summary>
    public void SetCrouch(bool enabled, bool armed, bool longGun)
    {
        if (!animator) return;

        crouching = enabled;
        crouchArmed = armed;
        crouchLongGun = longGun;
        animator.SetBool(crouchHash, enabled);
    }

    private void UpdateCrouch()
    {
        crouchBlend = Mathf.MoveTowards(crouchBlend, crouching ? 1f : 0f, crouchBlendSpeed * Time.deltaTime);

        if (crouching)
        {
            Vector3 local = transform.InverseTransformDirection(agent.velocity);
            animator.SetFloat(crouchXHash, local.x, dampTime, Time.deltaTime);
            animator.SetFloat(crouchZHash, local.z, dampTime, Time.deltaTime);
            animator.SetFloat(crouchArmedHash, crouchArmed ? 1f : 0f, dampTime, Time.deltaTime);
        }

        if (crouchArmsLayer < 0) return;

        // ciosy i reakcje na cios maja wlasne animacje calego ciala
        AnimatorStateInfo state = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);
        bool ownArms = crouching && !crouchLongGun && !isAiming && state.IsName(CrouchState);
        animator.SetLayerWeight(
            crouchArmsLayer,
            Mathf.MoveTowards(animator.GetLayerWeight(crouchArmsLayer), ownArms ? 1f : 0f, aimLerpSpeed * Time.deltaTime));
    }

    /// <summary>Praca mlotkiem w petli. Predkosc: ile uderzen na sekunde.</summary>
    public void SetBuilding(bool enabled, float hitsPerSecond)
    {
        if (!animator) return;

        animator.SetFloat(buildSpeedHash, hitsPerSecond);
        animator.SetBool(buildingHash, enabled);
    }

    /// <summary>Kladzenie sie, spanie i wstawanie. Speed -1 puszcza klip od tylu.</summary>
    public void PlaySleepState(string state, float blend, float startTime, float speed)
    {
        animator.SetFloat(sleepSpeedHash, speed);
        animator.CrossFadeInFixedTime(state, blend, 0, startTime);
    }

    public void PlayStanding(float blend) => animator.CrossFadeInFixedTime("Idle Walk Run", blend, 0);

    public void PlayClimb(float blend) => animator.CrossFadeInFixedTime("Climb Ladder", blend, 0);

    /// <summary>Ktory moment kroku po drabinie: 0-1, dalej od poczatku.</summary>
    public void SetClimbTime(float time) => animator.SetFloat(climbTimeHash, Mathf.Repeat(time, 1f));

    /// <summary>Kroki w miejscu, np. na drabince, gdzie agent stoi. Zero wylacza.</summary>
    public void SetWalkInPlace(float speed) => walkInPlace = speed;

    /// <summary>Zaciska prawa dlon na trzonku. Animacje chodu i stania maja otwarte palce.</summary>
    public void SetMeleeGrip(bool enabled) => meleeGrip = enabled;

    public void PlayMeleeEquip()
    {
        if (!animator) return;

        handAnimationIsRanged = false;
        animator.SetTrigger(meleeEquipHash);
    }

    public void PlayMeleeAttack(int? index = null)
    {
        if (!animator) return;

        // TODO: Refactor
        int chosenIndex = index ?? UnityEngine.Random.Range(1, 4);
        animator.SetInteger(meleeAttackIndexHash, chosenIndex);
        animator.SetTrigger(meleeAttackHash);
    }

    /// <summary>Cios gracza calym cialem, od wybranego momentu klipu (w sekundach).</summary>
    public void PlayMeleeState(string state, float startTime, float speed, float blend)
    {
        if (!animator) return;

        animator.SetFloat(meleeSpeedHash, speed);
        animator.CrossFadeInFixedTime(state, blend, 0, startTime);
    }

    /// <summary>Koniec ciosu: powrot do stania albo od razu do biegu.</summary>
    public void EndMeleeState(bool moving, float blend)
    {
        if (!animator) return;

        animator.CrossFadeInFixedTime(crouching ? CrouchState : moving ? "Player Run" : "Idle Walk Run", blend, 0);
    }

    /// <summary>Blok: rece trzymaja bron przed soba, nogi chodza normalnie.</summary>
    public void SetMeleeBlock(bool blocking, bool fists = false)
    {
        if (!animator) return;

        string state = !blocking ? "Empty" : fists ? "Fist Block" : "Melee Block";
        animator.CrossFadeInFixedTime(state, blocking ? 0.07f : 0.18f, animator.GetLayerIndex(MeleeLayer), blocking && fists ? FistBlockPose : 0f);
    }

    public void PlayMeleeBlockHit(bool fists = false)
    {
        if (!animator) return;

        // dwie rozne zaslony, zeby seria ciosow nie wygladala jak powtorka
        bool high = UnityEngine.Random.value < 0.5f;
        string state = !fists ? "Melee Block Hit" : high ? "Fist Block Hit 2" : "Fist Block Hit";
        float start = !fists ? 0.1f : high ? FistBlockHighStart : FistBlockHitStart;
        animator.CrossFadeInFixedTime(state, 0.04f, animator.GetLayerIndex(MeleeLayer), start);
    }

    /// <summary>Postac dostala: zgina sie albo leci w bok, zaleznie skad przyszedl cios (kierunek lokalny).</summary>
    public void PlayHurt(Vector3 from, float seconds)
    {
        if (!animator) return;

        string state = from.x < -0.75f ? "Hurt Left" : from.x > 0.75f ? "Hurt Right" : UnityEngine.Random.value < 0.5f ? "Hurt Face" : "Hurt Front";
        animator.SetFloat(meleeSpeedHash, Mathf.Clamp(1.1f / Mathf.Max(0.1f, seconds), 0.9f, 1.8f));
        animator.CrossFadeInFixedTime(state, 0.05f, 0, 0.08f);
    }

    /// <summary>Krotkie zatrzymanie animacji przy trafieniu, zeby cios mial ciezar.</summary>
    public void Freeze(float seconds)
    {
        if (!animator || seconds <= 0f) return;

        if (freezeRoutine != null) StopCoroutine(freezeRoutine);
        freezeRoutine = StartCoroutine(FreezeRoutine(seconds));
    }

    private IEnumerator FreezeRoutine(float seconds)
    {
        animator.speed = 0.02f;
        yield return new WaitForSeconds(seconds);
        animator.speed = 1f;
        freezeRoutine = null;
    }

    public void PlayMeleeDisarm()
    {
        if (!animator) return;

        handAnimationIsRanged = false;
        animator.SetTrigger(meleeDisarmHash);
    }

    public void PlayRangedEquip()
    {
        if (!animator) return;

        handAnimationIsRanged = true;
        animator.SetTrigger(meleeEquipHash);
    }

    public void PlayRangedDisarm()
    {
        if (!animator) return;

        handAnimationIsRanged = true;
        animator.SetTrigger(meleeDisarmHash);
    }

    /// <summary>Ile sekund po chwycie pistolet jest juz przed postacia.</summary>
    public float PistolDrawTail => Mathf.Max(0f, pistolClipEnd - pistolGrabTime) / pistolDrawSpeed;

    /// <summary>Wyciaga pistolet zza paska. W chwili chwytu leci OnRangedEquiped.</summary>
    public void PlayPistolDraw() => PlayPistol(PistolMove.Draw, pistolClipStart, pistolDrawSpeed);

    /// <summary>Wklada pistolet za pasek. Gdy dlon jest na miejscu, leci OnRangedDisarm.</summary>
    public void PlayPistolHolster() => PlayPistol(PistolMove.Holster, pistolClipEnd, -pistolHolsterSpeed);

    private void PlayPistol(PistolMove move, float startTime, float speed)
    {
        if (!animator) return;

        pistolMove = move;
        pistolMoved = false;
        pistolStartFrame = Time.frameCount;
        pistolStartedAt = Time.time;
        animator.SetFloat(pistolSpeedHash, speed);
        animator.CrossFadeInFixedTime(PistolState, PistolBlendIn, animator.GetLayerIndex(MeleeLayer), startTime);
    }

    /// <summary>Trwa wyciaganie albo chowanie pistoletu, razem z ruchem reki po chwycie.</summary>
    public bool IsPistolMoving => pistolMove != PistolMove.None;

    /// <summary>Przerywa ruch, zanim dlon dotknela pistoletu.</summary>
    public void CancelPistol()
    {
        if (pistolMove == PistolMove.None) return;

        pistolMove = PistolMove.None;
        animator.CrossFadeInFixedTime("Empty", PistolBlendOut, animator.GetLayerIndex(MeleeLayer));
    }

    // bez zdarzen w klipie, bo ten sam klip leci w obie strony
    private void UpdatePistolMove()
    {
        // stan wlacza sie dopiero po odswiezeniu animatora
        if (pistolMove == PistolMove.None || Time.frameCount <= pistolStartFrame + 1) return;

        int layer = animator.GetLayerIndex(MeleeLayer);
        AnimatorStateInfo state = animator.IsInTransition(layer) ? animator.GetNextAnimatorStateInfo(layer) : animator.GetCurrentAnimatorStateInfo(layer);
        if (!state.IsName(PistolState) || Time.time - pistolStartedAt > PistolTimeout)
        {
            // przerwane inna animacja: pistolet i tak trafia na miejsce
            MovePistol();
            pistolMove = PistolMove.None;
            return;
        }

        bool draw = pistolMove == PistolMove.Draw;
        float time = state.normalizedTime * PistolClipLength(layer);
        if (draw ? time >= pistolGrabTime : time <= pistolGrabTime) MovePistol();
        if (draw ? time < pistolClipEnd : time > pistolClipStart) return;

        pistolMove = PistolMove.None;
        animator.CrossFadeInFixedTime("Empty", PistolBlendOut, layer);
    }

    // dlugosc ze stanu jest podzielona przez tempo, wiec bierzemy ja z samego klipu
    private float PistolClipLength(int layer)
    {
        AnimatorClipInfo[] clips = animator.IsInTransition(layer) ? animator.GetNextAnimatorClipInfo(layer) : animator.GetCurrentAnimatorClipInfo(layer);
        return clips.Length > 0 ? clips[0].clip.length : 0f;
    }

    private void MovePistol()
    {
        if (pistolMoved) return;

        pistolMoved = true;
        if (pistolMove == PistolMove.Draw) OnRangedEquiped?.Invoke();
        else OnRangedDisarm?.Invoke();
    }

    public void MeleeEquippedOverShoulder()
    {
        Debug.Log("Animator Facade: MeleeEquippedOverShoulder");
        if (handAnimationIsRanged) OnRangedEquiped?.Invoke();
        else OnMeleeEquiped?.Invoke();
    }

    public void MeleeDisarmOverShoulder()
    {
        Debug.Log("Animator Facade: MeleeDisarmOverShoulder");
        if (handAnimationIsRanged) OnRangedDisarm?.Invoke();
        else OnMeleeDisarm?.Invoke();
    }

    public void MeleeAttackHit()
    {
        Debug.Log("Animator Facade: MeleeAttackHit");
        OnMeleeAttackHit?.Invoke();
    }

    public void MeleeAttackEnd()
    {
        Debug.Log("Animator Facade: MeleeAttackEnd");
        OnMeleeAttackEnd?.Invoke();
    }
}

[System.Serializable]
public class WeaponAimConfig
{
    public WeaponType weaponType;
    public float animationIndex;
    public Rig aimRig;
}
