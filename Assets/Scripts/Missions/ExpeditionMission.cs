using UnityEngine;

/// <summary>Przypomina na wyprawie, po co sie przyszlo. Sama misje prowadzi i konczy MissionManager w bazie.</summary>
public class ExpeditionMission : MissionSource
{
    [SerializeField] private string mission = MissionManager.LootStore;
    [SerializeField] private string hint = "Fill the backpack, then go home by the road";

    private MissionStep step;

    public override MissionStep CurrentStep => step;

    private void Awake()
    {
        if (!GameSave.HasReturnedFrom(gameObject.scene.name)) step = new MissionStep(mission, hint);
    }
}
