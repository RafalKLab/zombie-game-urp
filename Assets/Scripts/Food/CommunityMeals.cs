using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// O polnocy kazdy zjada z zapasow bazy jedna porcje. Komu zabraknie, ten glodnieje.
/// Gdy jedzenia jest za malo, pierwsi jedza najbardziej glodni.
/// </summary>
public class CommunityMeals : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private ResourceTypeSO food;
    [SerializeField, Min(1)] private int foodPerPerson = 1;
    [Tooltip("Jaka czesc pelnego zdrowia leczy posilek.")]
    [SerializeField, Range(0f, 1f)] private float mealHeal = 0.3f;
    [Tooltip("O ile mniej zdrowia i kondycji ma osoba po kolejnych dniach bez jedzenia. Dzien po ostatnim umiera.")]
    [SerializeField] private float[] hungerPenalties = { 0.15f, 0.35f, 0.7f, 0.9f };

    private IEnumerator Start()
    {
        if (DayNightManager.Instance != null) DayNightManager.Instance.OnDayChanged += ServeMeal;

        // posilki z polnocy, ktore minely, gdy gracz byl na wyprawie; napisy maja byc widoczne
        int missed = GameSave.MissedMidnights;
        while (missed > 0 && (LoadingScreenUI.IsLoading || ExpeditionTravel.IsTravelling)) yield return null;
        for (int i = missed - 1; i >= 0; i--) ServeMeal(DayNightManager.Instance.CurrentDay - i);
    }

    private void OnDestroy()
    {
        if (DayNightManager.Instance != null) DayNightManager.Instance.OnDayChanged -= ServeMeal;
    }

    private void ServeMeal(int day)
    {
        CharacterHunger[] people = CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Where(person => person != null && !person.GetCharacterAi().IsDead && !ExplorationManager.WasAwayAt(person, (day - 1) * 24f))
            .Select(person => person.TryGetComponent(out CharacterHunger hunger) ? hunger : person.gameObject.AddComponent<CharacterHunger>())
            .OrderByDescending(person => person.MissedMeals)
            .ThenBy(person => person.GetComponent<Health>().CurrentHealth)
            .ToArray();
        if (people.Length == 0) return;

        int fedCount = Mathf.Min(people.Length, resourceManager.GetResourceAmount(food) / foodPerPerson);
        resourceManager.AddResourceAmount(food, -fedCount * foodPerPerson);
        foreach (CharacterHunger person in people.Take(fedCount)) person.Eat(mealHeal);

        var starved = new List<CharacterHunger>();
        var hungry = new List<CharacterHunger>();
        foreach (CharacterHunger person in people.Skip(fedCount))
            (person.MissMeal(hungerPenalties) ? hungry : starved).Add(person);

        if (fedCount > 0) NotifyEaten(fedCount, people.Length);
        foreach (IGrouping<float, CharacterHunger> group in hungry.GroupBy(person => person.Penalty))
            Notify(NamesOf(group.ToArray(), people.Length), "Hungry: max health, stamina", $"-{Mathf.RoundToInt(group.Key * 100f)}%", true);
        foreach (CharacterHunger person in starved) Notify(NameOf(person), "Starved to death", "", true);
    }

    /// <summary>Glod kogos, kto wrocil z terenu. Na eksploracji nikt nie ginie, wiec najwyzej ostatnia kara.</summary>
    public void RestoreHunger(PlayableCharacter person, int missedMeals)
    {
        int missed = Mathf.Min(missedMeals, hungerPenalties.Length);
        CharacterHunger hunger = person.TryGetComponent(out CharacterHunger existing) ? existing : person.gameObject.AddComponent<CharacterHunger>();
        hunger.Restore(missed, hungerPenalties[missed - 1]);
    }

    private void NotifyEaten(int fedCount, int peopleCount)
    {
        int left = resourceManager.GetResourceAmount(food);
        bool runningOut = left < peopleCount * foodPerPerson;
        string title = fedCount == peopleCount ? "Everyone ate" : $"{fedCount} of {peopleCount} ate";
        Notify(title, runningOut ? $"Food left: {left} - find more" : $"Food left: {left}", $"-{fedCount * foodPerPerson}", runningOut);
    }

    private void Notify(string title, string detail, string amount, bool isBad)
    {
        ItemNotifications.Notify(new CommunityMessage { icon = food.icon, title = title, detail = detail, amount = amount, isBad = isBad });
    }

    private static string NamesOf(CharacterHunger[] group, int peopleCount)
    {
        if (group.Length == peopleCount && peopleCount > 1) return "Everyone";
        return group.Length <= 2 ? string.Join(", ", group.Select(NameOf)) : $"{group.Length} people";
    }

    private static string NameOf(CharacterHunger person) => person.GetComponent<CharacterCore>().GetCharacterSO().characterName;
}
