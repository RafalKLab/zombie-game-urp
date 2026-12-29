using UnityEngine;

/// <summary>Mapa okolicy na scianie. Zamyka sie sama (ExpeditionMapUI) klawiszem E, F albo Esc.</summary>
public class InteractableActionOpenExpeditionMap : MonoBehaviour, IInteractableAction
{
    [SerializeField] private int priority = 0;
    [SerializeField] private string executePrompt = "Map";
    [SerializeField] private MainOverviewUI mainOverviewUI;

    public int Priority => priority;
    public bool IsDepleted => false;

    public bool CanExecute(Interactor interactor) => mainOverviewUI != null && mainOverviewUI.IsGameplayUi;

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor)) return false;

        mainOverviewUI.ShowExpeditionMap();
        return true;
    }

    public string GetExecutePrompt(Interactor interactor) => executePrompt;
}
