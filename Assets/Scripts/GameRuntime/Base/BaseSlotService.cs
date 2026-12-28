public class BaseSlotService
{
    public bool CanBuildOnSlot(BaseSlotData baseSlotData)
    {
        if (baseSlotData == null) return false;
        return baseSlotData.SlotState == BaseSlotState.Empty;
    }

    public bool CanRepairSlot(BaseSlotData baseSlotData)
    {
        if (baseSlotData == null) return false;
        return baseSlotData.SlotState == BaseSlotState.Ruined;
    }

    public bool CanDemolishSlot(BaseSlotData baseSlotData)
    {
        if (baseSlotData == null) return false;
        if (baseSlotData.IsPredefined) return false;

        return baseSlotData.SlotState == BaseSlotState.Active;
    }

    public bool TryStartBuild(BaseSlotData baseSlotData, BaseBuildingType buildingType, float buildTime, int requiredPoints = 0)
    {
        if (!CanBuildOnSlot(baseSlotData)) return false;

        baseSlotData.SetBuildingType(buildingType);
        baseSlotData.StartConstruction(buildTime, requiredPoints);
        return true;
    }

    public bool TryStartUpgrade(BaseSlotData baseSlotData, float buildTime, int requiredPoints = 0)
    {
        if (baseSlotData == null || baseSlotData.SlotState != BaseSlotState.Active) return false;

        baseSlotData.StartConstruction(buildTime, requiredPoints);
        return true;
    }

    public bool TryStartRepair(BaseSlotData baseSlotData, float repairTime, int requiredPoints = 0)
    {
        if (!CanRepairSlot(baseSlotData)) return false;

        baseSlotData.StartConstruction(repairTime, requiredPoints);
        return true;
    }

    public bool TryCancelConstruction(BaseSlotData baseSlotData)
    {
        if (baseSlotData == null) return false;
        if (baseSlotData.SlotState != BaseSlotState.UnderConstruction) return false;

        baseSlotData.CancelConstruction();
        return true;
    }

    public bool TryFinishConstruction(BaseSlotData baseSlotData)
    {
        if (baseSlotData == null) return false;
        if (!baseSlotData.IsConstructionFinished()) return false;

        baseSlotData.FinishConstruction();
        return true;
    }

    public bool TryDemolish(BaseSlotData baseSlotData)
    {
        if (!CanDemolishSlot(baseSlotData)) return false;

        baseSlotData.SetBuildingType(BaseBuildingType.None);
        baseSlotData.SetSlotState(BaseSlotState.Empty);
        return true;
    }
}