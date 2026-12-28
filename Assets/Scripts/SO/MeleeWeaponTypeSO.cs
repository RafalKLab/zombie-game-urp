using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/MeleeWeaponType")]
public class MeleeWeaponTypeSO : ScriptableObject
{
    [Header("Identity")]
    public string weaponName;
    public WeaponType weaponType;

    [Header("Combat")]
    [Min(0f)] public float damage = 10f;
    [Min(0f)] public float range = 20f;
    [Min(0f)] public float hitCooldown = 1f;
    public LayerMask targetableMask;

    [Header("Player attacks")]
    [Tooltip("Seria pod lewym przyciskiem. Puste = gracz bije po staremu (Damage, Range, Hit Cooldown).")]
    public MeleeAttack[] combo;
    [Tooltip("Cios po przytrzymaniu lewego przycisku.")]
    public MeleeAttack heavyAttack;
    [Tooltip("Ile sekund trzeba trzymac przycisk, zeby wyszedl mocny cios.")]
    [Min(0.05f)] public float heavyHoldTime = 0.22f;
    public MeleeEffectsSO effects;
    public MeleeBlock block = new MeleeBlock();
    [Tooltip("Ciche zabojstwo od tylu, w kucaniu. Zawsze zabija.")]
    public StealthAttack stealth = new StealthAttack();

    public bool HasCombo => combo != null && combo.Length > 0;

    [Header("Visual")]
    public MeleeWeapon prefab;

    [Header("Hit audio")]
    public AudioClip hitFleshClip;
    [Range(0f, 1f)] public float hitFleshClipVolume = 1f;
}
