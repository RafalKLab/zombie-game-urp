using UnityEngine;

/// <summary>
/// E przy czlowieku z bazy: staje, patrzy na gracza i czeka, a gracz moze wymienic sie z nim rzeczami.
/// Sam puszcza go dalej, gdy lista i okno sa zamkniete.
/// </summary>
[RequireComponent(typeof(CharacterCore))]
[RequireComponent(typeof(CharacterAi))]
[RequireComponent(typeof(Interactable))]
public class InteractableActionTransferItems : MonoBehaviour, IInteractableActionListed
{
    [SerializeField] private int priority = 2;
    [SerializeField] private string executePrompt = "Transfer Items";
    [Tooltip("Tyle sekund po zamknieciu okna jeszcze stoi.")]
    [SerializeField] private float lingerTime = 0.8f;

    private CharacterCore core;
    private CharacterAi ai;
    private AiTarget aiTarget;
    private Interactable interactable;
    private Interactor partner;
    private float neededUntil;

    public int Priority => priority;
    public bool IsDepleted => false;

    private void Awake()
    {
        core = GetComponent<CharacterCore>();
        ai = GetComponent<CharacterAi>();
        aiTarget = GetComponent<AiTarget>();
        interactable = GetComponent<Interactable>();
    }

    private void Update()
    {
        if (!ai.IsWaiting) return;

        if (IsNeeded()) neededUntil = Time.time + lingerTime;
        else if (Time.time > neededUntil) ai.CommandEndWait();
    }

    private bool IsNeeded()
    {
        if (partner == null || partner.Character.IsDead) return false;

        PlayableCharacter player = ActiveCharacterManager.Instance.GetActivePlayableCharacter();
        if (player == null || player.gameObject != partner.gameObject) return false;

        return InventoryUI.TransferPerson == core
            || (partner.IsChoosing && ReferenceEquals(partner.GetCurrentInteractable(), interactable));
    }

    public string GetListPrompt(Interactor interactor) => $"Interact with {core.GetCharacterSO().characterName}";
    public string GetExecutePrompt(Interactor interactor) => executePrompt;

    public bool CanExecute(Interactor interactor)
    {
        return interactor != null && interactor.Character != null && interactor.Character != core
            && aiTarget.GetFaction() == Faction.Player
            && (ai.IsWaiting || ai.CanWait);
    }

    public void OnListOpened(Interactor interactor)
    {
        partner = interactor;
        neededUntil = Time.time + lingerTime;
        ai.CommandWait(interactor.Character);
    }

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor) || UiEventsManager.Instance == null) return false;

        OnListOpened(interactor);
        UiEventsManager.Instance.RequestTransfer(core);
        return true;
    }
}
