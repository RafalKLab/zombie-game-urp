using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Skad pasek misji bierze to, co pokazuje. W bazie MissionManager, na wyprawie ExpeditionMission.</summary>
public abstract class MissionSource : MonoBehaviour
{
    /// <summary>Trwajace misje, moze byc kilka naraz. Puste = nie ma teraz zadnej.</summary>
    public abstract IReadOnlyList<MissionStep> CurrentSteps { get; }

    /// <summary>Nazwa misji, ktora wlasnie sie skonczyla.</summary>
    public event Action<string> OnMissionCompleted;

    protected void RaiseMissionCompleted(string mission) => OnMissionCompleted?.Invoke(mission);
}
