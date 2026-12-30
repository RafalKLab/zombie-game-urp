using UnityEngine;

/// <summary>Prowadzi misje po kolei. Pamieta tylko, ktory etap trwa: liczniki same wynikaja z tego, co jest w scenie.</summary>
public class MissionManager : MissionSource, ISceneState
{
    public const string LootStore = "Loot the store";
    // od tego etapu dziala mapa na scianie
    private const int MapStep = 1;
    // zapisy bez tej litery maja stary numer etapu, gdy misja 1 miala jeszcze dwa etapy
    private const string SavePrefix = "m";

    [SerializeField] private BaseManager baseManager;
    [SerializeField] private MapLocationSO store;
    [SerializeField] private float refreshInterval = 0.25f;
    [Tooltip("Tylko do testow w edytorze: od ktorego etapu zaczac nowa gre. 0 = normalnie, 1 = od razu misja ze sklepem.")]
    [SerializeField, Min(0)] private int testStartStep;

    private MissionStep[] steps;
    private int stepIndex;
    private float nextRefresh;

    public bool IsMapUnlocked => stepIndex >= MapStep;

    /// <summary>Null = wszystkie misje zrobione.</summary>
    public override MissionStep CurrentStep => stepIndex < steps.Length ? steps[stepIndex] : null;

    private void Awake()
    {
        // w bazie jest tylko tyle zlomu, ile trzeba na dom i sypialnie, z malym zapasem
        var houseOnly = new[] { BaseBuildingType.House, BaseBuildingType.Bedroom };
        // magazyn dochodzi dopiero ze swoja misja
        var beforeWarehouse = new[] { BaseBuildingType.House, BaseBuildingType.Bedroom, BaseBuildingType.Medbay, BaseBuildingType.Fence, BaseBuildingType.Watchtower };
        steps = new[]
        {
            new MissionStep("Repair the house", "Gather wood and scrap, then build",
                new MissionObjective("House level 1", () => MeasureBuilding(BaseBuildingType.House)),
                new MissionObjective("Build a bedroom", () => MeasureBuilding(BaseBuildingType.Bedroom))) { AllowedBuildings = houseOnly },
            new MissionStep(LootStore, "Choose who goes on the map in the house",
                new MissionObjective("Come back with supplies", () => new MissionObjective.Progress(GameSave.HasReturnedFrom(store.sceneName) ? 1 : 0, 1))) { AllowedBuildings = beforeWarehouse },
            new MissionStep("Build the warehouse", "Clear the right side of the barn",
                new MissionObjective("Warehouse", () => MeasureBuilding(BaseBuildingType.Warehouse))),
        };
#if UNITY_EDITOR
        stepIndex = Mathf.Min(testStartStep, steps.Length);
#endif
        ApplyBuildingLock();
    }

    private void Update()
    {
        // koniec misji ma byc widac, wiec czeka na koniec scenki
        if (CurrentStep == null || Time.time < nextRefresh || ExpeditionTravel.IsTravelling) return;

        nextRefresh = Time.time + refreshInterval;
        CurrentStep.Refresh();
        if (CurrentStep.IsDone) FinishStep();
    }

    private void FinishStep()
    {
        string mission = CurrentStep.Mission;
        stepIndex++;
        CurrentStep?.Refresh();
        ApplyBuildingLock();
        if (CurrentStep == null || CurrentStep.Mission != mission) RaiseMissionCompleted(mission);
    }

    private void ApplyBuildingLock() => baseManager.AllowedBuildings = CurrentStep?.AllowedBuildings;

    private MissionObjective.Progress MeasureBuilding(BaseBuildingType type)
    {
        int percent = 0;
        foreach (BaseSlotData slot in baseManager.GetBaseSlotDataList())
        {
            if (slot.BuildingType != type) continue;

            bool building = slot.SlotState == BaseSlotState.UnderConstruction;
            // w czasie przebudowy na wyzszy poziom ten nizszy juz jest
            if (slot.SlotState == BaseSlotState.Active || (building && slot.StateBeforeConstruction == BaseSlotState.Active))
                return new MissionObjective.Progress(1, 1);

            if (building && slot.UsesBuildPoints) percent = Mathf.Max(percent, 100 * slot.BuildPoints / slot.RequiredPoints);
        }
        return new MissionObjective.Progress(0, 1, percent > 0 ? $"{percent}%" : null);
    }

    bool ISceneState.IsGone => false;

    public string SaveState() => stepIndex > 0 ? SavePrefix + stepIndex : null;

    public void LoadState(string state)
    {
        bool isOld = !state.StartsWith(SavePrefix);
        if (int.TryParse(isOld ? state : state.Substring(SavePrefix.Length), out int saved))
            stepIndex = Mathf.Clamp(isOld ? saved - 1 : saved, 0, steps.Length);
        ApplyBuildingLock();
    }
}
