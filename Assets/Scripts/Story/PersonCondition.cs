using System.Collections.Generic;
using UnityEngine;

/// <summary>Stan osoby w kilku slowach: zmeczenie, rany, glod.</summary>
public static class PersonCondition
{
    private const float InjuredBelow = 0.7f;
    private const float BadlyInjuredBelow = 0.35f;
    private const int StarvingAfter = 3;

    /// <summary>Puste, gdy nic jej nie dolega.</summary>
    public static List<string> Describe(PlayableCharacter person, bool withInjuries = true)
    {
        var words = new List<string>();
        if (person.TryGetComponent(out CharacterFatigue fatigue) && fatigue.Level != FatigueLevel.Rested) words.Add(fatigue.Stage.label);

        Health health = person.GetComponent<Health>();
        // glod zmniejsza maksimum i ma wlasne slowo, wiec rany licza sie od tego, co ta osoba moze teraz miec
        float left = health.CurrentHealth / Mathf.Max(1f, health.MaxHealth);
        if (withInjuries && left < InjuredBelow) words.Add(left < BadlyInjuredBelow ? "Badly injured" : "Injured");

        if (person.TryGetComponent(out CharacterHunger hunger) && hunger.MissedMeals > 0)
            words.Add(hunger.MissedMeals >= StarvingAfter ? "Starving" : "Hungry");
        return words;
    }
}
