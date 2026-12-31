using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Zakladka Raids: kto szuka surowcow, kogo mozna wyslac i co ostatnio przyniesiono.
/// O osobie w terenie wiadomo tylko, jak dawno wyszla. Reszte mowi sama, przez radio.
/// </summary>
public class RaidsUI : MonoBehaviour
{
    [SerializeField] private MainOverviewUI mainOverviewUI;

    [Header("People")]
    [SerializeField] private RaidRowUI outRow;
    [SerializeField] private RaidRowUI homeRow;
    [Tooltip("Widoczne, gdy nikogo nie ma w terenie.")]
    [SerializeField] private GameObject nobodyOut;

    [Header("Selected person")]
    [SerializeField] private GameObject details;
    [SerializeField] private GameObject nothingSelected;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI stateText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private Button sendButton;
    [SerializeField] private Button contactButton;
    [SerializeField] private TextMeshProUGUI contactText;
    [SerializeField] private Button comeBackButton;
    [SerializeField] private Button keepGoingButton;
    [SerializeField] private Color goodColor = new(0.6f, 0.78f, 0.45f);
    [SerializeField] private Color badColor = new(0.9f, 0.55f, 0.25f);

    [Header("Latest returns")]
    [SerializeField] private TextMeshProUGUI reportsText;

    private const float RefreshInterval = 0.5f;
    private const float DisabledAlpha = 0.4f;

    private readonly List<RaidRowUI> outRows = new();
    private readonly List<RaidRowUI> homeRows = new();
    private string selectedId;
    // ostatnie slowa z radia, znikaja po wybraniu kogos innego i po zamknieciu
    private string radio;
    private bool isTalking;
    private int openedFrame;
    private float refreshAt;

    public bool IsActive => gameObject.activeSelf;

    private void Awake()
    {
        outRows.Add(outRow);
        homeRows.Add(homeRow);
        sendButton.onClick.AddListener(Send);
        contactButton.onClick.AddListener(Contact);
        comeBackButton.onClick.AddListener(() => Order(comeBack: true));
        keepGoingButton.onClick.AddListener(() => Order(comeBack: false));
    }

    public void Show()
    {
        openedFrame = Time.frameCount;
        gameObject.SetActive(true);
        Select(null);
    }

    public void Hide() => gameObject.SetActive(false);

    private void Update()
    {
        // to samo wcisniecie, ktore otworzylo zakladke, nie moze jej od razu zamknac
        if (Time.frameCount != openedFrame && GameInput.Instance.CloseBaseViewPressed)
        {
            mainOverviewUI.HideAll();
            return;
        }
        if (Time.unscaledTime >= refreshAt) Refresh();
    }

    private void Select(string personId)
    {
        selectedId = personId;
        radio = null;
        isTalking = false;
        Refresh();
    }

    // ===== Przyciski =====

    private void Send()
    {
        if (TryFindPerson(out PlayableCharacter person)) ExplorationManager.Instance.Send(person);
        Refresh();
    }

    private void Contact()
    {
        TripData trip = FindTrip();
        if (trip == null || !ExplorationManager.CanContact(trip)) return;

        isTalking = ExplorationManager.TryContact(trip);
        radio = isTalking ? ExplorationTalk.Report(trip) : ExplorationTalk.Static;
        Refresh();
    }

    private void Order(bool comeBack)
    {
        TripData trip = FindTrip();
        if (trip == null || !isTalking) return;

        if (comeBack)
        {
            if (trip.phase == TripPhase.Exploring) ExplorationSimulation.TurnBack(trip, TurnBackReason.Called);
            radio = ExplorationTalk.AnswerComeBack(trip);
        }
        else
        {
            bool agrees = ExplorationSimulation.TryKeepGoing(trip);
            radio = ExplorationTalk.AnswerKeepGoing(trip, agrees);
        }
        Refresh();
    }

    // ===== Widok =====

    private void Refresh()
    {
        refreshAt = Time.unscaledTime + RefreshInterval;

        TripData[] trips = ExplorationManager.Trips.Where(trip => trip.IsOut).ToArray();
        ShowRows(outRows, trips.Length, (row, i) =>
        {
            CharacterSO character = GameCatalogSO.Find<CharacterSO>(trips[i].person.character);
            string id = trips[i].personId;
            row.Show(character, $"Out for {Duration(DayNightManager.Instance.TotalHours - trips[i].startedAt)}", id == selectedId, () => Select(id));
        });
        nobodyOut.SetActive(trips.Length == 0);

        PlayableCharacter[] people = CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Where(person => person != null && !person.GetCharacterAi().IsDead).ToArray();
        ShowRows(homeRows, people.Length, (row, i) =>
        {
            string id = people[i].GetInstanceGuid();
            string detail = ExplorationManager.GetObstacle(people[i]) ?? $"Ready   Exploration {ExplorationManager.LevelOf(people[i])}";
            row.Show(people[i].GetCharacterCore().GetCharacterSO(), detail, id == selectedId, () => Select(id));
        });

        TripData trip = FindTrip();
        bool isHome = TryFindPerson(out PlayableCharacter selected);
        details.SetActive(trip != null || isHome);
        nothingSelected.SetActive(!details.activeSelf);
        sendButton.gameObject.SetActive(isHome);
        contactButton.gameObject.SetActive(trip != null);
        comeBackButton.gameObject.SetActive(trip != null && isTalking);
        keepGoingButton.gameObject.SetActive(trip != null && isTalking);
        if (trip != null) ShowTrip(trip);
        else if (isHome) ShowPerson(selected);

        reportsText.text = GameSave.Exploration.reports.Count == 0
            ? "Nobody has come back yet."
            : string.Join("\n\n", GameSave.Exploration.reports.Select(report => $"<color=#E3B04A>{report.title}</color>\n{report.text}"));
    }

    private static void ShowRows(List<RaidRowUI> rows, int count, System.Action<RaidRowUI, int> show)
    {
        while (rows.Count < count) rows.Add(Instantiate(rows[0], rows[0].transform.parent));
        for (int i = 0; i < rows.Count; i++)
        {
            if (i < count) show(rows[i], i);
            else rows[i].Hide();
        }
    }

    private void ShowTrip(TripData trip)
    {
        nameText.text = ExplorationManager.NameOf(trip.person);
        stateText.color = goodColor;
        stateText.text = $"Out for {Duration(DayNightManager.Instance.TotalHours - trip.startedAt)}";
        bodyText.text = radio ?? "No news. Try the radio.";

        bool canContact = ExplorationManager.CanContact(trip);
        SetEnabled(contactButton, canContact);
        contactText.text = canContact ? "Contact" : "No signal";
    }

    private void ShowPerson(PlayableCharacter person)
    {
        ExplorationSettingsSO settings = ExplorationSettingsSO.Instance;
        string obstacle = ExplorationManager.GetObstacle(person);
        nameText.text = person.GetCharacterCore().GetCharacterSO().characterName;
        stateText.color = obstacle == null ? goodColor : badColor;
        stateText.text = obstacle ?? "Ready to go";
        SetEnabled(sendButton, obstacle == null);

        CharacterSkills skills = person.GetComponent<CharacterSkills>();
        int level = skills.GetLevel(SkillType.Exploration);
        float now = DayNightManager.Instance.TotalHours;
        float home = settings.LatestReturn(now, level);
        bool overnight = Mathf.Floor(home / 24f) > Mathf.Floor(now / 24f);
        string rule = settings.StaysOvernight(level)
            ? "Knows how to camp and may stay out overnight."
            : $"Cannot stay out overnight before Exploration {settings.lengths.First(length => length.hours > settings.lengths[0].hours).level}.";

        bodyText.text = $"Exploration {level}\nFighting {skills.GetLevel(SkillType.Fighting)}\nShooting {skills.GetLevel(SkillType.Shooting)}\nAgility {skills.GetLevel(SkillType.Agility)}\n\n"
            + "Searches the area for supplies and comes home alone."
            + (obstacle == null ? $" Home by {ExplorationTalk.Clock(home)}{(overnight ? " tomorrow" : "")} at the latest." : "")
            + $"\n\n{rule}";
    }

    private TripData FindTrip() => selectedId == null ? null : ExplorationManager.Trips.Find(trip => trip.IsOut && trip.personId == selectedId);

    private bool TryFindPerson(out PlayableCharacter person)
    {
        person = null;
        return selectedId != null && CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().TryGetValue(selectedId, out person)
            && person != null && !person.GetCharacterAi().IsDead;
    }

    private static void SetEnabled(Button button, bool enabled)
    {
        button.interactable = enabled;
        button.GetComponent<CanvasGroup>().alpha = enabled ? 1f : DisabledAlpha;
    }

    private static string Duration(float hours) => hours < 1f ? "less than an hour" : $"{Mathf.FloorToInt(hours)} h";
}
