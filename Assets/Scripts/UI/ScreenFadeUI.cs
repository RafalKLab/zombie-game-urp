using UnityEngine;
using UnityEngine.UI;

/// <summary>Czarny ekran, ktory szybko znika. Zaslania przeskok kamery.</summary>
public class ScreenFadeUI : MonoBehaviour
{
    [SerializeField] private Image image;
    [Tooltip("Ile sekund znika czern.")]
    [SerializeField, Min(0.01f)] private float fadeTime = 0.45f;

    private float alpha;

    private void Awake() => SetAlpha(0f);

    public void FadeFromBlack() => SetAlpha(1f);

    private void Update()
    {
        // ograniczony krok, zeby dluzsza klatka przy zmianie widoku nie zjadla calego efektu
        if (alpha > 0f) SetAlpha(alpha - Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime);
    }

    private void SetAlpha(float value)
    {
        alpha = Mathf.Clamp01(value);
        image.enabled = alpha > 0f;
        image.color = new Color(0f, 0f, 0f, alpha);
    }
}
