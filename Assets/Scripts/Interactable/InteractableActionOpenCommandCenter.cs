using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Stolik dowodzenia: pokazuje baze z gory i jej zasoby.
/// Zamyka sie klawiszem E, F albo Esc, postac przez caly czas stoi przy stoliku.
/// </summary>
public class InteractableActionOpenCommandCenter : MonoBehaviour, IInteractableAction
{
    [SerializeField] private int priority = 0;
    [SerializeField] private string executePrompt = "Command center";
    [SerializeField] private MainOverviewUI mainOverviewUI;

    private int openedFrame = -1;
    private bool openedHere;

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
        openedHere = true;
        openedFrame = Time.frameCount;
        return true;
    }

    public string GetExecutePrompt(Interactor interactor)
    {
        return executePrompt;
    }

    private void Update()
    {
        if (!openedHere) return;

        if (!mainOverviewUI.IsBaseViewOpen)
        {
            openedHere = false;
            return;
        }

        // to samo wcisniecie, ktore otworzylo widok, nie moze go od razu zamknac
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || Time.frameCount == openedFrame) return;

        if (keyboard.eKey.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame
            || keyboard.escapeKey.wasPressedThisFrame)
        {
            openedHere = false;
            mainOverviewUI.HideAll();
        }
    }
}
