using UnityEngine;

public enum ItemCategory
{
    Resource,
    Weapon,
    WeaponAmmo,
    Trade,
    Misc
}

public class ItemDefinitionSO : ScriptableObject
{
    [Header("Identity")]
    public string id;
    public string displayName;
    [TextArea] public string description;

    [Header("Visual")]
    public Sprite icon;
    [Tooltip("Biala ikonka do HUD, ekwipunku i powiadomien. Puste = zwykla ikona.")]
    public Sprite hudIcon;

    /// <summary>Ikonka do interfejsu: biala, a gdy jej nie ma, zwykla.</summary>
    public Sprite UiIcon => hudIcon != null ? hudIcon : icon;

    [Tooltip("Model po wyrzuceniu na ziemie (Drop). Puste = zwykla paczka. Bron ma swoj model.")]
    public Transform dropPrefab;

    [Header("Stacking")]
    public bool stackable = true;
    public int maxStack = 10;

    [Header("Category")]
    public ItemCategory category;

    [Header("Inventory")]
    public InventorySlotType requiredSlot = InventorySlotType.Normal;

    [Header("Actions")]
    public ItemActionSO[] actions;
}