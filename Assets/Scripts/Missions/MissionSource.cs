using System;
using UnityEngine;

/// <summary>Skad pasek misji bierze to, co pokazuje. W bazie MissionManager, na wyprawie ExpeditionMission.</summary>
public abstract class MissionSource : MonoBehaviour
{
    /// <summary>Null = nie ma teraz zadnej misji.</summary>
    public abstract MissionStep CurrentStep { get; }

    /// <summary>Nazwa misji, ktorej ostatni etap wlasnie sie skonczyl.</summary>
    public event Action<string> OnMissionCompleted;

    protected void RaiseMissionCompleted(string mission) => OnMissionCompleted?.Invoke(mission);
}
