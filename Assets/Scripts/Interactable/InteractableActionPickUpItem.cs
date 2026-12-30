using UnityEngine;

public class InteractableActionPickUpItem : MonoBehaviour, IInteractableAction, ISceneState
{
    [SerializeField] private int priority = 0;
    [SerializeField] private ItemDefinitionSO itemDefinitionSO;
    [SerializeField] private int amount = 1;
    [SerializeField] private string promt = "Pick up";
    [SerializeField] private bool destorySelfOnDepleted = false;

    private bool isDepleted = false;

    public int Priority => priority;
    public ItemDefinitionSO Item => itemDefinitionSO;
    public int Amount => amount;

    public bool IsDepleted => isDepleted;
    bool ISceneState.IsGone => isDepleted;

    [System.Serializable]
    private struct SavedState
    {
        public int amount;
        public Vector3 position;
        public Quaternion rotation;
    }

    // miejsce tez, bo czesc rzeczy lezy na start w losowym punkcie
    public string SaveState() =>
        JsonUtility.ToJson(new SavedState { amount = amount, position = transform.position, rotation = transform.rotation });

    public void LoadState(string state)
    {
        SavedState saved = JsonUtility.FromJson<SavedState>(state);
        amount = saved.amount;
        isDepleted = amount <= 0;
        transform.SetPositionAndRotation(saved.position, saved.rotation);
    }

    public bool CanExecute(Interactor interactor)
    {
        if (interactor == null) return false;
        if (itemDefinitionSO == null) return false;
        if (amount <= 0) return false;

        var inventory = interactor.Inventory;
        if (inventory == null) return false;

        return inventory.GetAddableAmount(itemDefinitionSO) > 0;
    }

    public bool Execute(Interactor interactor)
    {
        if (interactor == null) return false;
        if (itemDefinitionSO == null) return false;
        if (amount <= 0) return false;

        var inventory = interactor.Inventory;
        if (inventory == null) return false;

        bool isWeapon = itemDefinitionSO is WeaponItemSO;
        int tryAmount = isWeapon ? 1 : amount;
        int remaining = inventory.TryAddReturnRemaining(itemDefinitionSO, tryAmount);
        int added = tryAmount - remaining;

        if (added <= 0)
            return false;

        ItemNotifications.Notify(interactor.Character, itemDefinitionSO, added);

        // aktualizacja amount
        if (isWeapon)
            amount -= 1;
        else
            amount = remaining;

        if (amount <= 0)
        {
            isDepleted = true;

            // samo wylaczenie, bo zapis gry rozpoznaje skrypty po kolejnosci na obiekcie
            if (destorySelfOnDepleted) enabled = false;
        }
            

        return true;
    }

    public string GetExecutePrompt(Interactor interactor)
    {
        if (itemDefinitionSO == null) return string.Empty;

        if (amount > 1)
            return $"{promt} {itemDefinitionSO.displayName} ({amount})";

        return $"{promt} {itemDefinitionSO.displayName}";
    }
}