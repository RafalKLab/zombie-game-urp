using System;
using UnityEngine;

public enum ItemNotificationType
{
    PickedUp,
    DroppedNoSpace,
    StoredInBase,
}

public struct CommunityMessage
{
    public Sprite icon;
    public string title;
    public string detail;
    public string amount;
    public bool isBad;
}

/// <summary>Zglasza, ze postac cos dostala albo oddala. Pokazuje to ItemNotificationsUI.</summary>
public static class ItemNotifications
{
    public static event Action<CharacterCore, ItemDefinitionSO, int, ItemNotificationType> OnNotify;

    /// <summary>Wiadomosc dla calej spolecznosci, np. o jedzeniu. Pokazuje sie niezaleznie od tego, kim gramy.</summary>
    public static event Action<CommunityMessage> OnMessage;

    public static void Notify(CommunityMessage message) => OnMessage?.Invoke(message);

    public static void Notify(CharacterCore character, ItemDefinitionSO item, int amount,
        ItemNotificationType type = ItemNotificationType.PickedUp)
    {
        if (character == null || item == null || amount <= 0) return;
        OnNotify?.Invoke(character, item, amount, type);
    }
}
