using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Czarny ekran na czas ladowania sceny. Prefab lezy w Resources i zostaje miedzy scenami.</summary>
public class LoadingScreenUI : MonoBehaviour
{
    private const string PrefabName = "LoadingScreen";
    // tyle klatek po zaladowaniu ludzie i kamera trafiaja na miejsca
    private const int SettleFrames = 4;

    [SerializeField] private CanvasGroup group;
    [SerializeField, Min(0.01f)] private float fadeTime = 0.35f;

    private static LoadingScreenUI instance;

    public static bool IsLoading { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        IsLoading = false;
        instance = null;
    }

    public static void Load(string sceneName)
    {
        if (IsLoading) return;

        IsLoading = true;
        if (instance == null)
        {
            instance = Instantiate(Resources.Load<LoadingScreenUI>(PrefabName));
            DontDestroyOnLoad(instance.gameObject);
        }
        instance.gameObject.SetActive(true);
        // poprzedni ekran moze jeszcze znikac
        instance.StopAllCoroutines();
        instance.StartCoroutine(instance.LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        group.blocksRaycasts = true;
        yield return Fade(1f);

        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName);
        while (!loading.isDone) yield return null;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        for (int i = 0; i < SettleFrames; i++) yield return null;

        IsLoading = false;
        group.blocksRaycasts = false;
        yield return Fade(0f);
        gameObject.SetActive(false);
    }

    private IEnumerator Fade(float target)
    {
        while (!Mathf.Approximately(group.alpha, target))
        {
            // ograniczony krok, zeby dluga klatka po ladowaniu nie zjadla efektu
            group.alpha = Mathf.MoveTowards(group.alpha, target, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime);
            yield return null;
        }
    }
}
