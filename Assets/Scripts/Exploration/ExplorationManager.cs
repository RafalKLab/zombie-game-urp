using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Wysyla ludzi z bazy na eksploracje i przyjmuje ich z powrotem. Same wyprawy leza w GameSave.Exploration,
/// wiec trwaja takze wtedy, gdy gracz jest w innej scenie. Ich przebieg liczy ExplorationSimulation.
/// </summary>
public class ExplorationManager : MonoBehaviour
{
    private const float CheckInterval = 0.5f;
    // kto wrocil dawniej niz tyle godzin temu, jest juz w bazie, a nie na drodze
    private const float JustArrived = 0.3f;
    private const int MaxReports = 5;
    // tyle klatek po starcie sceny ludzie stoja i sluchaja rozkazow
    private const int SettleFrames = 3;

    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private CommunityMeals meals;

    // kiedy kto wrocil, zeby nie jadl w bazie posilkow z czasu, gdy go nie bylo
    private readonly Dictionary<string, float> returnedAt = new();
    private readonly Queue<CommunityMessage> messages = new();
    private float nextCheck;
    private bool isReady;

    public static ExplorationManager Instance { get; private set; }

    public static List<TripData> Trips => GameSave.Exploration.trips;
    private static ExplorationSettingsSO Settings => ExplorationSettingsSO.Instance;
    private static float Now => DayNightManager.Instance.TotalHours;

    private void Awake() => Instance = this;

    private IEnumerator Start()
    {
        CharacterDeathManager.Instance.OnCharacterKilled += CharacterDeathManager_OnCharacterKilled;
        for (int i = 0; i < SettleFrames; i++) yield return null;

        isReady = true;
        foreach (TripData trip in Trips.Where(trip => trip.phase == TripPhase.WalkingOut).ToArray())
        {
            // zapis powstal, gdy ta osoba szla do drogi
            if (TryFind(trip.personId, out PlayableCharacter person)) SendToRoad(trip, person);
        }
    }

    private void OnDestroy()
    {
        if (CharacterDeathManager.Instance != null) CharacterDeathManager.Instance.OnCharacterKilled -= CharacterDeathManager_OnCharacterKilled;
    }

    private void Update()
    {
        // przy wczytywaniu stara scena jeszcze chwile dziala, a wyprawy sa juz z nowej gry
        if (!isReady || LoadingScreenUI.IsLoading || Time.time < nextCheck) return;
        nextCheck = Time.time + CheckInterval;

        float now = Now;
        foreach (TripData trip in Trips.ToArray())
        {
            if (trip.phase == TripPhase.WalkingOut) CheckWalkingOut(trip);
            ExplorationSimulation.Advance(trip, now);
            if (trip.phase == TripPhase.Home) Receive(trip, now);
        }
        // napisy dopiero, gdy je widac
        while (messages.Count > 0 && !ExpeditionTravel.IsTravelling && !LoadingScreenUI.IsLoading) ItemNotifications.Notify(messages.Dequeue());
    }

    // ===== Wyjscie =====

    /// <summary>Ktora wyprawa trwa dla tej osoby. Null = zadna.</summary>
    public static TripData FindTrip(PlayableCharacter person) => Trips.Find(trip => trip.personId == person.GetInstanceGuid());

    /// <summary>Dlaczego ta osoba nie moze teraz isc. Null = moze.</summary>
    public static string GetObstacle(PlayableCharacter person)
    {
        CharacterAi ai = person.GetCharacterAi();
        if (FindTrip(person) != null) return "Leaving now";
        if (ai.IsAiSuspended || person == ActiveCharacterManager.Instance.GetActivePlayableCharacter()) return "You are playing this person";
        if (!IsAnyoneElseHere(person)) return "Someone has to stay";
        if (ai.IsOnWatch) return "On watch";
        if (ai.IsSleeping) return "Asleep";

        if (person.TryGetComponent(out CharacterFatigue fatigue) && fatigue.Level != FatigueLevel.Rested) return $"{fatigue.Stage.label} - needs sleep";
        Health health = person.GetComponent<Health>();
        if (health.CurrentHealth < health.FullMaxHealth * Settings.minHealth)
            return person.TryGetComponent(out CharacterHunger hunger) && hunger.MissedMeals > 0 ? "Too weak - needs food" : "Badly injured";

        float hour = DayNightManager.Instance.Hour;
        if (!Settings.StaysOvernight(LevelOf(person)) && (hour > Settings.lastStart || hour < Settings.nightTo)) return "Too late - wait for the morning";
        return ai.CanGoToBed ? null : "Busy";
    }

    // baza nie moze zostac pusta, np. gdy gracz zginie, a ktos wlasnie idzie do drogi
    private static bool IsAnyoneElseHere(PlayableCharacter person) =>
        CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Any(other => other != null && other != person && !GameSave.IsDying(other));

    public static int LevelOf(PlayableCharacter person) =>
        person.TryGetComponent(out CharacterSkills skills) ? skills.GetLevel(SkillType.Exploration) : 1;

    public bool Send(PlayableCharacter person)
    {
        if (person == null || GetObstacle(person) != null) return false;

        var trip = new TripData { personId = person.GetInstanceGuid(), phase = TripPhase.WalkingOut };
        Trips.Add(trip);
        SendToRoad(trip, person);
        return true;
    }

    private void SendToRoad(TripData trip, PlayableCharacter person)
    {
        TravelPoint point = FindFirstObjectByType<TravelPoint>();
        Vector3 road = point != null ? point.Departure.position : person.transform.position;
        person.GetCharacterAi().CommandWalk(road, () => Depart(trip, person));
    }

    private void Depart(TripData trip, PlayableCharacter person)
    {
        if (!Trips.Contains(trip) || trip.phase != TripPhase.WalkingOut) return;
        if (!IsAnyoneElseHere(person))
        {
            Trips.Remove(trip);
            return;
        }

        ExplorationSimulation.Begin(trip, PersonState.Capture(person), Now);
        GameSave.Exploration.wasEverSent = true;
        Say(NameOf(trip.person), "Went exploring", "");
        CommunityManager.Instance.Leave(person);
    }

    // zginal po drodze, przejal go gracz albo dostal inny rozkaz
    private void CheckWalkingOut(TripData trip)
    {
        if (TryFind(trip.personId, out PlayableCharacter person) && person.GetCharacterAi().IsWalking) return;

        Trips.Remove(trip);
    }

    /// <summary>Stan tej sceny jest juz zapamietany i zaraz zniknie, wiec nikt nie moze do niej wrocic.</summary>
    public void Close() => isReady = false;

    /// <summary>Gracz wychodzi z bazy: kto szedl do drogi, ten juz wyszedl. Traveller to osoba, ktora idzie z graczem.</summary>
    public void FinishDepartures(PlayableCharacter traveller)
    {
        foreach (TripData trip in Trips.Where(trip => trip.phase == TripPhase.WalkingOut).ToArray())
        {
            if (trip.personId != traveller.GetInstanceGuid() && TryFind(trip.personId, out PlayableCharacter person)) Depart(trip, person);
            else Trips.Remove(trip);
        }
        Close();
    }

    // ===== Radio =====

    /// <summary>Czy po nieudanej probie mozna juz probowac znowu.</summary>
    public static bool CanContact(TripData trip) => trip.IsOut && Now >= trip.nextContact;

    /// <summary>False = tylko szum.</summary>
    public static bool TryContact(TripData trip)
    {
        if (!CanContact(trip)) return false;
        if (Random.value < Settings.contactChance) return true;

        trip.nextContact = Now + Settings.contactRetry;
        return false;
    }

    // ===== Powrot =====

    private void Receive(TripData trip, float now)
    {
        Trips.Remove(trip);
        returnedAt[trip.personId] = trip.returnAt;

        bool atRoad = now - trip.returnAt < JustArrived;
        PlayableCharacter person;
        if (trip.personIsHome) TryFind(trip.personId, out person);
        else
        {
            person = CommunityManager.Instance.ComeBack(trip.person, atRoad);
            if (person != null && atRoad) StartCoroutine(WalkIn(person));
        }

        string loot = GiveLoot(trip);
        if (person != null)
        {
            GiveWeapons(trip, person);
            GiveExperience(trip, person);
            if (trip.person.missedMeals > 0) meals.RestoreHunger(person, trip.person.missedMeals);
        }
        WriteReport(trip, loot);
    }

    // AI nowej postaci zaczyna dopiero po swoim Start
    private static IEnumerator WalkIn(PlayableCharacter person)
    {
        yield return null;
        yield return null;
        if (person != null && !person.GetCharacterAi().IsAiSuspended) person.GetCharacterAi().CommandWalk(CommunityManager.Instance.transform.position, null);
    }

    private string GiveLoot(TripData trip)
    {
        var words = new List<string>();
        foreach (ResourceData entry in trip.loot)
        {
            ResourceTypeSO type = GameCatalogSO.Find<ResourceTypeSO>(entry.resource);
            if (type == null || entry.amount <= 0) continue;

            resourceManager.AddResourceAmount(type, entry.amount);
            words.Add($"{type.displayName} +{entry.amount}");
        }
        foreach (string weapon in trip.weapons)
            if (GameCatalogSO.Find<ItemDefinitionSO>(weapon) is ItemDefinitionSO item && item != null) words.Add(item.displayName);
        return words.Count > 0 ? string.Join(", ", words) : "Nothing this time";
    }

    // bron nie jest surowcem: zostaje w plecaku tej osoby
    private static void GiveWeapons(TripData trip, PlayableCharacter person)
    {
        foreach (string weapon in trip.weapons)
        {
            ItemStack stack = InventoryState.Restore(new StackData { item = weapon, amount = 1 });
            if (stack != null && !person.GetCharacterCore().inventory.InsertStack(stack))
                ItemDropHandler.Instance.SpawnStack(stack, person.transform.position + Vector3.up * 0.5f);
        }
    }

    private static void GiveExperience(TripData trip, PlayableCharacter person)
    {
        if (!person.TryGetComponent(out CharacterSkills skills)) return;

        foreach (SkillData gained in trip.experience)
            if (System.Enum.TryParse(gained.type, out SkillType type)) skills.AddExperience(type, gained.experience);
    }

    private void WriteReport(TripData trip, string loot)
    {
        string personName = NameOf(trip.person);
        int day = Mathf.FloorToInt(trip.returnAt / 24f) + 1;
        List<TripReport> reports = GameSave.Exploration.reports;
        reports.Insert(0, new TripReport
        {
            title = $"{personName}  -  day {day}, {ExplorationTalk.Clock(trip.returnAt)}",
            text = trip.log.Count > 0 ? $"{loot}\n{string.Join(" ", trip.log)}" : loot,
        });
        if (reports.Count > MaxReports) reports.RemoveRange(MaxReports, reports.Count - MaxReports);
        Say($"{personName} is back", loot, "");
    }

    private void Say(string title, string detail, string amount) =>
        messages.Enqueue(new CommunityMessage { icon = Settings.icon, title = title, detail = detail, amount = amount });

    /// <summary>Czy o tej godzinie ta osoba byla jeszcze w terenie i jadla to, co znalazla.</summary>
    public static bool WasAwayAt(PlayableCharacter person, float totalHours) =>
        Instance != null && Instance.returnedAt.TryGetValue(person.GetInstanceGuid(), out float back) && back > totalHours;

    // ===== Smierc =====

    // w bazie nie ma juz nikogo, ale ktos jest w terenie: gracz przejmie pierwsza osobe, ktora wroci
    private void CharacterDeathManager_OnCharacterKilled(object sender, CharacterDeathManager.CharacterKilledEventArgs e)
    {
        bool anyoneAlive = CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Any(person => person != null && person != e.playableCharacter && !person.GetCharacterCore().IsDead);
        if (!anyoneAlive && GameSave.Exploration.IsAnyoneOut) ExpeditionTravel.PlayerDied(NameOf(e.playableCharacter.GetCharacterCore().GetCharacterSO()), GameSave.FirstScene);
    }

    private static bool TryFind(string id, out PlayableCharacter person) =>
        CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().TryGetValue(id, out person) && person != null;

    public static string NameOf(PersonData person) => NameOf(GameCatalogSO.Find<CharacterSO>(person.character));
    private static string NameOf(CharacterSO character) => character != null ? character.characterName : "Someone";
}
