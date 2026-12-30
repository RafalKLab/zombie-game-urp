using System;
using System.Collections.Generic;
using System.Linq;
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

    [Header("Rooms")]
    [Tooltip("Opis budynku. Moze byc pusty.")]
    [SerializeField] private TextMeshProUGUI descriptionText;
    [Tooltip("Wybor pomieszczenia w pustym pokoju. Moze byc pusty.")]
    [SerializeField] private GameObject roomOptionsPanel;
    [Tooltip("Czesc panelu chowana na czas wyboru, bo jest w tym samym miejscu. Moze byc pusta.")]
    [SerializeField] private GameObject hiddenByRoomOptions;
    [Tooltip("Naglowek nad wyborem. Moze byc pusty.")]
    [SerializeField] private TextMeshProUGUI optionsHeaderText;
    [SerializeField] private RoomOptionUI[] roomOptions = Array.Empty<RoomOptionUI>();

    [Header("Upgrade")]
    [SerializeField] private Button upgradeButton;
    [Tooltip("Widoczne, gdy pokoj ma nastepny poziom.")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private TextMeshProUGUI upgradeText;

    private BaseManager baseManager;
    private BuildingDefinitionSO chosenOption;
    private string defaultDescription;
    private bool confirmDemolish;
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
        confirmDemolish = false;
        ShowRoomOptions();
        ShowUpgrade();
        RefreshContent(shownSlot);
        ShowActionButton(shownSlot);
        RefreshCost();
    }

    private void RefreshCost()
    {
        bool ruined = shownSlot.Data.SlotState == BaseSlotState.Ruined;
        bool empty = shownSlot.Data.SlotState == BaseSlotState.Empty;
        actionButton.interactable = baseManager != null
            && (!ruined || baseManager.CanAffordRepair(shownSlot))
            && (!empty || baseManager.CanBuild(shownSlot, chosenOption));

        slotStateText.text = GetStateLabel(shownSlot);
        slotStateText.color = GetStateColor(shownSlot);
        if (upgradeButton != null) upgradeButton.interactable = baseManager != null && baseManager.CanUpgrade(shownSlot);
        if (costText == null) return;

        BuildingDefinitionSO planned = ruined ? shownSlot.Point.GetAttachBuildingDefinition() : empty ? chosenOption : null;
        if (baseManager != null && baseManager.IsLockedByMission(planned)) costText.text = "<color=#E3B04A>Finish the current mission first</color>";
        else if (ruined) costText.text = GetCostLabel(shownSlot.Point.GetAttachBuildingDefinition()?.repairCost);
        else if (empty) costText.text = GetCostLabel(chosenOption != null ? chosenOption.buildCost : null);
        else if (confirmDemolish) costText.text = "Half of the materials will return";
        else costText.text = GetCostLabel(GetNextLevel()?.buildCost);
    }

    private void ShowRoomOptions()
    {
        bool empty = shownSlot.Data.SlotState == BaseSlotState.Empty;
        IReadOnlyList<BuildingDefinitionSO> options = shownSlot.Point.GetAvailableBuildOptions();
        if (!empty || options.Count == 0) chosenOption = null;
        else if (chosenOption == null || !options.Contains(chosenOption)) chosenOption = options[0];

        if (roomOptionsPanel != null) roomOptionsPanel.SetActive(chosenOption != null);
        if (hiddenByRoomOptions != null) hiddenByRoomOptions.SetActive(chosenOption == null);
        if (optionsHeaderText != null) optionsHeaderText.text = shownSlot.Point.GetRoom() != null ? "CHOOSE A ROOM" : "FIRST LEVEL";
        for (int i = 0; i < roomOptions.Length; i++)
        {
            if (chosenOption == null || i >= options.Count)
            {
                roomOptions[i].Hide();
                continue;
            }

            BuildingDefinitionSO option = options[i];
            roomOptions[i].Show(option, option == chosenOption, () => ChooseOption(option));
        }

        if (descriptionText == null) return;

        defaultDescription ??= descriptionText.text;
        BuildingDefinitionSO described = chosenOption != null ? chosenOption : shownSlot.Point.GetAttachBuildingDefinition();
        bool hasOwn = described != null && !string.IsNullOrEmpty(described.description);
        descriptionText.text = hasOwn ? described.description : defaultDescription;
    }

    private BuildingDefinitionSO GetNextLevel()
    {
        if (shownSlot.Data.SlotState != BaseSlotState.Active) return null;

        BuildingDefinitionSO building = shownSlot.Point.GetAttachBuildingDefinition();
        return building != null ? building.upgrade : null;
    }

    private void ShowUpgrade()
    {
        BuildingDefinitionSO next = GetNextLevel();
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(next != null);
            if (next != null && hiddenByRoomOptions != null) hiddenByRoomOptions.SetActive(false);
        }
        if (upgradeText != null && next != null) upgradeText.text = $"<color=#E3B04A>Level {next.level}</color>\n{next.description}";
        if (upgradeButton == null) return;

        upgradeButton.gameObject.SetActive(next != null);
        upgradeButton.onClick.RemoveAllListeners();
        upgradeButton.onClick.AddListener(CallUpgrade);
    }

    private void CallUpgrade()
    {
        if (baseManager.TryUpgrade(shownSlot)) RefreshAll();
    }

    private void ChooseOption(BuildingDefinitionSO option)
    {
        chosenOption = option;
        RefreshAll();
    }

    private string GetCostLabel(List<ResourceCost> costs)
    {
        if (costs == null || baseManager == null) return string.Empty;

        string label = string.Empty;
        foreach (ResourceCost cost in costs)
        {
            int owned = baseManager.GetResourceManager().GetResourceAmount(cost.resourceType);
            if (label.Length > 0) label += "   ";
            // czego brakuje, to na czerwono
            string amount = owned >= cost.amount ? $"{owned}/{cost.amount}" : $"<color=#E0705F>{owned}/{cost.amount}</color>";
            label += $"{cost.resourceType.displayName}: {amount}";
        }

        return label;
    }

    public static Color GetStateColor(BaseSlotRef slot)
    {
        if (slot.Data.SlotState != BaseSlotState.Empty || !slot.Point.HasBuildOptions) return GetStateColor(slot.Data.SlotState);

        // zagracony jak zniszczony, oczyszczony czeka na budowe
        return GetStateColor(slot.Point.IsCluttered ? BaseSlotState.Ruined : BaseSlotState.UnderConstruction);
    }

    public static string GetStateLabel(BaseSlotRef slot)
    {
        BuildingDefinitionSO building = slot.Point.GetAttachBuildingDefinition();
        if (slot.Data.SlotState == BaseSlotState.Active && building != null && building.level > 0)
            return building.sleepingPlaces > 0 ? $"Level {building.level}, sleeps {building.sleepingPlaces}" : $"Level {building.level}";

        if (slot.Data.SlotState != BaseSlotState.Empty || !slot.Point.HasBuildOptions) return GetStateLabel(slot.Data);
        if (!slot.Point.IsCluttered) return "Ready to build";

        RoomArea room = slot.Point.GetRoom();
        return $"Cluttered, cleared {room.ClutterTotal - room.ClutterLeft} / {room.ClutterTotal}";
    }

    public static Color GetStateColor(BaseSlotState state) => state switch
    {
        BaseSlotState.Ruined => new Color(0.88f, 0.44f, 0.37f),
        BaseSlotState.UnderConstruction => new Color(0.89f, 0.69f, 0.29f),
        BaseSlotState.Active => new Color(0.56f, 0.76f, 0.47f),
        _ => new Color(0.65f, 0.67f, 0.66f),
    };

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

        chosenOption = null;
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
        displayNameText.text = baseSlotRef.Point.GetDisplayName();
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
                if (baseSlotRef.Data.IsPredefined || !baseSlotRef.Point.GetAttachBuildingDefinition().canBeDemolished)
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
        if (baseManager.TryBuild(baseSlotRef, chosenOption)) RefreshAll();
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
        // drugie klikniecie potwierdza
        if (!confirmDemolish)
        {
            confirmDemolish = true;
            actionButtonText.text = "Sure?";
            return;
        }

        if (baseManager.TryDemolish(baseSlotRef)) RefreshAll();
    }
}