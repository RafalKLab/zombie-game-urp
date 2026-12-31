using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Liczy, co dzieje sie z osoba w terenie. Nie potrzebuje sceny: mozna policzyc naraz kilka godzin,
/// np. gdy gracz byl w tym czasie w sklepie. Nikt tu nie ginie.
/// </summary>
public static class ExplorationSimulation
{
    private const float Step = 0.25f;
    private const float DarkFrom = 19f;
    private const int MaxLog = 6;

    private static readonly string[] Houses = { "farmhouse", "gas station", "trailer park", "motel", "garage", "school bus", "church", "hunting cabin", "roadside diner" };

    private static ExplorationSettingsSO Settings => ExplorationSettingsSO.Instance;

    /// <summary>Osoba minela ostatni plot. Od teraz liczy sie czas.</summary>
    public static void Begin(TripData trip, PersonData person, float now)
    {
        trip.person = person;
        trip.phase = TripPhase.Exploring;
        trip.startedAt = trip.clock = now;
        trip.latestReturn = Settings.LatestReturn(now, trip.LevelOf(SkillType.Exploration));
        trip.nextContact = now;
        trip.doing = "I just left, still walking down the road.";
        PlanNextEvent(trip);
    }

    /// <summary>Liczy wyprawe do tej godziny. Konczy wczesniej, gdy osoba wroci.</summary>
    public static void Advance(TripData trip, float now)
    {
        while (trip.IsOut && trip.clock < now)
        {
            float next = Mathf.Min(now, trip.clock + Step, trip.phase == TripPhase.GoingHome ? trip.returnAt : trip.nextEvent);
            bool midnight = Mathf.Floor(next / 24f) > Mathf.Floor(trip.clock / 24f);
            PassTime(trip, Mathf.Max(0f, next - trip.clock));
            trip.clock = Mathf.Max(trip.clock, next);
            if (midnight) Eat(trip);

            if (trip.phase == TripPhase.GoingHome)
            {
                if (trip.clock >= trip.returnAt) Finish(trip);
            }
            else if (trip.clock >= trip.latestReturn - Settings.walkHome) TurnBack(trip, TurnBackReason.TimeUp);
            else if (trip.clock >= trip.nextEvent) RunEvent(trip);
        }
    }

    /// <summary>Kto wroci pierwszy i kiedy. Reszta wypraw jest policzona do tej samej godziny. Null, gdy nikogo nie ma w terenie.</summary>
    public static TripData AdvanceToFirstReturn(List<TripData> trips, ref float now)
    {
        while (trips.Exists(trip => trip.IsOut))
        {
            foreach (TripData trip in trips) Advance(trip, now);
            TripData back = trips.Where(trip => trip.phase == TripPhase.Home && !trip.personIsHome).OrderBy(trip => trip.returnAt).FirstOrDefault();
            if (back != null) return back;
            now += Step;
        }
        return null;
    }

    public static void TurnBack(TripData trip, TurnBackReason reason)
    {
        trip.phase = TripPhase.GoingHome;
        trip.turnBackReason = reason;
        trip.returnAt = Mathf.Min(trip.clock + Settings.walkHome, Mathf.Max(trip.latestReturn, trip.clock));
        trip.doing = "I'm on my way home.";
    }

    /// <summary>Szuka dalej, chociaz juz wracal. Tylko gdy sam nie mial powodu wracac.</summary>
    public static bool TryKeepGoing(TripData trip)
    {
        if (trip.phase == TripPhase.Exploring) return true;
        if (trip.turnBackReason != TurnBackReason.Called || trip.latestReturn - trip.clock <= Settings.walkHome * 1.5f) return false;

        trip.phase = TripPhase.Exploring;
        trip.doing = "I turned around, looking for another house.";
        PlanNextEvent(trip);
        return true;
    }

    public static float HealthPart(TripData trip) => trip.person.health / FullHealth(trip);

    private static float FullHealth(TripData trip)
    {
        CharacterSO character = GameCatalogSO.Find<CharacterSO>(trip.person.character);
        return character != null ? Mathf.Max(1f, character.maxHealth) : 100f;
    }

    private static void PassTime(TripData trip, float hours)
    {
        FatigueSettingsSO fatigue = FatigueSettingsSO.Instance;
        bool sleeps = trip.phase == TripPhase.Exploring && Settings.IsCampTime(trip.clock);
        // przy ognisku spi sie gorzej niz w lozku
        float change = sleeps ? -hours * fatigue.RestPerHourWithoutBed : hours;
        trip.person.hoursAwake = Mathf.Clamp(trip.person.hoursAwake + change, 0f, fatigue.MaxHours);
    }

    // w terenie je sie to, co sie znalazlo, a nie zapasy bazy
    private static void Eat(TripData trip)
    {
        ResourceData food = trip.loot.Find(entry => entry.resource == GameCatalogSO.IdOf(Settings.food));
        if (food == null || food.amount <= 0)
        {
            trip.person.missedMeals++;
            return;
        }

        food.amount--;
        if (food.amount == 0) trip.loot.Remove(food);
        trip.person.missedMeals = 0;
        trip.person.hungerPenalty = 0f;
    }

    private static void Finish(TripData trip)
    {
        trip.phase = TripPhase.Home;
        trip.clock = trip.returnAt;
        trip.AddExperience(SkillType.Exploration, Mathf.RoundToInt((trip.returnAt - trip.startedAt) * Settings.perHour));
        // od tej godziny znowu sam dba o sen i jedzenie w bazie
        trip.person.savedAtHours = trip.returnAt;
    }

    private static void PlanNextEvent(TripData trip) =>
        trip.nextEvent = trip.clock + Mathf.Max(0.05f, Random.Range(Settings.hoursBetweenEvents.x, Settings.hoursBetweenEvents.y));

    // ===== Zdarzenia =====

    private static void RunEvent(TripData trip)
    {
        PlanNextEvent(trip);
        if (Settings.IsCampTime(trip.clock))
        {
            trip.doing = "I made a small camp for the night. Trying to sleep a little.";
            if (Random.value < Settings.zombiesAtCamp) MeetZombies(trip);
        }
        else RunDayEvent(trip);

        if (HealthPart(trip) < Settings.turnBackHealth) TurnBack(trip, TurnBackReason.Hurt);
        else if (trip.loot.Sum(entry => entry.amount) >= Settings.PackSize(trip.LevelOf(SkillType.Exploration))) TurnBack(trip, TurnBackReason.FullPack);
    }

    private static void RunDayEvent(TripData trip)
    {
        bool dark = Mathf.Repeat(trip.clock, 24f) >= DarkFrom;
        float[] chances =
        {
            Settings.find + Settings.findPerLevel * (trip.LevelOf(SkillType.Exploration) - 1),
            Settings.emptyHouse,
            Settings.zombies + (dark ? Settings.zombiesInTheDark : 0f),
            Settings.shortcut,
            Settings.badWeather,
        };
        switch (PickIndex(chances))
        {
            case 0:
                Find(trip);
                break;
            case 1:
                trip.doing = $"I searched a {Pick(Houses)}, but someone was here before us.";
                break;
            case 2:
                MeetZombies(trip);
                break;
            case 3:
                trip.doing = "I found a shortcut through the woods.";
                trip.nextEvent = trip.clock + (trip.nextEvent - trip.clock) * 0.5f;
                break;
            case 4:
                trip.doing = "The weather is awful. I'm waiting it out under a roof.";
                trip.nextEvent += 1f;
                break;
        }
    }

    private static void Find(TripData trip)
    {
        int level = trip.LevelOf(SkillType.Exploration);
        int index = PickIndex(Settings.loots.Select(loot => loot.weight * (1f + loot.perLevel * (level - 1))).ToArray());
        if (index < 0) return;

        ExplorationSettingsSO.Loot found = Settings.loots[index];
        int space = Settings.PackSize(level) - trip.loot.Sum(entry => entry.amount);
        int amount = Mathf.Min(Mathf.RoundToInt(Random.Range(found.min, found.max + 1) * (1f + Settings.amountPerLevel * (level - 1))), space);
        if (amount <= 0) return;

        AddLoot(trip, GameCatalogSO.IdOf(found.resource), amount);
        trip.AddExperience(SkillType.Exploration, Settings.perFind);
        trip.doing = $"I'm going through a {Pick(Houses)}. There is some {found.resource.displayName.ToLowerInvariant()} here.";

        if (Settings.weapons.Length == 0 || Random.value >= Settings.weaponChance + Settings.weaponChancePerLevel * (level - 1)) return;

        ItemDefinitionSO weapon = Pick(Settings.weapons);
        trip.weapons.Add(GameCatalogSO.IdOf(weapon));
        Log(trip, $"Found a weapon: {weapon.displayName}.");
    }

    private static void AddLoot(TripData trip, string resource, int amount)
    {
        ResourceData entry = trip.loot.Find(loot => loot.resource == resource);
        if (entry == null) trip.loot.Add(entry = new ResourceData { resource = resource });
        entry.amount += amount;
    }

    private static void MeetZombies(TripData trip)
    {
        int count = Random.Range(1, 4);
        string zombies = count == 1 ? "a zombie" : $"{count} zombies";

        // tylko naboje z magazynka, zapasu z plecaka nie rusza
        bool shoots = !string.IsNullOrEmpty(trip.person.rangedWeapon) && trip.person.rangedAmmo >= count;
        SkillType skill = shoots ? SkillType.Shooting : SkillType.Fighting;
        float chance = shoots ? Settings.shootingChance
            : string.IsNullOrEmpty(trip.person.meleeWeapon) ? Settings.bareHandsChance : Settings.meleeChance;
        // kazdy nastepny zombie to trudniejsza walka
        chance += Settings.chancePerLevel * (trip.LevelOf(skill) - 1) - 0.1f * (count - 1);
        if (shoots) trip.person.rangedAmmo -= Mathf.Min(trip.person.rangedAmmo, Random.Range(count, count * 2 + 1));

        if (Random.value < chance)
        {
            trip.AddExperience(skill, count * Settings.perKill);
            trip.doing = $"I just killed {zombies}. Catching my breath.";
            Log(trip, $"Killed {zombies}.");
            return;
        }

        if (Random.value < Settings.escapeChance + Settings.chancePerLevel * (trip.LevelOf(SkillType.Agility) - 1))
        {
            trip.AddExperience(SkillType.Agility, Settings.perEscape);
            Hurt(trip, Settings.lightWound);
            trip.doing = $"I had to run from {zombies}. Only scratches.";
            Log(trip, $"Ran away from {zombies}.");
            return;
        }

        Hurt(trip, Settings.heavyWound);
        bool lostLoot = Random.value < Settings.loseLootChance && LoseLoot(trip);
        trip.doing = $"{(count == 1 ? "A zombie" : $"{count} zombies")} got me. I'm hiding and patching myself up.";
        Log(trip, $"Hurt by {zombies}{(lostLoot ? " and lost part of the loot" : "")}.");
    }

    private static void Hurt(TripData trip, Vector2 wound)
    {
        float full = FullHealth(trip);
        float left = trip.person.health - full * Random.Range(wound.x, wound.y);
        // kto wyszedl juz slabszy, od tego nie zdrowieje
        trip.person.health = Mathf.Max(left, Mathf.Min(trip.person.health, full * Settings.lowestHealth));
        if (HealthPart(trip) < 0.5f) trip.person.wasHurt = true;
    }

    private static bool LoseLoot(TripData trip)
    {
        if (trip.loot.Count == 0) return false;

        foreach (ResourceData entry in trip.loot) entry.amount -= Mathf.CeilToInt(entry.amount / 3f);
        trip.loot.RemoveAll(entry => entry.amount <= 0);
        return true;
    }

    private static void Log(TripData trip, string text)
    {
        trip.log.Add(text);
        if (trip.log.Count > MaxLog) trip.log.RemoveAt(0);
    }

    private static T Pick<T>(IReadOnlyList<T> options) => options[Random.Range(0, options.Count)];

    private static int PickIndex(float[] weights)
    {
        float roll = Random.value * weights.Sum();
        for (int i = 0; i < weights.Length; i++)
        {
            roll -= weights[i];
            if (roll < 0f) return i;
        }
        return weights.Length - 1;
    }
}
