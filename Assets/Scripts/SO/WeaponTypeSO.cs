using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/WeaponType")]
public class WeaponTypeSO : ScriptableObject
{
    [Header("Identity")]
    public string weaponName;
    public WeaponType weaponType;

    [Header("Reload")]
    [Min(1)] public int magazineCapacity = 1;
    public WeaponAmmoItemSO requiredAmmoItemSO;
    public float reloadTime = 1f;

    [Header("Reload audio")]
    public AudioClip reloadClip;
    [Range(0f, 1f)] public float reloadVolume = 1f;

    [Header("Combat")]
    [Min(0f)] public float damage = 10f;
    [Min(0f)] public float range = 20f;
    [Min(0f)] public float effectiveRange = 20f;

    [Range(0f, 1f)]
    public float accuracy = 0.9f;

    [Min(0f)]
    public float maxSpreadAngle = 10f;

    [Range(0f, 1f)] public float accuracyOutEffectiveRange = 0.4f;

    [Tooltip("Seconds between shots")]
    [Min(0f)] public float shootCooldown = 0.2f;

    [Header("Recoil (stopnie, tylko gdy strzela gracz)")]
    [Tooltip("O ile jeden strzal podbija celownik w gore")]
    [Min(0f)] public float recoilUp = 1f;

    [Tooltip("O ile najwyzej jeden strzal rzuca celownik w bok, losowo w lewo albo w prawo")]
    [Min(0f)] public float recoilSide = 0.5f;

    [Tooltip("Losowosc odrzutu w gore: 0 = zawsze tyle samo, 1 = od zera do dwa razy tyle, powyzej 1 czasem szarpnie w dol")]
    [Range(0f, 2f)] public float recoilRandomness = 0.3f;

    [Tooltip("Jak szybko celownik wraca po serii (stopnie na sekunde)")]
    [Min(0f)] public float recoilRecovery = 10f;

    [Header("Shot cooldown audio")]
    public AudioClip shotCooldownClip;
    [Range(0f, 1f)] public float shotCooldownVolume = 1f;

    [Tooltip("How many valid targets can be damaged by a single shot (penetration)")]
    [Min(1)] public int maxPenetrations = 1;

    [Header("Raycast")]
    [Tooltip("Layers that the shot raycast can hit (e.g., Environment + EnemyHitbox)")]
    public LayerMask layerMask;

    [Header("Visual")]
    public Transform prefab;
    public TracerTypeSO tracerTypeSO;
    [Tooltip("Blysk z lufy przy strzale. Puste = bez blysku.")]
    public MuzzleFlash muzzleFlashPrefab;

    [Header("Noise")]
    [Tooltip("Z ilu metrow zombie slysza strzal.")]
    [Min(0f)] public float noiseRadius = 40f;

    [Header("Shot audio")]
    public AudioClip shotClip;
    [Range(0f, 1f)] public float shotVolume = 1f;
}

public enum WeaponType
{
    Pistol,
    Rifle,
    Melee
}
