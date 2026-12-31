using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Trwajaca gra: nowa gra, zapis i wczytanie. Pamieta takze sceny, w ktorych gracza teraz nie ma.</summary>
public static class GameSave
{
    public const string MainMenuScene = "MainMenu";
    public const string FirstScene = "StartingBase";

    private static SaveData current;
    private static string gameId;

    /// <summary>Slot tej gry albo -1, gdy scena zostala uruchomiona prosto z edytora.</summary>
    public static int CurrentSlot { get; private set; } = -1;
    public static float PlaySeconds { get; set; }
    public static bool IsFirstSavePending { get; private set; }

    /// <summary>Ile polnocy minelo w tej scenie, gdy gracza w niej nie bylo.</summary>
    public static int MissedMidnights { get; private set; }

    /// <summary>Napad przy sklepie. Zdarza sie raz w calej grze.</summary>
    public static RobberyData Robbery { get; private set; } = new();

    /// <summary>Ludzie szukajacy surowcow. Trwa takze wtedy, gdy gracz jest poza baza.</summary>
    public static ExplorationData Exploration { get; private set; } = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        Forget();
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
    }

    public static void NewGame(int slot)
    {
        Forget();
        CurrentSlot = slot;
        IsFirstSavePending = true;
        LoadingScreenUI.Load(FirstScene);
    }

    public static bool Load(int slot)
    {
        if (!SaveFiles.TryRead(slot, out SaveData data)) return false;
        if (!Application.CanStreamedLevelBeLoaded(data.scene)) return false;

        Forget();
        current = data;
        // po zapisie automatycznym gra dalej nalezy do slotu gracza
        CurrentSlot = slot == SaveFiles.AutoSlot ? data.slot : slot;
        gameId = data.gameId;
        PlaySeconds = data.playSeconds;
        Robbery = data.robbery ?? new RobberyData();
        Exploration = data.exploration ?? new ExplorationData();
        LoadingScreenUI.Load(data.scene);
        return true;
    }

    public static void GoToMainMenu()
    {
        Forget();
        LoadingScreenUI.Load(MainMenuScene);
    }

    /// <summary>Dlaczego teraz nie mozna zapisac. Null = mozna.</summary>
    public static string GetSaveObstacle()
    {
        if (LoadingScreenUI.IsLoading || ExpeditionTravel.IsTravelling) return "Wait until the game loads";

        PlayableCharacter player = FindPlayer();
        if (player == null || IsDying(player)) return "Choose a living person first";
        if (player.GetCharacterCore().IsClimbing) return "Get off the ladder first";
        return null;
    }

    public static bool Save(int slot)
    {
        if (!TryWrite(slot, slot)) return false;

        CurrentSlot = slot;
        IsFirstSavePending = false;
        return true;
    }

    /// <summary>Zapis automatyczny, w osobnym pliku. Gra uruchomiona prosto z edytora go nie robi.</summary>
    public static bool AutoSave() => CurrentSlot >= 0 && TryWrite(SaveFiles.AutoSlot, CurrentSlot);

    private static bool TryWrite(int file, int ownerSlot)
    {
        if (GetSaveObstacle() != null) return false;

        SceneSaveState sceneState = UnityEngine.Object.FindFirstObjectByType<SceneSaveState>();
        if (sceneState == null)
        {
            Debug.LogError("This scene has no SceneSaveState, so it cannot be saved.");
            return false;
        }

        SaveData data = Capture(sceneState);
        data.slot = ownerSlot;
        if (!SaveFiles.TryWrite(file, data)) return false;

        current = data;
        return true;
    }

    public static void TryFirstSave()
    {
        if (IsFirstSavePending) Save(CurrentSlot);
    }

    /// <summary>Kto stoi w tej scenie wedlug zapisu. Null = scena zaczyna sie od nowa, pusta lista = wszyscy z niej wyszli.</summary>
    public static List<PersonData> GetPeople(string sceneName)
    {
        List<PersonData> people = current?.people.Where(person => person.scene == sceneName).ToList();
        bool isNewScene = current?.FindScene(sceneName) == null;
        return isNewScene && (people == null || people.Count == 0) ? null : people;
    }

    /// <summary>Czy gracz widzial juz to miejsce.</summary>
    public static bool WasVisited(string sceneName) => current?.FindScene(sceneName) != null;

    /// <summary>Czy ktos juz stamtad wrocil zywy.</summary>
    public static bool HasReturnedFrom(string sceneName) => current != null && current.returnedFrom.Contains(sceneName);

    /// <summary>Ludzie z osady, ktorych ciala leza w tamtej scenie.</summary>
    public static IReadOnlyList<PersonData> GetBodies(string sceneName) =>
        current?.FindScene(sceneName)?.bodies ?? (IReadOnlyList<PersonData>)Array.Empty<PersonData>();

    /// <summary>
    /// Zapamietuje obecna scene i przenosi osobe do innej. Tam przejmie ja gracz. Droga zajmuje godziny gry.
    /// Nie zapisuje na dysk, robi to dopiero gracz.
    /// </summary>
    public static PersonData SendPerson(PlayableCharacter person, string targetScene, float hours)
    {
        CaptureCurrentScene(out string leftScene);
        if (!current.returnedFrom.Contains(leftScene)) current.returnedFrom.Add(leftScene);

        PersonData traveller = current.people.Find(entry => entry.id == person.GetInstanceGuid());
        traveller.scene = targetScene;
        traveller.arriving = true;
        traveller.onTower = false;
        MakePlayer(traveller);

        (current.day, current.timeOfDay) = DayNightManager.AddHours(current.day, current.timeOfDay, hours);
        // w drodze sie nie spi
        traveller.hoursAwake += hours;
        traveller.savedAtHours = DayNightManager.TotalHoursOf(current.day, current.timeOfDay);
        return traveller;
    }

    /// <summary>Po smierci gracza: losowa zywa osoba z tamtej sceny, a gdy nikogo tam nie ma, pierwsza, ktora wroci z eksploracji. Null, gdy nikogo nie ma.</summary>
    public static PersonData TakeOverSomeoneIn(string sceneName)
    {
        CaptureCurrentScene(out _);
        List<PersonData> people = current.people.Where(person => person.scene == sceneName).ToList();
        PersonData chosen = people.Count > 0 ? people[UnityEngine.Random.Range(0, people.Count)] : WaitForExplorer(sceneName);
        if (chosen == null) return null;

        MakePlayer(chosen);
        return chosen;
    }

    // czas mija, az ktos wroci; lup odda juz ExplorationManager w bazie
    private static PersonData WaitForExplorer(string sceneName)
    {
        float now = DayNightManager.TotalHoursOf(current.day, current.timeOfDay);
        float back = now;
        TripData trip = ExplorationSimulation.AdvanceToFirstReturn(Exploration.trips, ref back);
        if (trip == null) return null;

        (current.day, current.timeOfDay) = DayNightManager.AddHours(current.day, current.timeOfDay, back - now);
        trip.personIsHome = true;
        trip.person.scene = sceneName;
        trip.person.arriving = true;
        current.people.Add(trip.person);
        return trip.person;
    }

    private static void CaptureCurrentScene(out string sceneName)
    {
        SceneSaveState sceneState = UnityEngine.Object.FindFirstObjectByType<SceneSaveState>();
        sceneName = sceneState.gameObject.scene.name;
        current = Capture(sceneState);
    }

    private static void MakePlayer(PersonData chosen)
    {
        foreach (PersonData person in current.people) person.isPlayer = person == chosen;
        current.scene = chosen.scene;
    }

    private static SaveData Capture(SceneSaveState sceneState)
    {
        string sceneName = sceneState.gameObject.scene.name;
        if (string.IsNullOrEmpty(gameId)) gameId = Guid.NewGuid().ToString("N");
        var data = new SaveData
        {
            gameId = gameId,
            savedAt = DateTime.Now.ToString("o"),
            playSeconds = PlaySeconds,
            scene = sceneName,
            placeName = sceneState.PlaceName,
            day = DayNightManager.Instance.CurrentDay,
            timeOfDay = DayNightManager.Instance.TimeOfDay,
            robbery = Robbery,
            exploration = Exploration,
        };

        if (current != null)
        {
            data.scenes.AddRange(current.scenes.Where(scene => scene.scene != sceneName));
            data.returnedFrom.AddRange(current.returnedFrom);
            data.people.AddRange(current.people.Where(person => person.scene != sceneName));
        }

        data.scenes.Add(sceneState.Capture());
        PlayableCharacter player = FindPlayer();
        foreach (PlayableCharacter person in CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values)
        {
            if (person == null || IsDying(person)) continue;

            PersonData saved = PersonState.Capture(person);
            saved.scene = sceneName;
            saved.isPlayer = person == player;
            data.people.Add(saved);
        }
        return data;
    }

    private static PlayableCharacter FindPlayer() => ActiveCharacterManager.Instance != null
        ? ActiveCharacterManager.Instance.GetActivePlayableCharacter()
        : null;

    /// <summary>Czy zyje ktos jeszcze, takze w innych scenach.</summary>
    public static bool HasOtherPeople(PlayableCharacter person)
    {
        foreach (PlayableCharacter other in CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values)
            if (other != null && other != person && !IsDying(other)) return true;
        if (Exploration.IsAnyoneOut) return true;

        string sceneName = person.gameObject.scene.name;
        return current != null && current.people.Exists(entry => entry.scene != sceneName);
    }

    // trafiony kula umiera dopiero, gdy ona doleci, ale zdrowia juz nie ma
    public static bool IsDying(PlayableCharacter person) =>
        person.GetCharacterCore().IsDead || person.GetComponent<Health>().IsDead;

    /// <summary>Unity wola to po Awake calej sceny, a przed Start.</summary>
    private static void SceneManager_sceneLoaded(Scene scene, LoadSceneMode mode)
    {
        MissedMidnights = 0;
        if (current == null || mode != LoadSceneMode.Single) return;

        if (DayNightManager.Instance != null) DayNightManager.Instance.Restore(current.day, current.timeOfDay);

        SceneData saved = current.FindScene(scene.name);
        MissedMidnights = saved != null && saved.day > 0 ? Mathf.Max(0, current.day - saved.day) : 0;
        SceneSaveState sceneState = UnityEngine.Object.FindFirstObjectByType<SceneSaveState>();
        if (saved != null && sceneState != null) sceneState.Restore(saved);
    }

    private static void Forget()
    {
        current = null;
        gameId = null;
        CurrentSlot = -1;
        PlaySeconds = 0f;
        Robbery = new RobberyData();
        Exploration = new ExplorationData();
        IsFirstSavePending = false;
    }
}
