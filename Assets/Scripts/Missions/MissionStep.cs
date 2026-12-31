using System.Collections.Generic;
using System.Linq;

/// <summary>Jedna misja. Konczy sie, gdy wszystkie jej punkty sa zrobione.</summary>
public class MissionStep
{
    public string Mission { get; }
    public string Hint { get; }
    public IReadOnlyList<MissionObjective> Objectives { get; }
    /// <summary>Tylko te budynki wolno w tym etapie budowac i naprawiac. Null = wszystkie.</summary>
    public IReadOnlyList<BaseBuildingType> AllowedBuildings { get; set; }
    /// <summary>Zaliczona i ogloszona. Zostaje taka, nawet gdy licznik potem spadnie.</summary>
    public bool IsFinished { get; set; }
    public bool IsDone => Objectives.All(objective => objective.State.IsDone);

    public MissionStep(string mission, string hint, params MissionObjective[] objectives)
    {
        Mission = mission;
        Hint = hint;
        Objectives = objectives;
    }

    public void Refresh()
    {
        foreach (MissionObjective objective in Objectives) objective.Refresh();
    }
}
