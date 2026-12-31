using UnityEngine;

/// <summary>Co daja poziomy umiejetnosci w walce i ruchu. Po kilka procent na poziom, pierwszy poziom nie daje nic.</summary>
public static class SkillEffects
{
    private const float PerLevel = 0.03f;

    /// <summary>Mnoznik obrazen bronia biala.</summary>
    public static float MeleeDamage(Component person) => 1f + BonusOf(person, SkillType.Fighting);
    /// <summary>Mnoznik rozrzutu i czasu celowania: mniej = lepiej.</summary>
    public static float Aiming(Component person) => 1f - BonusOf(person, SkillType.Shooting);
    /// <summary>Mnoznik kosztu sprintu.</summary>
    public static float SprintCost(Component person) => 1f - BonusOf(person, SkillType.Agility);

    private static float BonusOf(Component person, SkillType type) =>
        person.TryGetComponent(out CharacterSkills skills) ? PerLevel * (skills.GetLevel(type) - 1) : 0f;
}
