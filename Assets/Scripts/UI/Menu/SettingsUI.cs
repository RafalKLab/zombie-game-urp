using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Okno ustawien: glosnosc, czulosc myszy i pelny ekran. Zmiany dzialaja od razu.</summary>
public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TextMeshProUGUI volumeText;
    [SerializeField] private Slider mouseSlider;
    [SerializeField] private TextMeshProUGUI mouseText;
    [SerializeField] private Button fullscreenButton;
    [SerializeField] private TextMeshProUGUI fullscreenText;
    [SerializeField] private Button backButton;

    // Screen.fullScreen zmienia sie dopiero w nastepnej klatce
    private bool fullscreen;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        mouseSlider.minValue = GameSettings.MinMouseSensitivity;
        mouseSlider.maxValue = GameSettings.MaxMouseSensitivity;
        volumeSlider.onValueChanged.AddListener(value =>
        {
            GameSettings.Volume = value;
            ShowTexts();
        });
        mouseSlider.onValueChanged.AddListener(value =>
        {
            GameSettings.MouseSensitivity = value;
            ShowTexts();
        });
        fullscreenButton.onClick.AddListener(ToggleFullscreen);
        backButton.onClick.AddListener(Hide);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        mouseSlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        fullscreen = Screen.fullScreen;
        ShowTexts();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        GameSettings.Save();
    }

    private void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        GameSettings.SetFullscreen(fullscreen);
        ShowTexts();
    }

    private void ShowTexts()
    {
        volumeText.text = $"{Mathf.RoundToInt(GameSettings.Volume * 100f)}%";
        mouseText.text = $"{Mathf.RoundToInt(GameSettings.MouseSensitivity * 100f)}%";
        fullscreenText.text = fullscreen ? "On" : "Off";
    }
}
