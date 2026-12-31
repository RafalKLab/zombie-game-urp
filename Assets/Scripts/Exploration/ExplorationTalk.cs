using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Co osoba w terenie mowi przez radio. Mniej wiecej, bez dokladnych liczb.</summary>
public static class ExplorationTalk
{
    private const int LittleUpTo = 3;
    private const int SomeUpTo = 9;

    private static ExplorationSettingsSO Settings => ExplorationSettingsSO.Instance;

    public static string Static => "...kshhh...   Nothing but static. Try again a bit later.";

    public static string Report(TripData trip) => $"{Feeling(trip)}\n\n{trip.doing}\n\n{Found(trip)}\n\n{Plan(trip)}";

    public static string AnswerComeBack(TripData trip) => $"Okay, turning back. {Arrival(trip)}";

    public static string AnswerKeepGoing(TripData trip, bool agrees)
    {
        if (agrees) return $"Got it, I'll keep looking. I'll be home by {Clock(trip.latestReturn)} at the latest.";
        return trip.turnBackReason switch
        {
            TurnBackReason.Hurt => $"No way. I'm hurt, I'm going home. {Arrival(trip)}",
            TurnBackReason.FullPack => $"I can't carry any more. {Arrival(trip)}",
            _ => $"It's too late for that. {Arrival(trip)}",
        };
    }

    public static string Clock(float totalHours)
    {
        int minutes = Mathf.RoundToInt(Mathf.Repeat(totalHours, 24f) * 60f) % (24 * 60);
        return $"{minutes / 60}:{minutes % 60:00}";
    }

    private static string Feeling(TripData trip)
    {
        float health = ExplorationSimulation.HealthPart(trip);
        var words = new List<string>
        {
            health > 0.85f ? "I'm fine" : health > 0.6f ? "A few bruises, nothing serious" : health > 0.35f ? "I'm hurt, but I can walk" : "I'm in bad shape",
        };
        if (FatigueSettingsSO.Instance.LevelAt(trip.person.hoursAwake) != FatigueLevel.Rested) words.Add("pretty tired");
        if (trip.person.missedMeals > 0) words.Add("very hungry");
        return string.Join(", ", words) + ".";
    }

    private static string Found(TripData trip)
    {
        List<string> things = trip.loot
            .Select(entry => (type: GameCatalogSO.Find<ResourceTypeSO>(entry.resource), entry.amount))
            .Where(entry => entry.type != null)
            .Select(entry => $"{HowMuch(entry.amount)} {entry.type.displayName.ToLowerInvariant()}").ToList();
        if (trip.weapons.Count > 0) things.Add("a weapon");
        if (things.Count == 0) return "Nothing useful so far.";

        string list = things.Count == 1 ? things[0] : $"{string.Join(", ", things.Take(things.Count - 1))} and {things[^1]}";
        return $"I've got {list}.";
    }

    private static string HowMuch(int amount) => amount <= LittleUpTo ? "a little" : amount <= SomeUpTo ? "some" : "a lot of";

    private static string Plan(TripData trip)
    {
        if (trip.phase == TripPhase.GoingHome)
        {
            string why = trip.turnBackReason switch
            {
                TurnBackReason.Hurt => "I can't go on like this. ",
                TurnBackReason.FullPack => "My pack is full. ",
                _ => "",
            };
            return $"{why}I'm heading home. {Arrival(trip)}";
        }

        bool overnight = Mathf.Floor(trip.latestReturn / 24f) > Mathf.Floor(trip.clock / 24f) && !Settings.IsCampTime(trip.clock);
        return $"I want to look around some more{(overnight ? " and camp out here tonight" : "")}. Home by {Clock(trip.latestReturn)}.";
    }

    private static string Arrival(TripData trip)
    {
        float hours = trip.returnAt - trip.clock;
        return hours < 0.4f ? "I'm almost there." : $"I'll be there around {Clock(trip.returnAt)}.";
    }
}
