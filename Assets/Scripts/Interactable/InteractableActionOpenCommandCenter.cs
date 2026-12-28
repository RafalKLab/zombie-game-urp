using UnityEngine;

/// <summary>
/// Stolik dowodzenia: pokazuje baze z gory i jej zasoby.
/// Zamyka sie klawiszem z akcji CloseBaseView (E, F, Esc), takze wtedy, gdy widok otworzono klawiszem B z dala od stolika.
/// </summary>
public class InteractableActionOpenCommandCenter : MonoBehaviour, IInteractableAction
{
    [SerializeField] private int priority = 0;
    [SerializeField] private string executePrompt = "Command center";
    [SerializeField] private MainOverviewUI mainOverviewUI;

    private int openedFrame = -1;

    public int Priority => priority;
    public bool IsDepleted => false;

    public bool CanExecute(Interactor interactor)
    {
        return mainOverviewUI != null && !mainOverviewUI.IsBaseViewOpen;
    }

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor)) return false;

        mainOverviewUI.ShowBaseView();
        openedFrame = Time.frameCount;
        return true;
    }

    public string GetExecutePrompt(Interactor interactor)
    {
        return executePrompt;
    }

    private void Update()
    {
        if (mainOverviewUI == null || !mainOverviewUI.IsBaseViewOpen) return;

        // to samo wcisniecie, ktore otworzylo widok, nie moze go od razu zamknac
        if (Time.frameCount == openedFrame) return;

        if (GameInput.Instance.CloseBaseViewPressed) mainOverviewUI.BackFromBaseView();
    }
}
