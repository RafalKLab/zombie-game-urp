public class BaseSlotData
{
    public string SlotId { get; private set; }
    public BaseSlotType SlotType { get; private set; }
    public BaseSlotState SlotState { get; private set; }
    public BaseBuildingType BuildingType { get; private set; }
    public bool IsPredefined { get; private set; }

    public float BuildRemainingTime { get; private set; }
    // budowa na punkty: 0 = bez punktow, na czas
    public int RequiredPoints { get; private set; }
    public int BuildPoints { get; private set; }
    public bool UsesBuildPoints => RequiredPoints > 0;

    public BaseSlotState StateBeforeConstruction { get; private set; }

    public BaseSlotData(
        string slotId,
        BaseSlotType slotType,
        BaseSlotState slotState,
        BaseBuildingType buildingType,
        bool isPredefined)
    {
        SlotId = slotId;
        SlotType = slotType;
        SlotState = slotState;
        BuildingType = buildingType;
        IsPredefined = isPredefined;
        BuildRemainingTime = 0f;
    }

    public void SetSlotState(BaseSlotState newState)
    {
        SlotState = newState;
    }

    public void SetBuildingType(BaseBuildingType newBuildingType)
    {
        BuildingType = newBuildingType;
    }

    public void StartConstruction(float buildTime, int requiredPoints = 0)
    {
        StateBeforeConstruction = SlotState;
        SlotState = BaseSlotState.UnderConstruction;
        BuildRemainingTime = buildTime;
        RequiredPoints = requiredPoints;
        BuildPoints = 0;
    }

    public void CancelConstruction()
    {
        SlotState = StateBeforeConstruction;
        BuildRemainingTime = 0f;
    }

    public void TickConstruction(float deltaTime)
    {
        if (SlotState != BaseSlotState.UnderConstruction) return;
        if (UsesBuildPoints) return;

        BuildRemainingTime -= deltaTime;
        if (BuildRemainingTime < 0f)
        {
            BuildRemainingTime = 0f;
        }
    }

    public bool IsConstructionFinished()
    {
        if (SlotState != BaseSlotState.UnderConstruction) return false;
        return UsesBuildPoints ? BuildPoints >= RequiredPoints : BuildRemainingTime <= 0f;
    }

    public void AddBuildPoints(int points)
    {
        if (SlotState != BaseSlotState.UnderConstruction || points <= 0) return;

        BuildPoints += points;
        if (BuildPoints > RequiredPoints) BuildPoints = RequiredPoints;
    }

    /// <summary>Stan z zapisu gry.</summary>
    public void Restore(BaseSlotState state, BaseSlotState stateBeforeConstruction, BaseBuildingType buildingType,
        float buildRemainingTime, int requiredPoints, int buildPoints)
    {
        SlotState = state;
        StateBeforeConstruction = stateBeforeConstruction;
        BuildingType = buildingType;
        BuildRemainingTime = buildRemainingTime;
        RequiredPoints = requiredPoints;
        BuildPoints = buildPoints;
    }

    public void FinishConstruction()
    {
        SlotState = BaseSlotState.Active;
        BuildRemainingTime = 0f;
    }
}