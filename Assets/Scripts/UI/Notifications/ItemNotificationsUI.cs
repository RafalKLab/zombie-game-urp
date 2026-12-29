using System.Collections.Generic;
using UnityEngine;

/// <summary>Lista powiadomien o przedmiotach aktywnej postaci. Najnowsze jest na dole.</summary>
public class ItemNotificationsUI : MonoBehaviour
{
    [SerializeField] private ItemNotificationEntryUI entryPrefab;
    [SerializeField] private int maxEntries = 5;
    [SerializeField] private float spacing = 10f;

    private readonly List<ItemNotificationEntryUI> entries = new();

    private void OnEnable()
    {
        ItemNotifications.OnNotify += Show;
        ItemNotifications.OnMessage += ShowMessage;
    }

    private void OnDisable()
    {
        ItemNotifications.OnNotify -= Show;
        ItemNotifications.OnMessage -= ShowMessage;
    }

    private void ShowMessage(CommunityMessage message)
    {
        ItemNotificationEntryUI entry = Instantiate(entryPrefab, transform);
        entry.InitMessage(message);
        AddEntry(entry);
    }

    private void Show(CharacterCore character, ItemDefinitionSO item, int amount, ItemNotificationType type)
    {
        PlayableCharacter active = ActiveCharacterManager.Instance != null
            ? ActiveCharacterManager.Instance.GetActivePlayableCharacter()
            : null;
        if (active == null || active.GetCharacterCore() != character) return;

        // ten sam przedmiot raz za razem: jeden pasek i rosnaca liczba
        ItemNotificationEntryUI entry = entries.Find(e => e.Item == item && e.Type == type && !e.IsFading);
        if (entry == null)
        {
            entry = Instantiate(entryPrefab, transform);
            entry.Init(item, type, 0f);
            entry.Add(amount, CountInBag(character.inventory, item));
            AddEntry(entry);
            return;
        }

        entry.Add(amount, CountInBag(character.inventory, item));
    }

    private void AddEntry(ItemNotificationEntryUI entry)
    {
        entries.Insert(0, entry);
        if (entries.Count > maxEntries) Remove(entries.Count - 1);
        UpdateEntries();
    }

    private void Update()
    {
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            if (entries[i].IsFinished) Remove(i);
        }

        UpdateEntries();
    }

    private void UpdateEntries()
    {
        float height = 0f;
        foreach (ItemNotificationEntryUI entry in entries)
        {
            entry.Animate(height);
            height += entry.Height + spacing;
        }
    }

    private void Remove(int index)
    {
        Destroy(entries[index].gameObject);
        entries.RemoveAt(index);
    }

    private static int CountInBag(Inventory inventory, ItemDefinitionSO item)
    {
        int total = 0;
        foreach (ItemStack stack in inventory.GetNormalSlots())
            if (stack != null && stack.definition == item) total += stack.amount;
        foreach (ItemStack stack in inventory.GetHugeSlots())
            if (stack != null && stack.definition == item) total += stack.amount;
        return total;
    }
}
