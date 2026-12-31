using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Przypomina na wyprawie, po co sie przyszlo. Sama misje prowadzi i konczy MissionManager w bazie.</summary>
public class ExpeditionMission : MissionSource
{
    [SerializeField] private string mission = MissionManager.LootStore;
    [SerializeField] private string hint = "Fill the backpack, then go home by the road";

    private MissionStep[] steps = Array.Empty<MissionStep>();

    public override IReadOnlyList<MissionStep> CurrentSteps => steps;

    private void Awake()
    {
        if (!GameSave.HasReturnedFrom(gameObject.scene.name)) steps = new[] { new MissionStep(mission, hint) };
    }
}
