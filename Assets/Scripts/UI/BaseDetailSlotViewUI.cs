using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BaseDetailSlotViewUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI displayNameText;
    [SerializeField] private TextMeshProUGUI slotStateText;
    [SerializeField] private Button actionButton;
    [SerializeField] private TextMeshProUGUI actionButtonText;
    [SerializeField] private Button closeButton;

    [Tooltip("Koszt naprawy albo czas do konca prac. Moze byc puste.")]
    [SerializeField] private TextMeshProUGUI costText;

    private BaseManager baseManager;
    private BaseSlotRef shownSlot;
    private BaseSlotState shownState;

    private void Update()
    {
        if (shownSlot.Data == null) return;

        // prace skonczyly sie, gdy panel jest otwarty
        if (shownSlot.Data.SlotState != shownState) RefreshAll();
        else RefreshCost();
    }

    private void RefreshAll()
    {
        shownState = shownSlot.Data.SlotState;
        RefreshContent(shownSlot);
        ShowActionButton(shownSlot);
        RefreshCost();
    }

    private void RefreshCost()
    {
        bool ruined = shownSlot.Data.SlotState == BaseSlotState.Ruined;
        actionButton.interactable = !ruined || (baseManager != null && baseManager.CanAffordRepair(shownSlot));

        slotStateText.text = GetStateLabel(shownSlot.Data);
        if (costText != null) costText.text = ruined ? GetRepairCostLabel() : string.Empty;
    }

    private string GetRepairCostLabel()
    {
        BuildingDefinitionSO building = shownSlot.Point.GetAttachBuildingDefinition();
        if (building == null || building.repairCost == null || baseManager == null) return string.Empty;

        string label = string.Empty;
        foreach (ResourceCost cost in building.repairCost)
        {
            int owned = baseManager.GetResourceManager().GetResourceAmount(cost.resourceType);
            if (label.Length > 0) label += "   ";
            label += $"{cost.resourceType.displayName}: {owned}/{cost.amount}";
        }

        return label;
    }

    public static string GetStateLabel(BaseSlotData data)
    {
        if (data.SlotState != BaseSlotState.UnderConstruction) return data.SlotState.ToString();
        if (data.UsesBuildPoints) return $"Under construction {data.BuildPoints} / {data.RequiredPoints}";

        int seconds = Mathf.CeilToInt(data.BuildRemainingTime);
        return $"Under construction {seconds / 60}:{seconds % 60:00}";
    }

    public void Show(BaseSlotRef baseSlotRef, Action closeAction, BaseManager manager)
    {
        baseManager = manager;
        if (baseSlotRef.Point == null) return;
        if (baseSlotRef.Data == null) return;
        if (displayNameText == null) return;
        if (slotStateText == null) return;

        shownSlot = baseSlotRef;
        ShowCloseButton(closeAction);
        RefreshAll();

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        shownSlot = default;

        HideCloseButton();
        HideActionButton();

        displayNameText.text = string.Empty;
        slotStateText.text = string.Empty;
    }

    private void RefreshContent(BaseSlotRef baseSlotRef)
    {
        BuildingDefinitionSO buildingDefinitionSO = baseSlotRef.Point.GetAttachBuildingDefinition();

        if (buildingDefinitionSO != null)
        {
            displayNameText.text = buildingDefinitionSO.displayName;
        }
        else
        {
            displayNameText.text = "Empty slot";
        }

        slotStateText.text = baseSlotRef.Data.SlotState.ToString();
    }

    private void ShowCloseButton(Action closeAction)
    {
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => closeAction?.Invoke());
        closeButton.gameObject.SetActive(true);
    }

    private void HideCloseButton()
    {
        closeButton.onClick.RemoveAllListeners();
        closeButton.gameObject.SetActive(false);
    }

    private void ShowActionButton(BaseSlotRef baseSlotRef)
    {
        switch (baseSlotRef.Data.SlotState)
        {
            case BaseSlotState.UnderConstruction:
                ShowCancelButton(baseSlotRef);
                return;

            case BaseSlotState.Ruined:
                ShowRepairButton(baseSlotRef);
                return;

            case BaseSlotState.Empty:
                ShowBuildButton(baseSlotRef);
                return;

            case BaseSlotState.Active:
                if (baseSlotRef.Data.IsPredefined)
                {
                    HideActionButton();
                    return;
                }

                ShowDemolishButton(baseSlotRef);
                return;

            default:
                HideActionButton();
                return;
        }
    }

    private void ShowBuildButton(BaseSlotRef baseSlotRef)
    {
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => CallBuild(baseSlotRef));
        actionButtonText.text = "Build";
        actionButton.gameObject.SetActive(true);
    }

    private void ShowRepairButton(BaseSlotRef baseSlotRef)
    {
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => CallRepair(baseSlotRef));
        actionButtonText.text = "Repair";
        actionButton.gameObject.SetActive(true);
    }

    private void ShowCancelButton(BaseSlotRef baseSlotRef)
    {
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => CallCancel(baseSlotRef));
        actionButtonText.text = "Cancel";
        actionButton.gameObject.SetActive(true);
    }

    private void ShowDemolishButton(BaseSlotRef baseSlotRef)
    {
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => CallDemolish(baseSlotRef));
        actionButtonText.text = "Demolish";
        actionButton.gameObject.SetActive(true);
    }

    private void HideActionButton()
    {
        actionButton.onClick.RemoveAllListeners();
        actionButtonText.text = string.Empty;
        actionButton.gameObject.SetActive(false);
    }

    private void CallBuild(BaseSlotRef baseSlotRef)
    {
        Debug.Log("Build action called");
    }

    private void CallRepair(BaseSlotRef baseSlotRef)
    {
        if (baseManager.TryRepair(baseSlotRef)) RefreshAll();
    }

    private void CallCancel(BaseSlotRef baseSlotRef)
    {
        if (baseManager.TryCancelConstruction(baseSlotRef)) RefreshAll();
    }

    private void CallDemolish(BaseSlotRef baseSlotRef)
    {
        Debug.Log("Demolish action called");
    }
}