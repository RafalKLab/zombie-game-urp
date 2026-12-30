using System.Collections.Generic;

/// <summary>Zamienia ekwipunek na dane zapisu i z powrotem. Kazda rzecz wraca na swoje miejsce w plecaku.</summary>
public static class InventoryState
{
    public static InventoryData Capture(Inventory inventory) => new()
    {
        normal = CaptureSlots(inventory.GetNormalSlots()),
        huge = CaptureSlots(inventory.GetHugeSlots()),
    };

    public static void Restore(Inventory inventory, InventoryData data) =>
        inventory.Restore(RestoreSlots(data.normal), RestoreSlots(data.huge));

    public static StackData Capture(ItemStack stack) => new()
    {
        item = GameCatalogSO.IdOf(stack.definition),
        amount = stack.amount,
        magazineAmmo = stack.weaponRuntimeState?.CurrentMagazineAmmo ?? -1,
    };

    /// <summary>Null, gdy takiego przedmiotu juz nie ma w grze.</summary>
    public static ItemStack Restore(StackData data)
    {
        ItemDefinitionSO item = GameCatalogSO.Find<ItemDefinitionSO>(data.item);
        if (item == null || data.amount <= 0) return null;

        var stack = new ItemStack(item, data.amount);
        if (item is WeaponItemSO weapon && data.magazineAmmo >= 0) stack.weaponRuntimeState = new WeaponRuntimeState(weapon, data.magazineAmmo);
        return stack;
    }

    private static List<StackData> CaptureSlots(IReadOnlyList<ItemStack> slots)
    {
        var result = new List<StackData>();
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] == null || slots[i].definition == null) continue;

            StackData stack = Capture(slots[i]);
            stack.slot = i;
            result.Add(stack);
        }
        return result;
    }

    private static List<(int slot, ItemStack stack)> RestoreSlots(List<StackData> saved)
    {
        var result = new List<(int, ItemStack)>();
        foreach (StackData data in saved)
        {
            ItemStack stack = Restore(data);
            if (stack != null) result.Add((data.slot, stack));
        }
        return result;
    }
}
