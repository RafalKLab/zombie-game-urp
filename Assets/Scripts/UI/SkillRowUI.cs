using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jedna umiejetnosc w menu postaci: nazwa, poziom i kreski.</summary>
public class SkillRowUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [Tooltip("Po jednej na poziom.")]
    [SerializeField] private Image[] bars;
    [SerializeField] private Color fullColor = Color.white;
    [SerializeField] private Color emptyColor = new(1f, 1f, 1f, 0.12f);

    public void Show(string skillName, int level)
    {
        nameText.text = skillName;
        levelText.text = $"Level {level}";
        for (int i = 0; i < bars.Length; i++) bars[i].color = i < level ? fullColor : emptyColor;
    }
}
