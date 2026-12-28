using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Panel budynku w widoku bazy: lista pokoi do wyboru.</summary>
public class BuildingGroupPanelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI summaryText;
    [Tooltip("Wzor wiersza. Kopiuje sie sam, tyle razy ile jest pokoi.")]
    [SerializeField] private RoomRowUI rowTemplate;
    [SerializeField] private Button closeButton;

    private readonly List<RoomRowUI> rows = new();
    private BaseBuildingGroup group;
    private BaseManager baseManager;

    public void Show(BaseBuildingGroup newGroup, BaseManager manager, Action<BaseSlotRef> onRoomClick, Action onClose)
    {
        group = newGroup;
        baseManager = manager;
        nameText.text = group.DisplayName;
        rowTemplate.gameObject.SetActive(false);

        foreach (RoomRowUI row in rows) Destroy(row.gameObject);
        rows.Clear();

        foreach (BaseSlotPoint room in group.Rooms)
        {
            if (!baseManager.TryGetSlotById(room.GetSlotId(), out BaseSlotRef slot)) continue;

            RoomRowUI row = Instantiate(rowTemplate, rowTemplate.transform.parent);
            row.Show(slot, onRoomClick);
            rows.Add(row);
        }

        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => onClose());
        gameObject.SetActive(true);
        Refresh();
    }

    public void Hide() => gameObject.SetActive(false);

    // budowa trwa takze przy otwartym panelu
    private void Update() => Refresh();

    private void Refresh()
    {
        if (group == null) return;

        summaryText.text = $"Built {group.CountBuilt(baseManager)} / {group.Rooms.Count}";
        foreach (RoomRowUI row in rows) row.Refresh();
    }
}
