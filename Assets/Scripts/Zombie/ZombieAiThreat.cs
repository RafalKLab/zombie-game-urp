using UnityEngine;

/// <summary>Czesc ZombieAi: to, co z boku widza ludzie, gdy oceniaja zagrozenie.</summary>
public partial class ZombieAi
{
    /// <summary>Zywy i na nogach (albo tylko przewrocony). Spiacego i zajetego halasem lepiej nie ruszac.</summary>
    public bool IsThreat => !health.IsDead && activeState is not (State.Dead or State.Asleep or State.WakingUp or State.Lured);

    public bool IsHunting(Transform victim) => activeState == State.Chase && chaseTarget == victim;
    public bool IsHuntingAnyone => activeState == State.Chase && chaseTarget != null;

    /// <summary>Za ile sekund trafi go cios, ktory zombie juz zaczelo. Nieskonczonosc = nic nie leci.</summary>
    public float GetTimeToHit(Transform victim)
    {
        if (currentAttack == null || chaseTarget != victim || nextHit >= currentAttack.hitTimes.Length) return float.PositiveInfinity;
        return Mathf.Max(0f, (currentAttack.hitTimes[nextHit] - attackClock) / currentAttack.speed);
    }
}
