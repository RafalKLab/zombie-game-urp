using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Punkt na mapie okolicy.</summary>
public class MapPinUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI stateText;
    [Tooltip("Widoczne tylko na wybranym punkcie.")]
    [SerializeField] private GameObject selectedMark;

    public MapLocationSO Location { get; private set; }

    public void Init(MapLocationSO location, Action<MapLocationSO> onClick)
    {
        Location = location;
        nameText.text = location.displayName;
        icon.sprite = location.icon;
        button.onClick.AddListener(() => onClick(location));

        var rect = (RectTransform)transform;
        rect.anchorMin = rect.anchorMax = location.mapPosition;
        rect.anchoredPosition = Vector2.zero;
        gameObject.SetActive(true);
    }

    public void Refresh(bool selected, string state)
    {
        selectedMark.SetActive(selected);
        stateText.text = state;
    }
}
