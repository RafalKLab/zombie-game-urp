using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jedna osoba w zakladce Raids, w bazie albo w terenie.</summary>
public class RaidRowUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image portrait;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI detailText;
    [Tooltip("Widoczne tylko przy wybranej osobie.")]
    [SerializeField] private GameObject selectedMark;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new(0.89f, 0.69f, 0.29f);

    public void Show(CharacterSO character, string detail, bool selected, Action onClick)
    {
        portrait.sprite = character.sprite;
        portrait.enabled = character.sprite != null;
        nameText.text = character.characterName;
        nameText.color = selected ? selectedColor : normalColor;
        detailText.text = detail;
        selectedMark.SetActive(selected);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);
}
