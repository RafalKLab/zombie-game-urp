using TMPro;
using UnityEngine;

/// <summary>Jeden wiersz podpowiedzi: klawisz i nazwa akcji.</summary>
public class InteractionPromptRowUI : MonoBehaviour
{
    [SerializeField] private GameObject keyBox;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private CanvasGroup group;
    [SerializeField, Range(0f, 1f)] private float unavailableAlpha = 0.4f;

    public void Set(string key, string label, bool available)
    {
        bool hasKey = !string.IsNullOrEmpty(key);
        if (keyBox.activeSelf != hasKey) keyBox.SetActive(hasKey);
        if (hasKey && keyText.text != key) keyText.text = key;
        if (labelText.text != label) labelText.text = label;
        group.alpha = available ? 1f : unavailableAlpha;
    }
}
