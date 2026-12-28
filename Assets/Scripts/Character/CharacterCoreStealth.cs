/// <summary>Czesc CharacterCore: ciche zabojstwo, zarowno gdy ta postac zabija, jak i gdy jest ofiara.</summary>
public partial class CharacterCore : IStealthVictim
{
    private bool heldForStealth;
    private bool fallForward;
    private float fallStart;

    /// <summary>Gracz moze teraz zabic kogos po cichu. Pokazuje to HUD.</summary>
    public bool StealthKillReady { get; set; }

    public bool CanBeStealthKilledBy(CharacterCore attacker)
    {
        return !isDead && !IsDirectControl && !heldForStealth
            && (aiTarget == null || aiTarget.transform.root != attacker.transform.root);
    }

    public void HoldForStealth(bool held)
    {
        heldForStealth = held;
        if (isDead) return;

        ResetPath();
        if (TryGetComponent(out CharacterAi ai)) ai.enabled = !held;
    }

    public void KillByStealth(float fallStart)
    {
        this.fallStart = fallStart;
        fallForward = true;
        health.TakeDamage(health.CurrentHealth + health.MaxHealth);
    }
}
