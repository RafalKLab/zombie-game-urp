using UnityEngine;

public class InteractableActionTakeWeapon : MonoBehaviour, IInteractableAction, ISceneState
{
    [SerializeField] private int priority = 0;
    [SerializeField] private WeaponItemSO weaponItemSO;
    [SerializeField] private int amount = 1;
    [SerializeField] private string executePrompt = "Take weapon";

    private bool isDepleted = false;

    public int Priority => priority;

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
        if (amount <= 0) return false;
        if (interactor == null) return false;
        if (interactor.Character == null) return false;
        if (weaponItemSO == null) return false;

        if (interactor.Character.HasWeapon())
        {
            var inv = interactor.Inventory;
            if (inv == null) return false;

            return inv.GetAddableAmount(weaponItemSO) > 0;
        }

        return true;
    }

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor)) return false;

        var character = interactor.Character;

        if (!character.HasWeapon())
        {
            bool equipped = character.TrySetWeapon(weaponItemSO);
            if (!equipped) return false;
        }
        else
        {
            var inv = interactor.Inventory;
            if (inv == null) return false;

            if (!inv.TryAdd(weaponItemSO, 1))
                return false;
        }

        ItemNotifications.Notify(character, weaponItemSO, 1);

        amount--;

        if (amount <= 0)
            isDepleted = true;

        return true;
    }

    public string GetExecutePrompt(Interactor interactor)
    {
        if (weaponItemSO == null) return executePrompt;
        return $"{executePrompt}";
    }
}