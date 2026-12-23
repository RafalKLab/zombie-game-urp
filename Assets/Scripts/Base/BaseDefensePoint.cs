using UnityEngine;

public class BaseDefensePoint : MonoBehaviour
{
    [SerializeField] private Transform anchor;
    [SerializeField] private string positionName;

    private BaseDefenseController cachedBaseDefenseController;

    public Transform Anchor => anchor;
    public string PositionName => positionName;

    private void Start()
    {
        AddSelfToBaseDefenseController();
    }

    private void OnDestroy()
    {
        RemoveSelfFromBaseDefenseController();
    }

    private void AddSelfToBaseDefenseController()
    {
        BaseManager baseManager = FactionBaseRegistry.Instance.GetBaseManagerByFaction(Faction.Player);
        if (baseManager == null) return;

        cachedBaseDefenseController = baseManager.GetBaseDefenseController();
        if (cachedBaseDefenseController == null) return;

        cachedBaseDefenseController.RegisterDefencePoint(this);
    }

    private void RemoveSelfFromBaseDefenseController()
    {
        if (cachedBaseDefenseController == null) return;

        cachedBaseDefenseController.UnregisterDefencePoint(this);
    }
}