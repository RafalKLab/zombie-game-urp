using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Menu w grze (Escape): zapis, wczytanie i wyjscie do menu glownego. Gra toczy sie dalej, tylko gracz nie steruje postacia.</summary>
public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [SerializeField] private InventoryUI inventoryUI;

    [SerializeField] private GameObject window;
    [SerializeField] private GameObject buttons;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private SaveSlotsUI saveSlotsUI;
    [SerializeField] private ConfirmWindowUI confirmWindow;

    // Escape zamyka tez plecak i mape, wiec pauza patrzy, co bylo otwarte przed wcisnieciem
    private bool nothingWasOpen;

    private static PauseMenuUI opened;

    public static bool IsOpen => opened != null;

    private void Awake()
    {
        resumeButton.onClick.AddListener(Close);
        saveButton.onClick.AddListener(() => saveSlotsUI.Show(SaveSlotsMode.Save));
        loadButton.onClick.AddListener(() => saveSlotsUI.Show(SaveSlotsMode.Load));
        mainMenuButton.onClick.AddListener(AskToLeave);
        saveSlotsUI.Hide();
        confirmWindow.Hide();
        window.SetActive(false);
    }

    private void Update()
    {
        if (IsOpen) buttons.SetActive(!saveSlotsUI.IsOpen);
        if (LoadingScreenUI.IsLoading || ExpeditionTravel.IsTravelling || Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (!IsOpen)
        {
            if (nothingWasOpen) Open();
        }
        else if (confirmWindow.IsOpen) confirmWindow.Hide();
        else if (saveSlotsUI.IsOpen) saveSlotsUI.Back();
        else Close();
    }

    private void LateUpdate() => nothingWasOpen = !IsOpen && mainOverviewUI.IsGameplayUi && !inventoryUI.IsOpen;

    private void Open()
    {
        opened = this;
        window.SetActive(true);
        GameInput.Instance.SetEnabled(false);
    }

    private void Close()
    {
        opened = null;
        window.SetActive(false);
        GameInput.Instance.SetEnabled(true);
    }

    /// <summary>Zamyka menu bez oddawania sterowania, bo gracz wlasnie zginal.</summary>
    public static void CloseForDeath()
    {
        if (!IsOpen) return;

        opened.confirmWindow.Hide();
        opened.saveSlotsUI.Hide();
        opened.window.SetActive(false);
        opened = null;
    }

    private void AskToLeave() =>
        confirmWindow.Show("Go to the main menu? Everything since your last save will be lost.", "Main menu", GameSave.GoToMainMenu);
}
