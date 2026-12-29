using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jeden wiersz kreatora: nazwa, strzalki, wartosc i probka koloru.</summary>
public class HeroCreatorRowUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private Image swatch;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;

    private Action<int> onStep;

    private void Awake()
    {
        previousButton.onClick.AddListener(() => onStep?.Invoke(-1));
        nextButton.onClick.AddListener(() => onStep?.Invoke(1));
    }

    public void Setup(string label, Action<int> step)
    {
        labelText.text = label;
        onStep = step;
    }

    public void SetValue(string value, Color? color = null)
    {
        valueText.text = value;
        swatch.gameObject.SetActive(color.HasValue);
        if (color.HasValue) swatch.color = color.Value;
    }
}
