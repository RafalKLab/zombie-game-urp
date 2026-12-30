using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Ekran startowy gry.</summary>
public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject buttons;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private SaveSlotsUI saveSlotsUI;

    private void Awake()
    {
        continueButton.onClick.AddListener(() => GameSave.Load(SaveFiles.FindNewest()));
        newGameButton.onClick.AddListener(() => saveSlotsUI.Show(SaveSlotsMode.NewGame));
        loadButton.onClick.AddListener(() => saveSlotsUI.Show(SaveSlotsMode.Load));
        quitButton.onClick.AddListener(Quit);
        saveSlotsUI.Hide();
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
        if (saveSlotsUI.IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) saveSlotsUI.Back();
        // po zamknieciu listy mogl zniknac ostatni zapis
        if (buttons.activeSelf == saveSlotsUI.IsOpen) Refresh();
    }

    private void Refresh()
    {
        buttons.SetActive(!saveSlotsUI.IsOpen);
        bool hasSave = SaveFiles.FindNewest() >= 0;
        continueButton.gameObject.SetActive(hasSave);
        loadButton.interactable = hasSave;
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
