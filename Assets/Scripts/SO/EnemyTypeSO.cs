using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/EnemyType")]
public class EnemyTypeSO : ScriptableObject
{
    public Transform prefab;
    public string enemyTypeName;
    public float maxHealth;

    [Header("Wander")]
    public float wanderSpeed;
    public float wanderRadius;
    public float idleTimeMin;
    public float idleTimeMax;

    [Header("Senses")]
    [Tooltip("Kat widzenia przed soba, w stopniach. Jak daleko widzi: Detect Radius. Kucajacego widzi z 40% tej odleglosci.")]
    [Range(10f, 360f)] public float viewAngle = 130f;
    [Tooltip("Sluch: 1 = slyszy halas z jego pelnej odleglosci, 0.5 = z polowy, 0 = gluchy.")]
    [Min(0f)] public float hearing = 1f;
    [Tooltip("Predkosc, gdy idzie sprawdzic ciche dzwieki (bieg, walka).")]
    public float investigateWalkSpeed = 2f;
    [Tooltip("Predkosc, gdy idzie do strzalow albo tam, gdzie zgubil cel.")]
    public float investigateRunSpeed = 3.5f;
    [Tooltip("Ile sekund (od, do) rozglada sie na miejscu.")]
    public Vector2 lookAroundTime = new Vector2(4f, 7f);
    [Tooltip("Szansa, ze stojac bez celu odkreci sie w losowa strone.")]
    [Range(0f, 1f)] public float idleTurnChance = 0.35f;

    [Header("Chase")]
    public float chaseSpeed;
    public float detectRadius;
    [Tooltip("Z tej odleglosci odpuszcza pogon. 0 = Detect Radius.")]
    public float loseRadius;
    [Tooltip("Po tylu sekundach bez widoku i dzwieku gubi cel i idzie tam, gdzie ostatnio go widzial.")]
    [Min(0f)] public float loseSightTime = 5f;
    [Tooltip("O ile predkosc pogoni rozni sie miedzy zombie, 0.1 = do 10% w obie strony.")]
    [Range(0f, 0.5f)] public float chaseSpeedSpread;

    [Header("Attack")]
    public float attackDamage;
    public float attackRange;
    public float attackRangeBonus;
    public float attackCooldown;
    [Tooltip("Ataki do wyboru. Puste = jeden stary cios z pol powyzej.")]
    public ZombieAttack[] attacks;
    [Tooltip("Przerwa miedzy atakami (od, do), w sekundach.")]
    public Vector2 attackPause = new Vector2(0.2f, 0.7f);
}
