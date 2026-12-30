using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Mapa okolicy: wybor miejsca i osoby, ktora tam idzie. Droge pokazuje ExpeditionTravel.</summary>
public class ExpeditionMapUI : MonoBehaviour
{
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [SerializeField] private ToBeContinuedUI toBeContinuedUI;

    [Header("Map")]
    [SerializeField] private List<MapLocationSO> locations = new();
    [SerializeField] private RectTransform map;
    [Tooltip("Szerokosc obrazka mapy podzielona przez wysokosc.")]
    [SerializeField, Min(0.1f)] private float mapAspect = 1.4f;
    [Tooltip("Znacznik naszej bazy. Od niego ida kreskowane linie.")]
    [SerializeField] private RectTransform baseMark;
    [SerializeField] private MapPinUI pinTemplate;
    [SerializeField] private RectTransform lineTemplate;
    [Tooltip("Czy rysowac kreskowana linie od bazy do kazdego punktu.")]
    [SerializeField] private bool showLines = false;

    [Header("Place panel")]
    [SerializeField] private GameObject placeInfo;
    [Tooltip("Widoczne, dopoki nie wybrano miejsca.")]
    [SerializeField] private GameObject noPlaceInfo;
    [SerializeField] private TextMeshProUGUI placeName;
    [SerializeField] private TextMeshProUGUI placeState;
    [SerializeField] private TextMeshProUGUI placeDescription;
    [SerializeField] private ExpeditionPersonUI personTemplate;
    [SerializeField] private Button goButton;
    [SerializeField] private TextMeshProUGUI goButtonText;
    [SerializeField] private CanvasGroup goButtonGroup;
    [SerializeField] private Button closeButton;

    private const float PeopleRefreshInterval = 0.5f;

    private readonly List<MapPinUI> pins = new();
    private readonly List<RectTransform> lines = new();
    private readonly List<ExpeditionPersonUI> personRows = new();
    private MapLocationSO selectedLocation;
    private PlayableCharacter selectedPerson;
    private int openedFrame;
    private float refreshAt;

    public bool IsActive => gameObject.activeSelf;

    private void Awake()
    {
        pinTemplate.gameObject.SetActive(false);
        lineTemplate.gameObject.SetActive(false);
        personTemplate.Hide();
        goButton.onClick.AddListener(Go);
        closeButton.onClick.AddListener(mainOverviewUI.HideAll);

        foreach (MapLocationSO location in locations)
        {
            RectTransform line = Instantiate(lineTemplate, lineTemplate.parent);
            line.SetSiblingIndex(lineTemplate.GetSiblingIndex());
            lines.Add(line);
            MapPinUI pin = Instantiate(pinTemplate, pinTemplate.transform.parent);
            pin.Init(location, SelectLocation);
            pins.Add(pin);
        }
    }

    public void Show()
    {
        selectedLocation = null;
        selectedPerson = null;
        openedFrame = Time.frameCount;
        gameObject.SetActive(true);
        Refresh();
    }

    public void Hide()
    {
        toBeContinuedUI.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (toBeContinuedUI.gameObject.activeSelf) return;

        // to samo wcisniecie, ktore otworzylo mape, nie moze jej od razu zamknac
        if (Time.frameCount != openedFrame && GameInput.Instance.CloseBaseViewPressed)
        {
            mainOverviewUI.HideAll();
            return;
        }

        // zdrowie zmienia sie takze przy otwartej mapie
        if (Time.unscaledTime >= refreshAt) Refresh();
    }

    // rozmiar mapy zalezy od okna, wiec linie licza sie po ulozeniu UI
    private void LateUpdate()
    {
        Vector2 space = ((RectTransform)map.parent).rect.size;
        float height = Mathf.Min(space.y, space.x / mapAspect);
        map.sizeDelta = new Vector2(height * mapAspect, height);

        for (int i = 0; showLines && i < lines.Count; i++)
        {
            Vector2 from = baseMark.localPosition;
            Vector2 way = (Vector2)pins[i].transform.localPosition - from;
            lines[i].gameObject.SetActive(true);
            lines[i].localPosition = from;
            lines[i].localRotation = Quaternion.FromToRotation(Vector3.right, way);
            lines[i].sizeDelta = new Vector2(way.magnitude, lines[i].sizeDelta.y);
        }
    }

    private void SelectLocation(MapLocationSO location)
    {
        selectedLocation = location;
        Refresh();
    }

    private void SelectPerson(PlayableCharacter person)
    {
        selectedPerson = person;
        Refresh();
    }

    private void Refresh()
    {
        refreshAt = Time.unscaledTime + PeopleRefreshInterval;

        foreach (MapPinUI pin in pins) pin.Refresh(pin.Location == selectedLocation, StateOf(pin.Location));

        placeInfo.SetActive(selectedLocation != null);
        noPlaceInfo.SetActive(selectedLocation == null);
        if (selectedLocation == null) return;

        placeName.text = selectedLocation.displayName;
        placeState.text = $"{StateOf(selectedLocation)}  -  {selectedLocation.travelHours:0.#} h on foot";
        placeDescription.text = selectedLocation.description;

        PlayableCharacter[] people = CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Where(person => person != null && !person.GetCharacterAi().IsDead).ToArray();
        if (!people.Contains(selectedPerson)) selectedPerson = null;

        while (personRows.Count < people.Length) personRows.Add(Instantiate(personTemplate, personTemplate.transform.parent));
        for (int i = 0; i < personRows.Count; i++)
        {
            if (i < people.Length) personRows[i].Show(people[i], people[i] == selectedPerson, SelectPerson);
            else personRows[i].Hide();
        }

        goButton.interactable = selectedPerson != null;
        goButtonGroup.alpha = selectedPerson != null ? 1f : 0.4f;
        goButtonText.text = selectedPerson != null ? $"Send {NameOf(selectedPerson)}" : "Choose who goes";
    }

    private void Go()
    {
        if (selectedLocation == null || selectedPerson == null) return;

        if (string.IsNullOrEmpty(selectedLocation.sceneName))
        {
            toBeContinuedUI.Show($"{NameOf(selectedPerson)} sets out for {selectedLocation.displayName}", mainOverviewUI.HideAll);
            return;
        }

        mainOverviewUI.HideAll();
        ExpeditionTravel.Go(selectedPerson, selectedLocation.sceneName, selectedLocation.displayName, selectedLocation.travelHours);
    }

    private static string StateOf(MapLocationSO location)
    {
        string[] dead = GameSave.GetBodies(location.sceneName)
            .Select(body => GameCatalogSO.Find<CharacterSO>(body.character)).Where(character => character != null)
            .Select(character => character.characterName).ToArray();
        if (dead.Length > 0) return $"{string.Join(", ", dead)} died here";
        return GameSave.WasVisited(location.sceneName) ? "Visited" : "Not visited";
    }

    private static string NameOf(PlayableCharacter person) => person.GetCharacterCore().GetCharacterSO().characterName;
}
