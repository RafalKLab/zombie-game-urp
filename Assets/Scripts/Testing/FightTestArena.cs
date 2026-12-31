using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

/// <summary>
/// Tylko scena TestingFights: losowi ludzie, kazdy z innym poziomem walki, i zombie przywolywane klawiszem.
/// Zombie widza tylko grana postac, reszta stoi w rzedzie i czeka na swoja kolej.
/// </summary>
[DefaultExecutionOrder(500)] // po CommunityManager, przed StartInThirdPerson
public class FightTestArena : MonoBehaviour
{
    private const Key OneZombie = Key.T;
    private const Key ManyZombies = Key.Y;
    private const Key RemoveZombies = Key.U;
    private const Key HealPlayer = Key.H;
    private const Key PreviousPerson = Key.Z;
    private const Key NextPerson = Key.X;
    private const Key NewPeople = Key.F5;

    private const int ManyCount = 5;
    private const int MaxZombies = 30;
    private const float SpawnRadius = 2.5f;
    private const float CallRadius = 60f;
    private const float DeathPause = 2f;
    private const float LabelHeight = 2.15f;

    [Header("People")]
    [Tooltip("Postac, z ktorej kopiowane sa liczby i prefab. Wyglad i imie sa losowe.")]
    [SerializeField] private CharacterSO template;
    [SerializeField] private HeroPartsSO male;
    [SerializeField] private HeroPartsSO female;
    [SerializeField] private string[] maleNames;
    [SerializeField] private string[] femaleNames;
    [Tooltip("Miejsca ludzi. Pierwszy ma 1. poziom walki, drugi 2. i tak dalej.")]
    [SerializeField] private Transform[] places;
    [SerializeField] private WeaponItemSO melee;
    [SerializeField] private WeaponItemSO rifle;
    [SerializeField] private ItemDefinitionSO ammo;
    [SerializeField] private int ammoAmount = 90;

    [Header("Zombies")]
    [SerializeField] private ZombieAi[] zombies;
    [SerializeField] private Transform zombieSpawn;

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI panelText;
    [SerializeField] private TextMeshPro labelPrefab;

    private class Fighter
    {
        public PlayableCharacter person;
        public CharacterSkills skills;
        public Health health;
        public TextMeshPro label;
        public string name;
    }

    private Fighter[] fighters;
    private readonly List<ZombieAi> spawned = new();
    private readonly System.Random random = new();
    private int current;
    private PlayableCharacter lastSpawned;

    private void Start()
    {
        CommunityManager.Instance.OnPlayableCharacterSpawned += CommunityManager_OnPlayableCharacterSpawned;
        CharacterDeathManager.Instance.OnCharacterKilled += CharacterDeathManager_OnCharacterKilled;
        ActiveCharacterManager.Instance.OnActiveCharacterChanged += ActiveCharacterManager_OnActiveCharacterChanged;

        fighters = new Fighter[places.Length];
        for (int i = 0; i < places.Length; i++) CreateFighter(i);
    }

    private void OnDestroy()
    {
        if (CommunityManager.Instance != null) CommunityManager.Instance.OnPlayableCharacterSpawned -= CommunityManager_OnPlayableCharacterSpawned;
        if (CharacterDeathManager.Instance != null) CharacterDeathManager.Instance.OnCharacterKilled -= CharacterDeathManager_OnCharacterKilled;
        if (ActiveCharacterManager.Instance != null) ActiveCharacterManager.Instance.OnActiveCharacterChanged -= ActiveCharacterManager_OnActiveCharacterChanged;
    }

    private void Update()
    {
        spawned.RemoveAll(zombie => zombie == null);
        ReadKeys();
        ShowPanel();
    }

    private void LateUpdate()
    {
        PlayableCharacter player = ActiveCharacterManager.Instance.GetActivePlayableCharacter();
        Quaternion facing = Camera.main.transform.rotation;
        foreach (Fighter fighter in fighters)
        {
            bool visible = fighter.person != null && fighter.person != player && !fighter.health.IsDead;
            fighter.label.gameObject.SetActive(visible);
            if (!visible) continue;

            fighter.label.transform.SetPositionAndRotation(fighter.person.transform.position + Vector3.up * LabelHeight, facing);
            fighter.label.text = $"{fighter.name}\n<size=130%>{fighter.skills.GetLevel(SkillType.Fighting)}</size>";
        }
    }

    // ===== Klawisze =====

    private void ReadKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !UiEventsManager.Instance.IsGameplayUi()) return;

        if (keyboard[OneZombie].wasPressedThisFrame) SpawnZombies(1);
        if (keyboard[ManyZombies].wasPressedThisFrame) SpawnZombies(ManyCount);
        if (keyboard[RemoveZombies].wasPressedThisFrame) CleanUp();
        if (keyboard[HealPlayer].wasPressedThisFrame) Heal(fighters[current]);
        if (keyboard[PreviousPerson].wasPressedThisFrame) SwitchBy(-1);
        if (keyboard[NextPerson].wasPressedThisFrame) SwitchBy(1);
#if UNITY_EDITOR
        // scena testowa nie jest na liscie scen gry, wiec wczytac ja od nowa umie tylko edytor
        if (keyboard[NewPeople].wasPressedThisFrame)
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(gameObject.scene.path, new UnityEngine.SceneManagement.LoadSceneParameters());
#endif
    }

    // ===== Zombie =====

    private void SpawnZombies(int count)
    {
        for (int i = 0; i < count && spawned.Count < MaxZombies; i++)
        {
            Vector2 offset = Random.insideUnitCircle * SpawnRadius;
            Vector3 wanted = zombieSpawn.position + new Vector3(offset.x, 0f, offset.y);
            if (!NavMesh.SamplePosition(wanted, out NavMeshHit hit, 2f, NavMesh.AllAreas)) continue;

            spawned.Add(Instantiate(zombies[Random.Range(0, zombies.Length)], hit.position, zombieSpawn.rotation));
        }
        StartCoroutine(CallZombies());
    }

    // zombie ida prosto do gracza, zamiast blakac sie po placu
    private IEnumerator CallZombies()
    {
        yield return null;
        PlayableCharacter player = ActiveCharacterManager.Instance.GetActivePlayableCharacter();
        if (player != null) Noise.Make(player.transform.position, CallRadius, player.transform);
    }

    // zombie i ciala poleglych
    private void CleanUp()
    {
        foreach (ZombieAi zombie in spawned) Destroy(zombie.gameObject);
        spawned.Clear();
        foreach (FallenPerson body in FindObjectsByType<FallenPerson>(FindObjectsSortMode.None)) Destroy(body.gameObject);
    }

    // ===== Ludzie =====

    private void CreateFighter(int index)
    {
        bool isFemale = random.Next(2) == 0;
        HeroPartsSO parts = isFemale ? female : male;

        HeroLookSO hero = ScriptableObject.CreateInstance<HeroLookSO>();
        hero.parts = parts;
        hero.look = parts.CreateRandom(random);
        parts.Fit(hero.look);
        hero.name = hero.heroName = PickName(isFemale ? femaleNames : maleNames);

        CharacterSO character = Instantiate(template);
        character.name = character.characterName = hero.heroName;
        character.hero = hero;
        character.sprite = null;

        CommunityManager.Instance.SpawnCharacter(character, places[index].position);
        PlayableCharacter person = lastSpawned;

        Fighter old = fighters[index];
        var fighter = new Fighter
        {
            person = person,
            skills = person.GetComponent<CharacterSkills>(),
            health = person.GetComponent<Health>(),
            label = old != null ? old.label : Instantiate(labelPrefab, transform),
            name = hero.heroName,
        };
        fighters[index] = fighter;

        // dokladnie ten poziom, takze gdy historia postaci dala jej wyzszy
        fighter.skills.Restore(new List<SkillData> { new() { type = SkillType.Fighting.ToString(), level = index + 1 } });
        Arm(person.GetCharacterCore());
        StartCoroutine(SendToPlace(index));
    }

    private string PickName(string[] names)
    {
        string[] free = names.Where(name => !fighters.Any(fighter => fighter != null && fighter.name == name)).ToArray();
        return free[random.Next(free.Length)];
    }

    private void Arm(CharacterCore core)
    {
        core.TrySetWeapon(melee);
        core.TrySetWeapon(rifle);
        core.inventory.InsertStack(new ItemStack(ammo, ammoAmount));
    }

    private static void Heal(Fighter fighter)
    {
        fighter.health.Heal(fighter.health.MaxHealth);
        fighter.person.GetComponent<CharacterStamina>().Restore(float.MaxValue);
    }

    private void SwitchBy(int step)
    {
        // w czasie zmiany kamery albo po smierci nikt nie jest grany
        if (!ActiveCharacterManager.Instance.HasActiveCharacter()) return;

        Play((current + step + fighters.Length) % fighters.Length);
    }

    private void Play(int index) => ActiveCharacterManager.Instance.SetActivePlayableCharacter(fighters[index].person);

    private IEnumerator SendToPlace(int index)
    {
        // najpierw postac musi oddac sterowanie
        yield return null;
        yield return null;
        PlayableCharacter person = fighters[index].person;
        if (person == null || index == current && ActiveCharacterManager.Instance.GetActivePlayableCharacter() == person) yield break;

        if (person.TryGetComponent(out NavMeshAgent agent) && agent.enabled)
        {
            agent.Warp(places[index].position);
            agent.ResetPath();
        }
        person.transform.rotation = places[index].rotation;
    }

    private void CommunityManager_OnPlayableCharacterSpawned(object sender, CommunityManager.OnPlayableCharacterSpawnedEventArgs e)
    {
        lastSpawned = e.playableCharacter;
        SetWaiting(e.playableCharacter, true);
    }

    private void ActiveCharacterManager_OnActiveCharacterChanged(object sender, ActiveCharacterManager.OnActiveCharacterChangedEventArgs e)
    {
        if (e.playableCharacter == null) return;

        int next = System.Array.FindIndex(fighters, fighter => fighter.person == e.playableCharacter);
        if (next < 0) return;

        int previous = current;
        current = next;
        for (int i = 0; i < fighters.Length; i++)
            if (!fighters[i].health.IsDead) SetWaiting(fighters[i].person, i != current);
        if (previous != current && !fighters[previous].health.IsDead) StartCoroutine(SendToPlace(previous));
        StartCoroutine(CallZombies());
    }

    // czekajacy sam nic nie robi, a zombie go nie widza
    private static void SetWaiting(PlayableCharacter person, bool waiting)
    {
        person.GetComponent<AiTarget>().IsHidden = waiting;
        person.GetCharacterAi().enabled = !waiting;
    }

    private void CharacterDeathManager_OnCharacterKilled(object sender, CharacterDeathManager.CharacterKilledEventArgs e)
    {
        int index = System.Array.FindIndex(fighters, fighter => fighter.person == e.playableCharacter);
        if (index >= 0) StartCoroutine(Replace(index));
    }

    /// <summary>Po smierci na to samo miejsce przychodzi nowa osoba z tym samym poziomem i gra toczy sie dalej.</summary>
    private IEnumerator Replace(int index)
    {
        bool wasPlayer = index == current;
        yield return new WaitForSeconds(DeathPause);

        CreateFighter(index);
        yield return null;
        yield return null;
        if (wasPlayer) Play(index);
    }

    // ===== Napisy =====

    private void ShowPanel()
    {
        panel.SetActive(UiEventsManager.Instance.IsGameplayUi());
        Fighter fighter = fighters[current];
        int alive = spawned.Count(zombie => !zombie.GetComponent<Health>().IsDead);
        panelText.text = $"<b>{fighter.name}</b>   Fighting {fighter.skills.GetLevel(SkillType.Fighting)}   Zombies {alive}\n" +
                     $"<b>{OneZombie}</b> one zombie   <b>{ManyZombies}</b> {ManyCount} zombies   <b>{RemoveZombies}</b> remove all\n" +
                     $"<b>{PreviousPerson}</b> / <b>{NextPerson}</b> previous / next person\n" +
                     $"<b>{HealPlayer}</b> heal   <b>{NewPeople}</b> new people";
    }
}
