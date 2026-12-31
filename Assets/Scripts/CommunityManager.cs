using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CommunityManager : MonoBehaviour
{
    [SerializeField] private CharacterSO startingCharacterSO;
    [Tooltip("Odznacz, zeby na start byl tylko gracz (np. do testow). Lista ponizej zostaje.")]
    [SerializeField] private bool spawnOtherCharacters = true;
    [Tooltip("Pozostali ludzie na start. Pierwsza postac przejmuje gracz, ci chodza sami.")]
    [SerializeField] private List<CharacterSO> otherStartingCharacters = new();
    [Tooltip("Ilu ludzi z listy pojawia sie na start, liczac od gory.")]
    [SerializeField, Min(0)] private int maxOtherCharacters = 10;
    [SerializeField] private float otherCharactersSpawnRadius = 5f;

    public event EventHandler<OnPlayableCharacterSpawnedEventArgs> OnPlayableCharacterSpawned;
    public class OnPlayableCharacterSpawnedEventArgs : EventArgs
    {
        public PlayableCharacter playableCharacter;
    }

    public event EventHandler<OnPlayableCharacterRemovedEventArgs> OnPlayableCharacterRemoved;
    public class OnPlayableCharacterRemovedEventArgs : EventArgs
    {
        public PlayableCharacter playableCharacter;
    }

    public static CommunityManager Instance { get; private set; }

    // id => PlayableCharacter
    private Dictionary<string, PlayableCharacter> spawnedPlayableCharacterDictionary;

    private void Awake()
    {
        Instance = this;

        spawnedPlayableCharacterDictionary = new Dictionary<string, PlayableCharacter>();
    }

    private void Start()
    {
        CharacterDeathManager.Instance.OnCharacterKilled += CharacterDeathManager_OnCharacterKilled;

        List<PersonData> savedPeople = GameSave.GetPeople(gameObject.scene.name);
        if (savedPeople != null)
        {
            RestorePeople(savedPeople);
            return;
        }

        if (startingCharacterSO != null)
        {
            SpawnCharacter(startingCharacterSO);
        }

        if (!spawnOtherCharacters) return;

        int count = Mathf.Min(maxOtherCharacters, otherStartingCharacters.Count);
        for (int i = 0; i < count; i++)
        {
            if (otherStartingCharacters[i] != null) SpawnCharacter(otherStartingCharacters[i], GetSpawnPointNearby());
        }
    }

    /// <summary>Kogo prowadzil gracz w zapisanej grze. Puste w nowej grze.</summary>
    public PlayableCharacter SavedPlayer { get; private set; }

    private void RestorePeople(List<PersonData> savedPeople)
    {
        foreach (PersonData data in savedPeople)
        {
            CharacterSO characterSO = GameCatalogSO.Find<CharacterSO>(data.character);
            if (characterSO == null) continue;

            if (data.arriving) PutAtArrival(data);
            PlayableCharacter person = Spawn(characterSO, data.position, data);
            if (data.isPlayer) SavedPlayer = person;
        }
    }

    // przyszedl z innej sceny
    private static void PutAtArrival(PersonData data)
    {
        data.arriving = false;
        TravelPoint point = FindFirstObjectByType<TravelPoint>();
        if (point == null) return;

        data.position = point.Arrival.position;
        data.yaw = point.Arrival.eulerAngles.y;
    }

    private void CharacterDeathManager_OnCharacterKilled(object sender, CharacterDeathManager.CharacterKilledEventArgs e)
    {
        FallenPerson.Mark(e.playableCharacter.GetCharacterCore());
        bool wasRemoved = spawnedPlayableCharacterDictionary.Remove(e.playableCharacter.GetInstanceGuid());

        if (wasRemoved)
        {
            OnPlayableCharacterRemoved?.Invoke(this, new OnPlayableCharacterRemovedEventArgs
            {
                playableCharacter = e.playableCharacter
            });
        }
    }

    /// <summary>Osoba wychodzi z tej sceny zywa. Jej stan trzeba zapamietac wczesniej.</summary>
    public void Leave(PlayableCharacter person)
    {
        if (!spawnedPlayableCharacterDictionary.Remove(person.GetInstanceGuid())) return;

        OnPlayableCharacterRemoved?.Invoke(this, new OnPlayableCharacterRemovedEventArgs { playableCharacter = person });
        Destroy(person.gameObject);
    }

    /// <summary>Osoba wraca do tej sceny. AtRoad: widac, jak wchodzi droga, inaczej jest juz w bazie. Null, gdy tej postaci nie ma w grze.</summary>
    public PlayableCharacter ComeBack(PersonData data, bool atRoad)
    {
        CharacterSO characterSO = GameCatalogSO.Find<CharacterSO>(data.character);
        if (characterSO == null) return null;

        if (atRoad) PutAtArrival(data);
        else data.position = GetSpawnPointNearby();
        return Spawn(characterSO, data.position, data);
    }

    public Dictionary<string, PlayableCharacter> GetSpawnedPlayableCharacterDictionary()
    {
        return spawnedPlayableCharacterDictionary;
    }

    private Vector3 GetSpawnPointNearby()
    {
        return NavMeshPointPicker.TryGetRandomPointWithMinRadius(
            transform.position, otherCharactersSpawnRadius, 0.4f, 2f, 12, UnityEngine.AI.NavMesh.AllAreas, out Vector3 point)
            ? point
            : transform.position;
    }

    public void SpawnCharacter(CharacterSO characterSO) => SpawnCharacter(characterSO, transform.position);

    public void SpawnCharacter(CharacterSO characterSO, Vector3 spawnPosition) => Spawn(characterSO, spawnPosition, null);

    private PlayableCharacter Spawn(CharacterSO characterSO, Vector3 spawnPosition, PersonData saved)
    {
        CharacterCore characterCore = CharacterSpawner.Create(characterSO, spawnPosition);
        if (characterCore == null) return null;

        PlayableCharacter playableCharacter = characterCore.gameObject.AddComponent<PlayableCharacter>();

        string id = saved?.id;
        while (string.IsNullOrEmpty(id) || spawnedPlayableCharacterDictionary.ContainsKey(id))
            id = Guid.NewGuid().ToString("N");

        playableCharacter.SetInstanceGuid(id);

        playableCharacter.gameObject.GetComponent<AiTarget>().SetFaction(Faction.Player);
        playableCharacter.gameObject.GetComponent<CharacterAi>().RefreshBase();
        playableCharacter.gameObject.AddComponent<CharacterFatigue>();
        playableCharacter.gameObject.AddComponent<CharacterExperience>();
        if (saved != null) PersonState.Restore(playableCharacter, saved);
        GiveStory(playableCharacter, saved);

        spawnedPlayableCharacterDictionary.Add(id, playableCharacter);

        CharacterDeathManager.Instance.SubscribeToPlayableCharacterOnKilled(playableCharacter);

        OnPlayableCharacterSpawned?.Invoke(this,
            new OnPlayableCharacterSpawnedEventArgs { playableCharacter = playableCharacter });
        return playableCharacter;
    }

    // historia powstaje raz; stare zapisy jej nie maja i dostaja nowa
    private void GiveStory(PlayableCharacter person, PersonData saved)
    {
        CharacterStory story = person.gameObject.AddComponent<CharacterStory>();
        if (!string.IsNullOrEmpty(saved?.story))
        {
            story.Set(saved.story, saved.joinedDay);
            GiveStartSkill(person, saved);
            return;
        }

        IEnumerable<string> taken = spawnedPlayableCharacterDictionary.Values
            .Where(other => other != null && other.TryGetComponent(out CharacterStory _))
            .Select(other => other.GetComponent<CharacterStory>().Text);
        CharacterSkills skills = person.GetComponent<CharacterSkills>();
        // w starym zapisie poziom juz jest, wiec to praca musi do niego pasowac
        int maxBuilding = saved == null || skills == null ? int.MaxValue : skills.GetLevel(SkillType.Building);
        string text = StoryWriter.Write(taken, maxBuilding);
        story.Set(text, saved?.joinedDay ?? (DayNightManager.Instance != null ? DayNightManager.Instance.CurrentDay : 1));
        GiveStartSkill(person, saved);
    }

    // zapis sprzed tej umiejetnosci nic o niej nie wie, wiec wtedy tez liczy sie historia
    private static void GiveStartSkill(PlayableCharacter person, PersonData saved)
    {
        (SkillType skill, int level) = StoryWriter.GetStartSkill(person.GetComponent<CharacterStory>().Text);
        bool isKnown = saved != null && (skill == SkillType.Building || saved.skills.Exists(entry => entry.type == skill.ToString()));
        if (!isKnown && person.TryGetComponent(out CharacterSkills skills)) skills.RaiseTo(skill, level);
    }

    public bool TryAddToCommunity(CharacterCore characterCore)
    {
        if (characterCore == null) return false;

        var playableCharacter = characterCore.GetComponent<PlayableCharacter>();
        if (playableCharacter == null)
            playableCharacter = characterCore.gameObject.AddComponent<PlayableCharacter>();

        string existingId = playableCharacter.GetInstanceGuid();
        if (!string.IsNullOrEmpty(existingId) && spawnedPlayableCharacterDictionary.ContainsKey(existingId))
            return false;

        string id;
        do { id = Guid.NewGuid().ToString("N"); }
        while (spawnedPlayableCharacterDictionary.ContainsKey(id));

        playableCharacter.SetInstanceGuid(id);

        playableCharacter.gameObject.GetComponent<AiTarget>().SetFaction(Faction.Player);
        playableCharacter.gameObject.GetComponent<CharacterAi>().RefreshBase();
        if (!playableCharacter.TryGetComponent(out CharacterFatigue _)) playableCharacter.gameObject.AddComponent<CharacterFatigue>();
        if (!playableCharacter.TryGetComponent(out CharacterExperience _)) playableCharacter.gameObject.AddComponent<CharacterExperience>();
        if (!playableCharacter.TryGetComponent(out CharacterStory _)) GiveStory(playableCharacter, null);

        spawnedPlayableCharacterDictionary.Add(id, playableCharacter);

        CharacterDeathManager.Instance.SubscribeToPlayableCharacterOnKilled(playableCharacter);

        OnPlayableCharacterSpawned?.Invoke(this,
            new OnPlayableCharacterSpawnedEventArgs { playableCharacter = playableCharacter });

        return true;
    }

    public List<PlayableCharacter> GetIdlePlayableCharacters(bool excludeSuspendedCharacters = true)
    {
        List<PlayableCharacter> idlePlayableCharacters = new List<PlayableCharacter>();

        foreach (KeyValuePair<string, PlayableCharacter> entry in spawnedPlayableCharacterDictionary)
        {
            PlayableCharacter playableCharacter = entry.Value;
            if (playableCharacter == null)
                continue;

            CharacterAi characterAi = playableCharacter.GetComponent<CharacterAi>();
            if (characterAi == null)
                continue;

            if (characterAi.IsDead)
                continue;

            if (!characterAi.IsIdle)
                continue;

            if (excludeSuspendedCharacters && characterAi.IsAiSuspended)
                continue;

            idlePlayableCharacters.Add(playableCharacter);
        }

        return idlePlayableCharacters;
    }
}
