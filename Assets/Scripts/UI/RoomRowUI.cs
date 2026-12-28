using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jeden pokoj na liscie w panelu budynku.</summary>
public class RoomRowUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [Tooltip("Ikona pokoju, w ktorym nic jeszcze nie stoi.")]
    [SerializeField] private Sprite emptyIcon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI stateText;
    [SerializeField] private Image stateMark;

    private BaseSlotRef slot;

    public void Show(BaseSlotRef newSlot, Action<BaseSlotRef> onClick)
    {
        slot = newSlot;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick(slot));
        gameObject.SetActive(true);
        Refresh();
    }

    public void Refresh()
    {
        BuildingDefinitionSO building = slot.Point.GetAttachBuildingDefinition();
        string roomName = slot.Point.GetPlaceName();

        nameText.text = building != null ? $"{building.displayName}  <size=70%><color=#99A19E>{roomName}</color></size>" : roomName;
        icon.sprite = building != null && building.icon != null ? building.icon : emptyIcon;
        stateText.text = BaseDetailSlotViewUI.GetStateLabel(slot);
        stateText.color = stateMark.color = BaseDetailSlotViewUI.GetStateColor(slot);
    }
}
