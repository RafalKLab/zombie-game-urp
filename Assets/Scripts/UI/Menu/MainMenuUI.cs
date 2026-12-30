using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Ekran startowy gry.</summary>
public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject buttons;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private SaveSlotsUI saveSlotsUI;
    [SerializeField] private SettingsUI settingsUI;

    private bool IsWindowOpen => saveSlotsUI.IsOpen || settingsUI.IsOpen;

    private void Awake()
    {
        continueButton.onClick.AddListener(() => GameSave.Load(SaveFiles.FindNewest()));
        newGameButton.onClick.AddListener(() => saveSlotsUI.Show(SaveSlotsMode.NewGame));
        settingsButton.onClick.AddListener(settingsUI.Show);
        quitButton.onClick.AddListener(Quit);
        saveSlotsUI.Hide();
        settingsUI.gameObject.SetActive(false);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Refresh();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (saveSlotsUI.IsOpen) saveSlotsUI.Back();
            else if (settingsUI.IsOpen) settingsUI.Hide();
        }
        // po zamknieciu listy mogl zniknac ostatni zapis
        if (buttons.activeSelf == IsWindowOpen) Refresh();
    }

    private void Refresh()
    {
        buttons.SetActive(!IsWindowOpen);
        bool hasSave = SaveFiles.FindNewest() >= 0;
        continueButton.gameObject.SetActive(hasSave);
        // od razu cos jest wybrane, wiec dzialaja tez strzalki i Enter
        if (!IsWindowOpen) EventSystem.current.SetSelectedGameObject((hasSave ? continueButton : newGameButton).gameObject);
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
