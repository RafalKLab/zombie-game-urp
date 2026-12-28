using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BaseViewSlotUI : MonoBehaviour
{
    [SerializeField] private string mapSlotId;
    [Tooltip("Zamiast jednego miejsca caly budynek z lista pokoi. Wtedy Map Slot Id jest puste.")]
    [SerializeField] private BaseBuildingGroup group;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI mainText;
    [SerializeField] private TextMeshProUGUI secText;
    [Tooltip("Pasek w kolorze stanu. Moze byc pusty.")]
    [SerializeField] private Image stateMark;

    [Tooltip("Etykieta trzyma sie swojego miejsca w swiecie, zamiast stalej pozycji na ekranie.")]
    [SerializeField] private bool placeOverSlot;
    [Tooltip("Miejsce na gorny pasek i surowce, etykieta tam nie wchodzi.")]
    [SerializeField] private float topMargin = 130f;

    [Tooltip("Przesuniecie etykiety na ekranie, gdy dwa miejsca sa blisko siebie.")]
    [SerializeField] private Vector2 labelOffset;

    private BaseManager baseManager;

    public string SlotId => mapSlotId;
    public BaseBuildingGroup Group => group;

    private void LateUpdate()
    {
        UpdateVisual();
        if (placeOverSlot) PlaceOverSlot();
    }

    private void PlaceOverSlot()
    {
        Camera cam = Camera.main;
        if (cam == null || baseManager == null) return;
        if (!TryGetWorldPosition(out Vector3 worldPosition)) return;

        Vector3 screenPoint = cam.WorldToScreenPoint(worldPosition);
        RectTransform rect = (RectTransform)transform;
        RectTransform parent = (RectTransform)rect.parent;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, null, out Vector2 local))
        {
            local += labelOffset;
            // etykieta nie wychodzi poza ekran
            Vector2 limit = (parent.rect.size - rect.rect.size) * 0.5f - Vector2.one * 20f;
            local.x = Mathf.Clamp(local.x, -limit.x, limit.x);
            local.y = Mathf.Clamp(local.y, -limit.y, limit.y - topMargin);
            rect.localPosition = local;
        }
    }

    private bool TryGetWorldPosition(out Vector3 position)
    {
        position = Vector3.zero;
        if (group != null)
        {
            position = group.transform.position;
            return true;
        }
        if (!baseManager.TryGetSlotById(mapSlotId, out BaseSlotRef baseSlotRef)) return false;

        position = baseSlotRef.Point.transform.position;
        return true;
    }

    private void UpdateGroupVisual()
    {
        int built = group.CountBuilt(baseManager);
        bool allBuilt = built == group.Rooms.Count;
        mainText.text = group.DisplayName;
        secText.text = $"Built {built} / {group.Rooms.Count}";
        secText.color = BaseDetailSlotViewUI.GetStateColor(allBuilt ? BaseSlotState.Active : BaseSlotState.UnderConstruction);
        if (stateMark != null) stateMark.color = secText.color;
    }

    public void InitGroupButton(Action<BaseBuildingGroup> onClick)
    {
        if (button == null) return;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick(group));
    }

    public void SetBaseManager(BaseManager baseManager)
    {
        this.baseManager = baseManager;
    }

    public void UpdateVisual()
    {
        if (baseManager == null) return;
        if (mainText == null) return;
        if (secText == null) return;

        if (group != null)
        {
            UpdateGroupVisual();
            return;
        }

        if (baseManager.TryGetSlotById(mapSlotId, out BaseSlotRef baseSlotRef))
        {
            mainText.text = baseSlotRef.Point.GetDisplayName();

            secText.text = BaseDetailSlotViewUI.GetStateLabel(baseSlotRef);
            if (stateMark != null)
                stateMark.color = secText.color = BaseDetailSlotViewUI.GetStateColor(baseSlotRef);
        }
    }

    public void InitButton(Action<BaseSlotRef> enablePreviewAction)
    {
        if (button == null) return;

        // get slot point
        if (baseManager == null) return;

        if (baseManager.TryGetSlotById(mapSlotId, out BaseSlotRef baseSlotRef))
        {
            button.onClick.RemoveAllListeners();

            button.onClick.AddListener(() => enablePreviewAction(baseSlotRef));
        } else
        {
            return;
        }
    }
}
