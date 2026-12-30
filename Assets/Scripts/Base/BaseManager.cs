using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BaseManager : MonoBehaviour
{
    // jaka czesc materialow wraca po rozbiorce
    private const float DemolishRefund = 0.5f;

    [SerializeField] private Faction faction;

    [SerializeField] private Transform center;
    [SerializeField] private float baseRadius;

    [Header("Base slots")]
    [SerializeField] private List<BaseSlotPoint> baseSlotPointList = new List<BaseSlotPoint>();
    private List<BaseSlotData> baseSlotDataList = new List<BaseSlotData>();
    private Dictionary<string, BaseSlotPoint> baseSlotPointById = new();
    private Dictionary<string, BaseSlotData> baseSlotDataById = new();

    [Header("Debug")]
    //[SerializeField] private BuildingDefinitionSO buildingDefinitionSO;
    [SerializeField] private int bIdenx;

    private BaseRadar baseRadar;
    private BaseSupplyManager baseSupplyManager;
    private ResourceManager resourceManager;
    private BaseDefenseController baseDefenseController;

    private BaseSlotService baseSlotService;

    private void Awake()
    {
        baseRadar = GetComponent<BaseRadar>();
        baseSupplyManager = GetComponent<BaseSupplyManager>();
        resourceManager = GetComponent<ResourceManager>();
        baseDefenseController = GetComponent<BaseDefenseController>();

        baseSlotService = new BaseSlotService();
        InitializeSlots();
    }

    private void Update()
    {
        UpdateBuildingConstruction(Time.deltaTime);
    }

    private void InitializeSlots()
    {
        baseSlotDataList.Clear();
        baseSlotPointById.Clear();
        baseSlotDataById.Clear();

        foreach (BaseSlotPoint slotPoint in baseSlotPointList)
        {
            string slotId = slotPoint.GetSlotId();

            if (baseSlotPointById.ContainsKey(slotId))
            {
                Debug.LogError($"Duplicate slotId detected: {slotId}", this);
                continue;
            }

            BaseSlotData data = slotPoint.CreateSlotData();

            baseSlotDataList.Add(data);
            baseSlotPointById.Add(slotId, slotPoint);
            baseSlotDataById.Add(slotId, data);

            slotPoint.SyncVisual(data);
        }
    }

    public Faction GetFaction() => faction;
    public BaseRadar GetBaseRadar() => baseRadar;
    public ResourceManager GetResourceManager() => resourceManager;
    public BaseSupplyManager GetBaseSupplyManager() => baseSupplyManager;

    public BaseDefenseController GetBaseDefenseController() => baseDefenseController;

    public Vector3 GetCenter() => center != null ? center.position : transform.position;
    public float GetRadius() => baseRadius;

    public List<BaseSlotPoint> GetBaseSlotPointList() => baseSlotPointList;
    public List<BaseSlotData> GetBaseSlotDataList() => baseSlotDataList;
    public bool CanBuildOnSlot(BaseSlotData baseSlotData) => baseSlotService.CanBuildOnSlot(baseSlotData);
    public bool CanRepairSlot(BaseSlotData baseSlotData) => baseSlotService.CanRepairSlot(baseSlotData);
    public bool CanDemolishSlot(BaseSlotData baseSlotData) => baseSlotService.CanDemolishSlot(baseSlotData);

    public bool TryFinishConstruction(BaseSlotData baseSlotData) => baseSlotService.TryFinishConstruction(baseSlotData);
    public bool TryDemolish(BaseSlotData baseSlotData) => baseSlotService.TryDemolish(baseSlotData);

    /// <summary>Tylko te budynki mozna teraz budowac i naprawiac. Null = wszystkie. Ustawia misja.</summary>
    public IReadOnlyList<BaseBuildingType> AllowedBuildings { get; set; }

    public bool IsLockedByMission(BuildingDefinitionSO building) =>
        building != null && AllowedBuildings != null && !AllowedBuildings.Contains(building.buildingType);

    /// <summary>
    /// Miejsce, z ktorym na razie nic nie wolno zrobic: plot w czasie pierwszej misji albo magazyn przed swoja misja.
    /// Mapa bazy go nie pokazuje.
    /// </summary>
    public bool IsHiddenByMission(BaseSlotRef slotRef)
    {
        if (slotRef.Data.SlotState == BaseSlotState.Ruined) return IsLockedByMission(slotRef.Point.GetAttachBuildingDefinition());

        return slotRef.Data.SlotState == BaseSlotState.Empty && slotRef.Point.HasBuildOptions
            && slotRef.Point.GetAvailableBuildOptions().All(IsLockedByMission);
    }

    /// <summary>Caly budynek jest ukryty, gdy w zadnym jego pokoju nic nie wolno zrobic.</summary>
    public bool IsHiddenByMission(BaseBuildingGroup group) =>
        group.Rooms.All(room => TryGetSlotById(room.GetSlotId(), out BaseSlotRef slot) && IsHiddenByMission(slot));

    public bool CanAffordRepair(BaseSlotRef slotRef)
    {
        BuildingDefinitionSO building = slotRef.Point.GetAttachBuildingDefinition();
        return building != null && building.canBeRepaired && !IsLockedByMission(building) && resourceManager.CanAfford(building.repairCost);
    }

    /// <summary>Pobiera koszt z zasobow bazy i zaczyna naprawe.</summary>
    public bool TryRepair(BaseSlotRef slotRef)
    {
        if (!CanAffordRepair(slotRef)) return false;

        BuildingDefinitionSO building = slotRef.Point.GetAttachBuildingDefinition();
        if (!baseSlotService.TryStartRepair(slotRef.Data, building.repairTime, building.buildPoints)) return false;

        resourceManager.TrySpend(building.repairCost);
        slotRef.Point.SyncVisual(slotRef.Data);
        if (slotRef.Data.UsesBuildPoints) ConstructionSite.Create(this, slotRef);
        return true;
    }

    public bool CanBuild(BaseSlotRef slotRef, BuildingDefinitionSO building)
    {
        return building != null && building.canBeBuilt && !IsLockedByMission(building)
            && baseSlotService.CanBuildOnSlot(slotRef.Data)
            && !slotRef.Point.IsCluttered
            && resourceManager.CanAfford(building.buildCost);
    }

    /// <summary>Pobiera koszt i zaczyna budowe w pustym miejscu, np. w oczyszczonym pokoju.</summary>
    public bool TryBuild(BaseSlotRef slotRef, BuildingDefinitionSO building)
    {
        if (!CanBuild(slotRef, building)) return false;
        if (!baseSlotService.TryStartBuild(slotRef.Data, building.buildingType, building.buildTime, building.buildPoints)) return false;

        resourceManager.TrySpend(building.buildCost);
        if (slotRef.Point.GetRoom() != null) slotRef.Point.GetRoom().RemoveRubble();

        slotRef.Point.AttachBuildingDefinition(building);
        slotRef.Point.SyncVisual(slotRef.Data);
        if (slotRef.Data.UsesBuildPoints) ConstructionSite.Create(this, slotRef);
        return true;
    }

    public bool CanUpgrade(BaseSlotRef slotRef)
    {
        BuildingDefinitionSO building = slotRef.Point.GetAttachBuildingDefinition();
        return slotRef.Data.SlotState == BaseSlotState.Active
            && building != null && building.upgrade != null
            && resourceManager.CanAfford(building.upgrade.buildCost);
    }

    /// <summary>Zaczyna przebudowe na nastepny poziom.</summary>
    public bool TryUpgrade(BaseSlotRef slotRef)
    {
        if (!CanUpgrade(slotRef)) return false;

        BuildingDefinitionSO next = slotRef.Point.GetAttachBuildingDefinition().upgrade;
        if (!baseSlotService.TryStartUpgrade(slotRef.Data, next.buildTime, next.buildPoints)) return false;

        resourceManager.TrySpend(next.buildCost);
        slotRef.Point.StartUpgrade(next);
        slotRef.Point.SyncVisual(slotRef.Data);
        if (slotRef.Data.UsesBuildPoints) ConstructionSite.Create(this, slotRef);
        return true;
    }

    /// <summary>Rozbiera gotowy budynek i oddaje czesc materialow. Miejsce jest znowu puste.</summary>
    public bool TryDemolish(BaseSlotRef slotRef)
    {
        BuildingDefinitionSO building = slotRef.Point.GetAttachBuildingDefinition();
        if (building == null || !building.canBeDemolished) return false;
        if (!baseSlotService.TryDemolish(slotRef.Data)) return false;

        RefundAllLevels(slotRef.Point, building);
        slotRef.Point.DettachBuildingDefinition();
        slotRef.Point.SyncVisual(slotRef.Data);
        return true;
    }

    private void RefundAllLevels(BaseSlotPoint point, BuildingDefinitionSO builtLevel)
    {
        foreach (BuildingDefinitionSO option in point.GetBuildOptions())
        {
            var levels = new List<BuildingDefinitionSO>();
            for (BuildingDefinitionSO level = option; level != null && !levels.Contains(level); level = level.upgrade)
            {
                levels.Add(level);
                if (level != builtLevel) continue;

                foreach (BuildingDefinitionSO paid in levels) resourceManager.Refund(paid.buildCost, DemolishRefund);
                return;
            }
        }
    }

    /// <summary>Przerywa prace i oddaje koszt. Przy budowie na punkty tylko za czesc, ktorej jeszcze nie zbudowano.</summary>
    public bool TryCancelConstruction(BaseSlotRef slotRef)
    {
        float left = slotRef.Data.UsesBuildPoints
            ? 1f - (float)slotRef.Data.BuildPoints / slotRef.Data.RequiredPoints
            : 1f;
        if (!baseSlotService.TryCancelConstruction(slotRef.Data)) return false;

        BuildingDefinitionSO building = slotRef.Point.GetAttachBuildingDefinition();
        if (building != null && slotRef.Data.SlotState == BaseSlotState.Ruined)
            resourceManager.Refund(building.repairCost, left);

        if (building != null && slotRef.Data.SlotState == BaseSlotState.Active)
        {
            resourceManager.Refund(building.buildCost, left);
            slotRef.Point.CancelUpgrade();
        }

        if (building != null && slotRef.Data.SlotState == BaseSlotState.Empty)
        {
            resourceManager.Refund(building.buildCost, left);
            slotRef.Data.SetBuildingType(BaseBuildingType.None);
            slotRef.Point.DettachBuildingDefinition();
        }

        slotRef.Point.SyncVisual(slotRef.Data);
        return true;
    }

    /// <summary>Dodaje punkty z uderzenia. Zwraca true, gdy budowa jest gotowa.</summary>
    public bool AddBuildPoints(BaseSlotRef slotRef, int points)
    {
        slotRef.Data.AddBuildPoints(points);
        if (!slotRef.Data.IsConstructionFinished()) return false;

        FinalizeSlotConstruction(slotRef.Data);
        return true;
    }

    [ContextMenu("Debug Repair on slot")]
    public void RepairSlot()
    {
        int slotIndex = bIdenx;
        if (slotIndex < 0 || slotIndex >= baseSlotDataList.Count) return;

        BaseSlotData slotData = baseSlotDataList[slotIndex];
        BaseSlotPoint baseSlotPoint = baseSlotPointList[slotIndex];

        BuildingDefinitionSO slotBuilding = baseSlotPoint.GetAttachBuildingDefinition();

        bool success = baseSlotService.TryStartRepair(
            slotData,
            slotBuilding.repairTime
        );

        if (success)
        {
            baseSlotPoint.SyncVisual(slotData);
        }

        Debug.Log($"RepairSlot success: {success}, state: {slotData.SlotState}, building: {slotData.BuildingType}, time: {slotData.BuildRemainingTime}");
    }

    private void UpdateBuildingConstruction(float deltaTime)
    {
        foreach (BaseSlotData baseSlotData in baseSlotDataList)
        {
            if (baseSlotData.SlotState != BaseSlotState.UnderConstruction) continue;
            if (baseSlotData.UsesBuildPoints) continue;

            baseSlotData.TickConstruction(deltaTime);

            if (baseSlotData.BuildRemainingTime > 0f) continue;

            FinalizeSlotConstruction(baseSlotData);
        }
    }

    private void FinalizeSlotConstruction(BaseSlotData baseSlotData)
    {
        if (baseSlotData == null) return;

        bool success = baseSlotService.TryFinishConstruction(baseSlotData);
        if (!success)
        {
            Debug.LogWarning($"Failed to finalize construction on slot: {baseSlotData.SlotId}", this);
            return;
        }

        if (!baseSlotPointById.TryGetValue(baseSlotData.SlotId, out BaseSlotPoint baseSlotPoint))
        {
            Debug.LogWarning($"Could not find matching BaseSlotPoint for slot: {baseSlotData.SlotId}", this);
            return;
        }

        baseSlotPoint.SyncVisual(baseSlotData);

        Debug.Log($"Construction finalized on slot: {baseSlotData.SlotId}", this);
    }

    public List<BaseSlotSaveData> CaptureSlots()
    {
        var saved = new List<BaseSlotSaveData>();
        foreach (BaseSlotData data in baseSlotDataList)
        {
            BaseSlotPoint point = baseSlotPointById[data.SlotId];
            GameObject building = point.GetSpawnedBuilding();
            saved.Add(new BaseSlotSaveData
            {
                slotId = data.SlotId,
                state = data.SlotState,
                stateBeforeConstruction = data.StateBeforeConstruction,
                building = GameCatalogSO.IdOf(point.GetAttachBuildingDefinition()),
                levelBeforeUpgrade = GameCatalogSO.IdOf(point.GetLevelBeforeUpgrade()),
                buildRemainingTime = data.BuildRemainingTime,
                requiredPoints = data.RequiredPoints,
                buildPoints = data.BuildPoints,
                storages = CaptureStorages(building),
                rubbleRemoved = point.GetRoom() != null && point.GetRoom().IsRubbleRemoved,
                finishedParts = data.SlotState == BaseSlotState.UnderConstruction && building != null && building.TryGetComponent(out ConstructionSite site)
                    ? site.CaptureFinishedParts()
                    : new List<int>(),
            });
        }
        return saved;
    }

    private static List<InventoryData> CaptureStorages(GameObject building)
    {
        var storages = new List<InventoryData>();
        if (building == null) return storages;

        foreach (Inventory storage in building.GetComponentsInChildren<Inventory>(true)) storages.Add(InventoryState.Capture(storage));
        return storages;
    }

    private static void RestoreStorages(GameObject building, List<InventoryData> saved)
    {
        if (building == null) return;

        Inventory[] storages = building.GetComponentsInChildren<Inventory>(true);
        for (int i = 0; i < storages.Length && i < saved.Count; i++) InventoryState.Restore(storages[i], saved[i]);
    }

    /// <summary>Budynki i place budowy z zapisu gry. Nic nie kosztuja.</summary>
    public void RestoreSlots(List<BaseSlotSaveData> savedSlots)
    {
        foreach (BaseSlotSaveData saved in savedSlots)
        {
            if (!TryGetSlotById(saved.slotId, out BaseSlotRef slot)) continue;

            BuildingDefinitionSO building = GameCatalogSO.Find<BuildingDefinitionSO>(saved.building);
            // budynku nie ma juz w grze, wiec miejsce zostaje takie jak na start
            if (building == null && saved.state != BaseSlotState.Empty) continue;

            if (saved.rubbleRemoved && slot.Point.GetRoom() != null) slot.Point.GetRoom().RemoveRubble();
            slot.Data.Restore(saved.state, saved.stateBeforeConstruction, building != null ? building.buildingType : BaseBuildingType.None,
                saved.buildRemainingTime, saved.requiredPoints, saved.buildPoints);
            slot.Point.RestoreBuilding(building, GameCatalogSO.Find<BuildingDefinitionSO>(saved.levelBeforeUpgrade));
            slot.Point.SyncVisual(slot.Data);
            RestoreStorages(slot.Point.GetSpawnedBuilding(), saved.storages);

            if (saved.state != BaseSlotState.UnderConstruction || !slot.Data.UsesBuildPoints) continue;
            ConstructionSite.Create(this, slot);
            if (slot.Point.GetSpawnedBuilding() != null) slot.Point.GetSpawnedBuilding().GetComponent<ConstructionSite>().RestoreFinishedParts(saved.finishedParts);
        }
    }

    public bool TryGetSlotById(string targetSlotId, out BaseSlotRef slotRef)
    {
        slotRef = default;

        if (!baseSlotPointById.TryGetValue(targetSlotId, out var point))
            return false;

        if (!baseSlotDataById.TryGetValue(targetSlotId, out var data))
            return false;

        slotRef = new BaseSlotRef(point, data);
        return true;
    }
}

public readonly struct BaseSlotRef
{
    public BaseSlotPoint Point { get; }
    public BaseSlotData Data { get; }

    public BaseSlotRef(BaseSlotPoint point, BaseSlotData data)
    {
        Point = point;
        Data = data;
    }
}