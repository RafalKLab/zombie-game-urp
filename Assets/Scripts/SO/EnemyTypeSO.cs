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

    [Header("Chase")]
    public float chaseSpeed;
    public float detectRadius;
    [Tooltip("Z tej odleglosci odpuszcza pogon. 0 = Detect Radius.")]
    public float loseRadius;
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
