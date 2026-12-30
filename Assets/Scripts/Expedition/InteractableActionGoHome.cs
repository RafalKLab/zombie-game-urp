using UnityEngine;

/// <summary>Koniec wyprawy: E przy drogowskazie i osoba wraca z tym, co niesie.</summary>
public class InteractableActionGoHome : MonoBehaviour, IInteractableAction
{
    [SerializeField] private int priority = 0;
    [SerializeField] private string executePrompt = "Go home";
    [SerializeField] private string homeName = "Home";
    [Tooltip("To miejsce na mapie. Stad wiadomo, ile trwa droga.")]
    [SerializeField] private MapLocationSO location;
    [Tooltip("Napad przy wyjsciu, gdy ktos niesie torby. Puste = bez napadu.")]
    [SerializeField] private RobberyScene robbery;

    public int Priority => priority;
    public bool IsDepleted => false;

    public bool CanExecute(Interactor interactor) =>
        interactor != null && interactor.TryGetComponent(out PlayableCharacter _) && !ExpeditionTravel.IsTravelling;

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor)) return false;

        PlayableCharacter traveller = interactor.GetComponent<PlayableCharacter>();
        if (robbery == null || !robbery.CanStart(traveller)) return GoHome(traveller, false);

        robbery.Play(traveller, () => GoHome(traveller, true));
        return true;
    }

    private bool GoHome(PlayableCharacter traveller, bool alreadyLeft) =>
        ExpeditionTravel.Go(traveller, GameSave.FirstScene, homeName, location.travelHours, alreadyLeft);

    public string GetExecutePrompt(Interactor interactor) => executePrompt;
}
