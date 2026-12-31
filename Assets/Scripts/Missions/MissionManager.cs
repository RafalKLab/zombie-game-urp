using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Prowadzi misje po kolei. W jednym etapie moze byc ich kilka naraz, a nastepny zaczyna sie, gdy skoncza sie wszystkie.
/// Pamieta tylko, ktory etap trwa i co w nim zrobiono: liczniki same wynikaja z tego, co jest w grze.
/// </summary>
public class MissionManager : MissionSource, ISceneState
{
    public const string LootStore = "Loot the store";
    // od tego etapu dziala mapa na scianie
    private const int MapStage = 1;
    // od tego eksploracja: ktos wrocil juz ze sklepu
    private const int RaidsStage = 2;
    // zapisy bez tej litery maja stary numer etapu, gdy misja 1 miala jeszcze dwa etapy
    private const string SavePrefix = "m";
    // po tym znaku numery misji skonczonych w trwajacym etapie; zapisy bez niego maja jedna misje na etap
    private const char FinishedMark = ':';

    [SerializeField] private BaseManager baseManager;
    [SerializeField] private MapLocationSO store;
    [SerializeField] private float refreshInterval = 0.25f;
    [Tooltip("Tylko do testow w edytorze: od ktorego etapu zaczac nowa gre. 0 = normalnie, 1 = od razu misja ze sklepem.")]
    [SerializeField, Min(0)] private int testStartStep;

    private MissionStep[][] stages;
    private int stage;
    private MissionStep[] current = System.Array.Empty<MissionStep>();
    private float nextRefresh;

    public bool IsMapUnlocked => stage >= MapStage;
    public bool IsRaidsUnlocked => stage >= RaidsStage;

    public override IReadOnlyList<MissionStep> CurrentSteps => current;

    private void Awake()
    {
        // w bazie jest tylko tyle zlomu, ile trzeba na dom i sypialnie, z malym zapasem
        var houseOnly = new[] { BaseBuildingType.House, BaseBuildingType.Bedroom };
        // magazyn dochodzi dopiero ze swoja misja
        var beforeWarehouse = new[] { BaseBuildingType.House, BaseBuildingType.Bedroom, BaseBuildingType.Medbay, BaseBuildingType.Fence, BaseBuildingType.Watchtower };
        stages = new[]
        {
            new[] { new MissionStep("Repair the house", "Gather wood and scrap, then build",
                new MissionObjective("House level 1", () => MeasureBuilding(BaseBuildingType.House)),
                new MissionObjective("Build a bedroom", () => MeasureBuilding(BaseBuildingType.Bedroom))) { AllowedBuildings = houseOnly } },
            new[] { new MissionStep(LootStore, "Choose who goes on the map in the house",
                new MissionObjective("Come back with supplies", () => new MissionObjective.Progress(GameSave.HasReturnedFrom(store.sceneName) ? 1 : 0, 1))) { AllowedBuildings = beforeWarehouse } },
            new[]
            {
                new MissionStep("Build the warehouse", "Clear the right side of the barn",
                    new MissionObjective("Warehouse", () => MeasureBuilding(BaseBuildingType.Warehouse))),
                new MissionStep("Explore the area", "Command center, Raids tab",
                    new MissionObjective("Send someone out", () => new MissionObjective.Progress(GameSave.Exploration.wasEverSent ? 1 : 0, 1))),
            },
        };
#if UNITY_EDITOR
        stage = Mathf.Min(testStartStep, stages.Length);
#endif
        UpdateCurrent();
    }

    private void Update()
    {
        // koniec misji ma byc widac, wiec czeka na koniec scenki
        if (current.Length == 0 || Time.time < nextRefresh || ExpeditionTravel.IsTravelling) return;

        nextRefresh = Time.time + refreshInterval;
        foreach (MissionStep step in current)
        {
            step.Refresh();
            if (!step.IsDone) continue;

            step.IsFinished = true;
            RaiseMissionCompleted(step.Mission);
        }
        UpdateCurrent();
    }

    private void UpdateCurrent()
    {
        while (stage < stages.Length && stages[stage].All(step => step.IsFinished)) stage++;

        MissionStep[] left = stage < stages.Length ? stages[stage].Where(step => !step.IsFinished).ToArray() : System.Array.Empty<MissionStep>();
        if (!left.SequenceEqual(current))
        {
            current = left;
            foreach (MissionStep step in current) step.Refresh();
        }
        baseManager.AllowedBuildings = current.Length > 0 ? current[0].AllowedBuildings : null;
    }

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

    public string SaveState()
    {
        IEnumerable<int> finished = stage < stages.Length
            ? Enumerable.Range(0, stages[stage].Length).Where(i => stages[stage][i].IsFinished)
            : Enumerable.Empty<int>();
        return $"{SavePrefix}{stage}{FinishedMark}{string.Join(",", finished)}";
    }

    public void LoadState(string state)
    {
        bool isOld = !state.StartsWith(SavePrefix);
        string[] parts = (isOld ? state : state.Substring(SavePrefix.Length)).Split(FinishedMark);
        if (!int.TryParse(parts[0], out int saved)) return;

        stage = Mathf.Clamp(isOld ? saved - 1 : saved, 0, stages.Length);
        foreach (MissionStep step in stages.SelectMany(steps => steps)) step.IsFinished = false;
        if (parts.Length > 1)
        {
            foreach (string number in parts[1].Split(','))
                if (stage < stages.Length && int.TryParse(number, out int i) && i < stages[stage].Length) stages[stage][i].IsFinished = true;
        }
        else if (stage > RaidsStage)
        {
            // magazyn juz stal, zanim doszla misja z eksploracja
            stage = RaidsStage;
            stages[stage][0].IsFinished = true;
        }
        UpdateCurrent();
    }
}
