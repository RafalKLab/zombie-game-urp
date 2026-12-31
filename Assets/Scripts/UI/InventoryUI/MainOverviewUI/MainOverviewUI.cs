using UnityEngine;

public class MainOverviewUI : MonoBehaviour
{
    [Header("Gameplay UI")]
    [SerializeField] private ResourcesUI resourcesUI;
    [SerializeField] private DefenseBaseUI defenseBaseUI;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private SelectedCharacterUI selectedCharacterUI;
    [SerializeField] private AssignCharacterMenu assignCharacterMenu;

    [Header("Overview UI")]
    [SerializeField] private SelectCharacterStageUI selectCharacterStageUI;
    [SerializeField] private BaseViewUI baseViewUI;
    [Tooltip("Mapa okolicy. Moze byc puste, gdy scena jej nie ma.")]
    [SerializeField] private ExpeditionMapUI expeditionMapUI;
    [Tooltip("Eksploracja. Moze byc puste, gdy scena jej nie ma.")]
    [SerializeField] private RaidsUI raidsUI;

    [Header("Overview Logic")]
    [SerializeField] private SelectCharacterStage selectCharacterStage;

    [Header("Shared UI")]
    [SerializeField] private Transform navigation;
    [SerializeField] private NavButtonUI charactersNavButtonUI;
    [SerializeField] private NavButtonUI baseViewNavButtonUI;
    [Tooltip("Moze byc puste.")]
    [SerializeField] private NavButtonUI raidsNavButtonUI;
    [Tooltip("Zakladka Raids otwiera sie dopiero po misji ze sklepem. Puste = zawsze.")]
    [SerializeField] private MissionManager missionManager;

    [Header("Base view Cameras")]
    [SerializeField] private BaseViewUiCameraController baseViewUiCameraController;

    [Header("Keyboard shortcuts")]
    [Tooltip("Czy klawisz otwiera menu wyboru postaci.")]
    [SerializeField] private bool characterMenuEnabled = true;
    [Tooltip("Czy klawisz otwiera widok bazy z gory. Kod moze go nadal otworzyc przez ShowBaseView.")]
    [SerializeField] private bool baseViewEnabled = true;

    private const float LockedTabAlpha = 0.45f;

    public bool IsGameplayUi { get; private set; }
    public bool RaidsEnabled => raidsUI != null && (missionManager == null || missionManager.IsRaidsUnlocked);
    public bool CharacterMenuEnabled => characterMenuEnabled;
    public bool BaseViewEnabled => baseViewEnabled;
    public bool IsBaseViewOpen => baseViewUI.IsActive;
    public bool IsCloseUpOpen => closeUpUI != null && closeUpUI.IsActive;
    public bool IsExpeditionMapOpen => expeditionMapUI != null && expeditionMapUI.IsActive;

    // kartka albo klawiatura sejfu, pokazana ostatnio
    private CloseUpUI closeUpUI;

    private void Start()
    {
        HideAllOverviewUi();
        ShowGameplayUi();
    }

    public void ToggleUiOverview(UiOverviewType uiOverviewType)
    {
        switch (uiOverviewType)
        {
            case UiOverviewType.Characters:
                if (!characterMenuEnabled) return;
                ToggleCharacterSelection();
                break;

            case UiOverviewType.BaseView:
                if (!baseViewEnabled) return;
                ToggleBaseView();
                break;
        }
    }

    public void ToggleCharacterSelection()
    {
        if (selectCharacterStage.IsActive)
        {
            HideAll();
            return;
        }

        ShowCharacterSelectStage();
    }

    public void ToggleBaseView()
    {
        if (baseViewUI.IsActive)
        {
            HideAll();
            return;
        }

        ShowBaseView();
    }

    // klikniecie zakladki na gornym pasku; druga zakladka nie zamyka menu, tylko zmienia widok
    public void OpenCharactersTab()
    {
        if (characterMenuEnabled && !selectCharacterStage.IsActive) ShowCharacterSelectStage();
    }

    public void OpenBaseTab()
    {
        if (baseViewEnabled && !baseViewUI.IsActive) ShowBaseView();
    }

    public void OpenRaidsTab()
    {
        if (RaidsEnabled && !raidsUI.IsActive) ShowRaids();
    }

    /// <summary>Cofa o jeden poziom w widoku bazy (pokoj, budynek, mapa), a z mapy wychodzi do gry.</summary>
    public void BackFromBaseView()
    {
        if (!baseViewUI.TryGoBack()) HideAll();
    }

    public void ShowCharacterSelectStage()
    {
        HideAllOverviewUi();
        HideGameplayUi();

        selectCharacterStage.Show();
        selectCharacterStageUI.gameObject.SetActive(true);
        navigation.gameObject.SetActive(true);
        resourcesUI.gameObject.SetActive(false);

        SelectNavigationButton(UiOverviewType.Characters);
    }

    public void ShowBaseView()
    {
        HideAllOverviewUi();
        HideGameplayUi();

        baseViewUI.Show();
        baseViewUiCameraController.ShowDefaultCamera();
        // pasek z zakladkami tylko tam, gdzie dziala menu postaci
        navigation.gameObject.SetActive(characterMenuEnabled);
        resourcesUI.gameObject.SetActive(true);

        SelectNavigationButton(UiOverviewType.BaseView);
    }

    public void ShowRaids()
    {
        HideAllOverviewUi();
        HideGameplayUi();

        raidsUI.Show();
        baseViewUiCameraController.ShowDefaultCamera();
        navigation.gameObject.SetActive(characterMenuEnabled);
        resourcesUI.gameObject.SetActive(true);

        SelectNavigationButton(UiOverviewType.Raids);
    }

    public void ShowExpeditionMap()
    {
        if (expeditionMapUI == null) return;

        HideAllOverviewUi();
        HideGameplayUi();
        expeditionMapUI.Show();
        resourcesUI.gameObject.SetActive(false);
    }

    public void ShowCloseUp(CloseUpUI ui)
    {
        HideAllOverviewUi();
        HideGameplayUi();
        closeUpUI = ui;
        closeUpUI.gameObject.SetActive(true);
        resourcesUI.gameObject.SetActive(false);
    }

    public void HideAll()
    {
        HideAllOverviewUi();
        ShowGameplayUi();

        ResetNavigationButtons();
    }

    private void HideAllOverviewUi()
    {
        selectCharacterStage.Hide();
        selectCharacterStageUI.gameObject.SetActive(false);

        if (expeditionMapUI != null) expeditionMapUI.Hide();
        if (closeUpUI != null) closeUpUI.gameObject.SetActive(false);
        if (raidsUI != null) raidsUI.Hide();

        baseViewUI.Hide();
        baseViewUiCameraController.DisableAllCameras();

        navigation.gameObject.SetActive(false);
    }

    public void HideGameplayUi()
    {
        IsGameplayUi = false;

        defenseBaseUI.gameObject.SetActive(false);

        inventoryUI.HideAll();
        selectedCharacterUI.Deactivate();
        assignCharacterMenu.Hide();
    }

    public void ShowGameplayUi()
    {
        IsGameplayUi = true;

        navigation.gameObject.SetActive(false);
        resourcesUI.gameObject.SetActive(false);

        defenseBaseUI.gameObject.SetActive(true);

        PlayableCharacter activePlayableCharacter = ActiveCharacterManager.Instance.GetActivePlayableCharacter();
        if (activePlayableCharacter != null)
        {
            selectedCharacterUI.Activate(activePlayableCharacter);
        }
    }

    private void SelectNavigationButton(UiOverviewType type)
    {
        ResetNavigationButtons();

        switch (type)
        {
            case UiOverviewType.Characters:
                charactersNavButtonUI.Select();
                break;

            case UiOverviewType.BaseView:
                baseViewNavButtonUI.Select();
                break;

            case UiOverviewType.Raids:
                raidsNavButtonUI.Select();
                break;
        }
    }

    private void ResetNavigationButtons()
    {
        charactersNavButtonUI.Unselect();
        baseViewNavButtonUI.Unselect();
        if (raidsNavButtonUI == null) return;

        raidsNavButtonUI.Unselect();
        raidsNavButtonUI.GetComponent<CanvasGroup>().alpha = RaidsEnabled ? 1f : LockedTabAlpha;
        raidsNavButtonUI.GetComponent<UnityEngine.UI.Button>().interactable = RaidsEnabled;
    }
}

public enum UiOverviewType
{
    Characters,
    BaseView,
    Raids,
}