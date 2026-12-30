using UnityEngine;

/// <summary>Ustawienia gracza, wspolne dla wszystkich zapisow gry.</summary>
public static class GameSettings
{
    public const float MinMouseSensitivity = 0.2f;
    public const float MaxMouseSensitivity = 3f;

    private const string VolumeKey = "Settings.Volume";
    private const string MouseKey = "Settings.MouseSensitivity";
    private static readonly Vector2Int WindowSize = new(1280, 720);

    private static float mouseSensitivity = 1f;

    /// <summary>Glosnosc calej gry, od 0 do 1.</summary>
    public static float Volume
    {
        get => AudioListener.volume;
        set
        {
            AudioListener.volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        }
    }

    /// <summary>Mnoznik czulosci myszy, 1 = zwykla.</summary>
    public static float MouseSensitivity
    {
        get => mouseSensitivity;
        set
        {
            mouseSensitivity = Mathf.Clamp(value, MinMouseSensitivity, MaxMouseSensitivity);
            PlayerPrefs.SetFloat(MouseKey, mouseSensitivity);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
        mouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(MouseKey, 1f), MinMouseSensitivity, MaxMouseSensitivity);
    }

    /// <summary>Rozmiar okna i pelny ekran zapamietuje sam Unity.</summary>
    public static void SetFullscreen(bool fullscreen)
    {
        if (fullscreen) Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
        else Screen.SetResolution(WindowSize.x, WindowSize.y, FullScreenMode.Windowed);
    }

    public static void Save() => PlayerPrefs.Save();
}
