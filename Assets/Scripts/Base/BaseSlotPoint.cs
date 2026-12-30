using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEngine;

public class BaseSlotPoint : MonoBehaviour
{
    [Header("Slot setup")]
    [SerializeField] private string slotId;
    [SerializeField] private BaseSlotType slotType = BaseSlotType.General;
    [SerializeField] private BaseSlotState startState = BaseSlotState.Empty;
    [SerializeField] private bool isPredefined;
    [SerializeField] private BuildingDefinitionSO startBuildingDefinition;
    [SerializeField] private NavMeshSurface globalSurface;

    [SerializeField] private CinemachineCamera slotViewCamera;

    [Header("Room")]
    [Tooltip("Co mozna tu zbudowac, gdy miejsce jest puste. Pusta lista = nic.")]
    [SerializeField] private List<BuildingDefinitionSO> buildOptions = new();
    [Tooltip("Pokoj, ktory trzeba najpierw oczyscic. Moze byc pusty.")]
    [SerializeField] private RoomArea room;
    [Tooltip("Nazwa miejsca, ktore nie jest pokojem, np. caly dom.")]
    [SerializeField] private string placeName = "Empty slot";

    public IReadOnlyList<BuildingDefinitionSO> GetBuildOptions() => buildOptions;
    /// <summary>To, co gracz widzi w wyborze: bez budynkow, ktore maja wylaczone Can Be Built.</summary>
    public IReadOnlyList<BuildingDefinitionSO> GetAvailableBuildOptions() => buildOptions.Where(option => option.canBeBuilt).ToList();
    public bool HasBuildOptions => buildOptions.Count > 0;
    public RoomArea GetRoom() => room;
    public bool IsCluttered => room != null && !room.IsClear;

    public string GetPlaceName() => room != null ? room.DisplayName : placeName;

    /// <summary>Nazwa budynku, a gdy nic tu nie stoi, nazwa pokoju.</summary>
    public string GetDisplayName()
    {
        if (currentBuildingDefinition != null) return currentBuildingDefinition.displayName;
        return GetPlaceName();
    }

    public CinemachineCamera GetSlotViewCamera() => slotViewCamera;

    private GameObject spawnedBuilding;
    private BuildingDefinitionSO currentBuildingDefinition;
    private BuildingDefinitionSO levelBeforeUpgrade;

    public string GetSlotId() => slotId;
    public Transform GetTransform() => transform;
    public BuildingDefinitionSO GetStartBuildingDefinition() => startBuildingDefinition;

    public BaseSlotData CreateSlotData()
    {
        BaseBuildingType buildingType = BaseBuildingType.None;

        if (startBuildingDefinition != null)
        {
            buildingType = startBuildingDefinition.buildingType;
            currentBuildingDefinition = startBuildingDefinition;
        }

        return new BaseSlotData(
            slotId,
            slotType,
            startState,
            buildingType,
            isPredefined
        );
    }

    public BuildingDefinitionSO GetAttachBuildingDefinition()
    {
        return currentBuildingDefinition;
    }

    public void AttachBuildingDefinition(BuildingDefinitionSO buildingDefinitionSO)
    {
        currentBuildingDefinition = buildingDefinitionSO;
    }

    /// <summary>Od teraz stoi tu nastepny poziom. Poprzedni jest pamietany na wypadek przerwania budowy.</summary>
    public void StartUpgrade(BuildingDefinitionSO nextLevel)
    {
        levelBeforeUpgrade = currentBuildingDefinition;
        currentBuildingDefinition = nextLevel;
    }

    public void CancelUpgrade()
    {
        if (levelBeforeUpgrade == null) return;

        currentBuildingDefinition = levelBeforeUpgrade;
        levelBeforeUpgrade = null;
    }

    public BuildingDefinitionSO GetLevelBeforeUpgrade() => levelBeforeUpgrade;

    /// <summary>Budynek z zapisu gry. Widac go dopiero po SyncVisual.</summary>
    public void RestoreBuilding(BuildingDefinitionSO building, BuildingDefinitionSO previousLevel)
    {
        currentBuildingDefinition = building;
        levelBeforeUpgrade = previousLevel;
    }

    public void DettachBuildingDefinition()
    {
        currentBuildingDefinition = null;
    }

    public void SyncVisual(BaseSlotData baseSlotData)
    {
        if (baseSlotData == null)
        {
            ClearSpawnedBuilding();
            return;
        }

        switch (baseSlotData.SlotState)
        {
            case BaseSlotState.Empty:
                ClearSpawnedBuilding();
                break;

            case BaseSlotState.Ruined:
                SpawnRuinedBuilding();
                break;

            case BaseSlotState.UnderConstruction:
                SpawnBuildConstructionBuilding();
                break;

            case BaseSlotState.Active:
                SpawnFinalBuilding();
                break;
        }

        UpdateNavMesh();
    }

    public void SpawnBuildConstructionBuilding()
    {
        if (currentBuildingDefinition == null) return;
        if (currentBuildingDefinition.buildConstructionPrefab == null) return;
        ClearSpawnedBuilding();

        spawnedBuilding = Instantiate(currentBuildingDefinition.buildConstructionPrefab, transform);
    }

    public void SpawnRepairConstructionBuilding()
    {
        if (currentBuildingDefinition == null) return;
        if (currentBuildingDefinition.repairConstructionPrefab == null) return;

        ClearSpawnedBuilding();
        spawnedBuilding = Instantiate(currentBuildingDefinition.repairConstructionPrefab, transform);
    }

    public void SpawnFinalBuilding()
    {
        if (currentBuildingDefinition == null) return;
        if (currentBuildingDefinition.finishedBuildingPrefab == null) return;
        ClearSpawnedBuilding();

        spawnedBuilding = Instantiate(currentBuildingDefinition.finishedBuildingPrefab, transform);
    }

    public void SpawnRuinedBuilding()
    {
        if (currentBuildingDefinition == null) return;
        if (currentBuildingDefinition.ruinedPrefab == null) return;

        ClearSpawnedBuilding();
        spawnedBuilding = Instantiate(currentBuildingDefinition.ruinedPrefab, transform);
    }

    public void ClearSpawnedBuilding()
    {
        if (spawnedBuilding == null) return;

        Destroy(spawnedBuilding);
        spawnedBuilding = null;

        UpdateNavMesh();
    }

    private void UpdateNavMesh()
    {
        StartCoroutine(UpdateNavMeshNextFrame());
    }

    private IEnumerator UpdateNavMeshNextFrame()
    {
        yield return null;

        // plot sam wycina sie z NavMesh (NavMeshObstacle), wiec nie potrzebuje tej powierzchni
        if (globalSurface != null && globalSurface.navMeshData != null)
            globalSurface.UpdateNavMesh(globalSurface.navMeshData);
    }

    public GameObject GetSpawnedBuilding() => spawnedBuilding;
}