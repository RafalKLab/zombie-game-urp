using System;

public enum ItemNotificationType
{
    PickedUp,
    DroppedNoSpace,
    StoredInBase,
}

/// <summary>Zglasza, ze postac cos dostala albo oddala. Pokazuje to ItemNotificationsUI.</summary>
public static class ItemNotifications
{
    public static event Action<CharacterCore, ItemDefinitionSO, int, ItemNotificationType> OnNotify;

    public static void Notify(CharacterCore character, ItemDefinitionSO item, int amount,
        ItemNotificationType type = ItemNotificationType.PickedUp)
    {
        if (character == null || item == null || amount <= 0) return;
        OnNotify?.Invoke(character, item, amount, type);
    }
}
