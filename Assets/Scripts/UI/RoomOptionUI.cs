using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Kafelek jednego pomieszczenia do wyboru w panelu pokoju.</summary>
public class RoomOptionUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [Tooltip("Widoczne tylko na wybranym kafelku.")]
    [SerializeField] private GameObject selectedMark;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new(0.89f, 0.69f, 0.29f);

    public void Show(BuildingDefinitionSO building, bool selected, Action onClick)
    {
        nameText.text = building.displayName;
        icon.sprite = building.icon;
        icon.color = nameText.color = selected ? selectedColor : normalColor;
        selectedMark.SetActive(selected);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);
}
