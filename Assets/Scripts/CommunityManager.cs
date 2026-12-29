using System;
using System.Collections.Generic;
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

    private void CharacterDeathManager_OnCharacterKilled(object sender, CharacterDeathManager.CharacterKilledEventArgs e)
    {
        bool wasRemoved = spawnedPlayableCharacterDictionary.Remove(e.playableCharacter.GetInstanceGuid());

        if (wasRemoved)
        {
            OnPlayableCharacterRemoved?.Invoke(this, new OnPlayableCharacterRemovedEventArgs
            {
                playableCharacter = e.playableCharacter
            });
        }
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

    public void SpawnCharacter(CharacterSO characterSO, Vector3 spawnPosition)
    {
        // pod wylaczonym obiektem Awake czeka, az postac dowie sie, kim jest (wspolny prefab bohaterow)
        var waitingRoom = new GameObject("Spawning character");
        waitingRoom.SetActive(false);

        Transform characterTransform = Instantiate(characterSO.prefab, spawnPosition, Quaternion.identity, waitingRoom.transform);
        CharacterCore characterCore = characterTransform.GetComponent<CharacterCore>();
        if (characterCore != null) characterCore.SetCharacterSO(characterSO);

        characterTransform.SetParent(null);
        Destroy(waitingRoom);

        if (characterSO.hero != null) characterTransform.GetComponentInChildren<HeroBody>().Dress(characterSO.hero);

        if (characterCore == null)
        {
            Debug.LogError($"Prefab {characterSO.name} missing CharacterCore!");
            Destroy(characterTransform.gameObject);
            return;
        }

        PlayableCharacter playableCharacter = characterTransform.gameObject.AddComponent<PlayableCharacter>();

        string id;
        do
        {
            id = Guid.NewGuid().ToString("N");
        } while (spawnedPlayableCharacterDictionary.ContainsKey(id));

        playableCharacter.SetInstanceGuid(id);

        playableCharacter.gameObject.GetComponent<AiTarget>().SetFaction(Faction.Player);
        playableCharacter.gameObject.GetComponent<CharacterAi>().RefreshBase();

        spawnedPlayableCharacterDictionary.Add(id, playableCharacter);

        CharacterDeathManager.Instance.SubscribeToPlayableCharacterOnKilled(playableCharacter);

        OnPlayableCharacterSpawned?.Invoke(this,
            new OnPlayableCharacterSpawnedEventArgs { playableCharacter = playableCharacter });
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
