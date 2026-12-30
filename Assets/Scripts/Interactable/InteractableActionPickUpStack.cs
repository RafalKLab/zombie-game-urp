using UnityEngine;

public class InteractableActionPickUpStack : MonoBehaviour, IInteractableAction, ISceneState
{
    [SerializeField] private int priority = 0;
    [SerializeField] private string promt = "Pick up";

    [SerializeField]  private ItemStack itemStack;
    private int amount = 1;

    private bool isDepleted = false;

    public int Priority => priority;

    public bool IsDepleted => isDepleted;
    public ItemStack Stack => itemStack;
    bool ISceneState.IsGone => isDepleted;

    [System.Serializable]
    private struct SavedState
    {
        public Vector3 position;
        public Quaternion rotation;
    }

    // miejsce tez, bo czesc rzeczy lezy na start w losowym punkcie
    public string SaveState() =>
        JsonUtility.ToJson(new SavedState { position = transform.position, rotation = transform.rotation });

    public void LoadState(string state)
    {
        SavedState saved = JsonUtility.FromJson<SavedState>(state);
        transform.SetPositionAndRotation(saved.position, saved.rotation);
    }

    public bool CanExecute(Interactor interactor)
    {
        if (amount <= 0) return false;
        if (isDepleted) return false;
        if (itemStack == null) return false;
        if (interactor == null) return false;
        if (interactor.Inventory == null) return false;
        if (EquipsAtOnce(interactor)) return true;

        return interactor.Inventory.HasEmptySlotFor(itemStack);
    }

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor))
            return false;

        ItemDefinitionSO item = itemStack.definition;
        int itemAmount = itemStack.amount;

        bool success = TryApply(interactor);

        if (!success)
            return false;

        ItemNotifications.Notify(interactor.Character, item, itemAmount);

        amount--;
        isDepleted = true;
        return true;
    }

    private bool TryApply(Interactor interactor)
    {
        if (EquipsAtOnce(interactor))
        {
            return interactor.Character.TrySetWeapon(
                (WeaponItemSO)itemStack.definition,
                itemStack.weaponRuntimeState
            );
        }

        return interactor.Inventory.InsertStack(itemStack);
    }

    /// <summary>Bron na wolne miejsce (palna albo biala) zaklada sie od razu, bez plecaka.</summary>
    private bool EquipsAtOnce(Interactor interactor)
    {
        if (!(itemStack.definition is WeaponItemSO weapon) || interactor.Character == null) return false;

        return weapon.useMelee
            ? weapon.meleeWeaponTypeSO != null && !interactor.Character.HasMeleeWeapon()
            : weapon.weaponTypeSO != null && !interactor.Character.HasWeapon();
    }

    public string GetExecutePrompt(Interactor interactor)
    {
        if (itemStack == null)
            return promt;

        if (itemStack.definition is WeaponItemSO weaponItemSO)
        {
            if (weaponItemSO.useMelee)
            {
                return $"{promt} {weaponItemSO.displayName}";
            } else
            {
                int capacity = weaponItemSO.weaponTypeSO.magazineCapacity;
                int current = itemStack.weaponRuntimeState?.CurrentMagazineAmmo ?? capacity;
                return $"{promt} {weaponItemSO.displayName} ({current} / {capacity})";
            }
        }

        return $"{promt} {itemStack.definition.displayName} ({itemStack.amount})";
    }

    public void SetStack(ItemStack itemStack)
    {
        this.itemStack = itemStack;
    }
}
