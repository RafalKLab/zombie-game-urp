using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Wszystko, co na poczatku lezy w scenie albo kryje sie w meblach do rozbicia.
/// Do bazy trafilo to, czego juz nie ma na ziemi, w meblach ani w plecakach, wiec zgubiony stos nie zablokuje misji.
/// </summary>
public class SceneMaterials
{
    private readonly List<InteractableActionPickUpItem> piles = new();
    private readonly List<InteractableActionDemolish> furniture = new();
    private readonly Dictionary<ResourceTypeSO, int> totals = new();

    public int FurnitureTotal => furniture.Count;
    public int FurnitureBroken => furniture.Count(item => item == null || item.IsBroken);

    /// <summary>Wolac w Awake: wczytanie gry usuwa zebrane rzeczy dopiero pozniej.</summary>
    public SceneMaterials()
    {
        piles.AddRange(Object.FindObjectsByType<InteractableActionPickUpItem>(FindObjectsSortMode.None).Where(pile => pile.Item is ResourceItemSO));
        furniture.AddRange(Object.FindObjectsByType<InteractableActionDemolish>(FindObjectsSortMode.None));

        foreach (InteractableActionPickUpItem pile in piles) AddTotal(pile.Item, pile.Amount);
        foreach (InteractableActionDemolish item in furniture) AddTotal(item.RewardItem, item.RewardAmount);
    }

    public int GetTotal(ResourceTypeSO type) => totals.GetValueOrDefault(type);

    /// <summary>Ile nosza teraz ludzie z osady.</summary>
    public int GetCarried(ResourceTypeSO type)
    {
        if (CommunityManager.Instance == null) return 0;

        int carried = 0;
        foreach (PlayableCharacter person in CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values)
        {
            if (person == null || person.GetCharacterCore().IsDead) continue;

            Inventory inventory = person.GetCharacterCore().inventory;
            carried += CountStacks(inventory.GetNormalSlots(), type) + CountStacks(inventory.GetHugeSlots(), type);
        }
        return carried;
    }

    /// <summary>Ile jeszcze lezy na ziemi albo siedzi w meblach.</summary>
    public int GetLeftInScene(ResourceTypeSO type)
    {
        int left = 0;
        foreach (InteractableActionPickUpItem pile in piles)
            if (pile != null && !pile.IsDepleted) left += CountUnits(pile.Item, pile.Amount, type);

        foreach (InteractableActionDemolish item in furniture)
            if (item != null && !item.IsBroken) left += CountUnits(item.RewardItem, item.RewardAmount, type);

        foreach (DroppedItemStack dropped in Object.FindObjectsByType<DroppedItemStack>(FindObjectsSortMode.None))
        {
            InteractableActionPickUpStack pickUp = dropped.PickUp;
            if (pickUp != null && !pickUp.IsDepleted && pickUp.Stack != null) left += CountUnits(pickUp.Stack.definition, pickUp.Stack.amount, type);
        }
        return left;
    }

    private void AddTotal(ItemDefinitionSO item, int amount)
    {
        if (item is ResourceItemSO resource) totals[resource.resourceType] = GetTotal(resource.resourceType) + amount * resource.resourceUnits;
    }

    private static int CountStacks(IReadOnlyList<ItemStack> stacks, ResourceTypeSO type) =>
        stacks.Sum(stack => stack == null ? 0 : CountUnits(stack.definition, stack.amount, type));

    private static int CountUnits(ItemDefinitionSO item, int amount, ResourceTypeSO type) =>
        item is ResourceItemSO resource && resource.resourceType == type ? amount * resource.resourceUnits : 0;
}
