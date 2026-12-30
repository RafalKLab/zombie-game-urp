using UnityEngine;

/// <summary>Drzwi albo bagaznik auta (HornCar): otwiera sie i pokazuje z bliska, co jest w srodku.</summary>
public class HornCarPart : MonoBehaviour, IInteractableAction
{
    [SerializeField] private int priority = 0;
    [SerializeField] private HornCar car;
    [SerializeField] private HornCar.Part part;
    [SerializeField] private HornCarUI closeUpUI;
    [SerializeField] private string openPrompt = "Open the door";
    [SerializeField] private string lookPrompt = "Look inside";

    public int Priority => priority;
    public bool IsDepleted => false;

    public bool CanExecute(Interactor interactor) => interactor != null && closeUpUI != null && !car.IsHornOn;

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor)) return false;

        car.Open(part);
        closeUpUI.Show(car, part, interactor);
        return true;
    }

    public string GetExecutePrompt(Interactor interactor) => car.IsOpen(part) ? lookPrompt : openPrompt;
}
