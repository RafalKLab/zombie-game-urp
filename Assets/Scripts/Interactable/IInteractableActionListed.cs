/// <summary>
/// Akcja, ktora nawet sama jedna pokazuje sie na liscie, zamiast wykonac sie od razu pod E.
/// Np. najpierw zaczepia sie czlowieka, a dopiero potem wybiera, czego sie od niego chce.
/// </summary>
public interface IInteractableActionListed : IInteractableAction
{
    /// <summary>Podpowiedz przy E, zanim lista sie otworzy.</summary>
    string GetListPrompt(Interactor interactor);
    void OnListOpened(Interactor interactor);
}
