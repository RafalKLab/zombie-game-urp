/// <summary>Kogos takiego gracz moze zabic po cichu od tylu: zombie albo czlowiek.</summary>
public interface IStealthVictim
{
    /// <summary>False, gdy ofiara nie zyje, jest juz trzymana albo wlasnie walczy z napastnikiem.</summary>
    bool CanBeStealthKilledBy(CharacterCore attacker);

    /// <summary>Ofiara stoi w miejscu, dopoki trwa zamach.</summary>
    void HoldForStealth(bool held);

    /// <summary>Zabija zawsze, niezaleznie od zycia. Cialo pada na twarz. FallStart: od ktorej sekundy klipu upadku (wiecej = pada szybciej).</summary>
    void KillByStealth(float fallStart);
}
