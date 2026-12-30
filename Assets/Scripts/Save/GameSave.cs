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
        CurrentSlot = slot;
        gameId = data.gameId;
        PlaySeconds = data.playSeconds;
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
        if (LoadingScreenUI.IsLoading) return "Wait until the game loads";

        PlayableCharacter player = FindPlayer();
        if (player == null || IsDying(player)) return "Choose a living person first";
        if (player.GetCharacterCore().IsClimbing) return "Get off the ladder first";
        return null;
    }

    public static bool Save(int slot)
    {
        if (GetSaveObstacle() != null) return false;

        SceneSaveState sceneState = UnityEngine.Object.FindFirstObjectByType<SceneSaveState>();
        if (sceneState == null)
        {
            Debug.LogError("This scene has no SceneSaveState, so it cannot be saved.");
            return false;
        }

        SaveData data = Capture(sceneState);
        if (!SaveFiles.TryWrite(slot, data)) return false;

        current = data;
        CurrentSlot = slot;
        IsFirstSavePending = false;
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
        };

        if (current != null)
        {
            data.scenes.AddRange(current.scenes.Where(scene => scene.scene != sceneName));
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

    // trafiony kula umiera dopiero, gdy ona doleci, ale zdrowia juz nie ma
    private static bool IsDying(PlayableCharacter person) =>
        person.GetCharacterCore().IsDead || person.GetComponent<Health>().IsDead;

    /// <summary>Unity wola to po Awake calej sceny, a przed Start.</summary>
    private static void SceneManager_sceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (current == null || mode != LoadSceneMode.Single) return;

        if (DayNightManager.Instance != null) DayNightManager.Instance.Restore(current.day, current.timeOfDay);

        SceneData saved = current.FindScene(scene.name);
        SceneSaveState sceneState = UnityEngine.Object.FindFirstObjectByType<SceneSaveState>();
        if (saved != null && sceneState != null) sceneState.Restore(saved);
    }

    private static void Forget()
    {
        current = null;
        gameId = null;
        CurrentSlot = -1;
        PlaySeconds = 0f;
        IsFirstSavePending = false;
    }
}
