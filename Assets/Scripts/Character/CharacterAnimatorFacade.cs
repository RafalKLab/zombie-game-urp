using System;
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
    }

    private readonly List<BodyAimTarget> bodyAimTargets = new List<BodyAimTarget>();
    private float wantedAimPitch;
    private float aimPitch;

    private int rifleCarryLayer = -1;
    private bool carryRifle = false;

    // rozgladanie sie: x = gora/dol, y = na boki
    private class LookBone
    {
        public Transform bone;
        public Quaternion animated;
        public Quaternion written;
    }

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

        playerRunHash = Animator.StringToHash(playerRun);
        playerRunRifleHash = Animator.StringToHash(playerRunRifle);
        buildingHash = Animator.StringToHash(building);
        buildSpeedHash = Animator.StringToHash(buildSpeed);

        rifleCarryLayer = animator.GetLayerIndex(rifleCarryLayerName);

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
            animator.SetLayerWeight(
                rifleCarryLayer,
                Mathf.MoveTowards(animator.GetLayerWeight(rifleCarryLayer), carryRifle ? rifleCarryWeight : 0f, aimLerpSpeed * Time.deltaTime)
            );
        }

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
        if (aimPitch == 0f && wantedAimPitch == 0f) return;

        aimPitch = Mathf.Lerp(aimPitch, wantedAimPitch, 1f - Mathf.Exp(-aimFollowSpeed * Time.deltaTime));
        if (Mathf.Abs(aimPitch - wantedAimPitch) < 0.01f) aimPitch = wantedAimPitch;

        Quaternion rotation = Quaternion.Euler(aimPitch, 0f, 0f);
        foreach (var bodyAim in bodyAimTargets)
        {
            Vector3 pivot = transform.InverseTransformPoint(bodyAim.spine.position);
            bodyAim.target.position = transform.TransformPoint(
                aimPitch == 0f ? bodyAim.restPosition : pivot + rotation * (bodyAim.restPosition - pivot));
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

    /// <summary>Praca mlotkiem w petli. Predkosc: ile uderzen na sekunde.</summary>
    public void SetBuilding(bool enabled, float hitsPerSecond)
    {
        if (!animator) return;

        animator.SetFloat(buildSpeedHash, hitsPerSecond);
        animator.SetBool(buildingHash, enabled);
    }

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
