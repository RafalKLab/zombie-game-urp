using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Ekran napadu: czarne pasy, napisy i jedna podpowiedz z klawiszem.</summary>
public class RobberyUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private CanvasGroup bars;
    [SerializeField] private TextMeshProUGUI subtitle;
    [SerializeField] private CanvasGroup prompt;
    [SerializeField] private TextMeshProUGUI promptText;
    [Tooltip("Pasek czasu, ktory zostal na decyzje.")]
    [SerializeField] private Image timeBar;

    public CanvasGroup BlackScreen => blackScreen;

    public void Clear()
    {
        blackScreen.alpha = 0f;
        ShowBars(false);
        Say("");
        HidePrompt();
    }

    public void ShowBars(bool shown) => bars.alpha = shown ? 1f : 0f;

    public void Say(string text) => subtitle.text = text;

    public void ShowPrompt(string text, bool withTime)
    {
        promptText.text = text;
        prompt.alpha = 1f;
        timeBar.transform.parent.gameObject.SetActive(withTime);
        SetTimeLeft(1f);
    }

    public void SetTimeLeft(float part) => timeBar.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(part), 1f);

    public void HidePrompt() => prompt.alpha = 0f;
}
