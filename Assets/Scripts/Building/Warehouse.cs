using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Magazyn bazy. Bron i naboje leza w nim jako przedmioty, a surowce i torby od razu zamieniaja sie w zasoby bazy.
/// Pokazuje to, co jest w bazie: kazda bron osobno, a surowce jako StockPile.
/// Zawartosc zapisuje BaseManager razem z budynkiem.
/// </summary>
[RequireComponent(typeof(Inventory))]
public class Warehouse : MonoBehaviour
{
    [SerializeField] private Faction faction;
    [SerializeField] private StockPile[] piles;
    [Tooltip("Zasob, przy ktorym widac tez naboje odlozone jako przedmioty.")]
    [SerializeField] private ResourceTypeSO ammo;
    [Tooltip("Ile widocznej amunicji daje jeden odlozony stos nabojow.")]
    [SerializeField, Min(1)] private int ammoPerStack = 10;

    [Header("Weapons")]
    [Tooltip("Miejsca na dluga bron, stoi lufa do gory. X miejsca to kierunek od sciany.")]
    [SerializeField] private Transform[] longPlaces;
    [Tooltip("Miejsca na pistolety i bron biala. Czego nie widac, bo brakuje miejsc, to i tak jest w magazynie.")]
    [SerializeField] private Transform[] shortPlaces;
    [Tooltip("Bron palna dluzsza niz tyle metrow stoi na miejscach dla dlugiej.")]
    [SerializeField] private float longWeaponLength = 0.6f;

    private readonly Dictionary<Transform, (ItemStack stack, GameObject model)> shownWeapons = new();
    private Inventory inventory;
    private ResourceManager resources;
    private bool isDirty = true;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
        inventory.OnChanged += Inventory_OnChanged;
    }

    private void Start()
    {
        resources = FactionBaseRegistry.Instance.GetBaseManagerByFaction(faction).GetResourceManager();
        resources.OnResourceAmountsChanged += MarkDirty;
    }

    private void OnDestroy()
    {
        if (resources != null) resources.OnResourceAmountsChanged -= MarkDirty;
    }

    private void MarkDirty() => isDirty = true;

    private void Inventory_OnChanged()
    {
        isDirty = true;
        StoreResources();
    }

    private void StoreResources()
    {
        if (resources == null) return;

        ItemStack stack = AllStacks().FirstOrDefault(item => item.definition is ResourceItemSO);
        if (stack == null) return;

        var item = (ResourceItemSO)stack.definition;
        resources.AddResourceAmount(item.resourceType, stack.amount * item.resourceUnits);
        PlayableCharacter person = ActiveCharacterManager.Instance.GetActivePlayableCharacter();
        if (person != null) ItemNotifications.Notify(person.GetCharacterCore(), item, stack.amount, ItemNotificationType.StoredInBase);
        // zabranie znowu wola OnChanged, wiec nastepny surowiec idzie ta sama droga
        inventory.RemoveStack(stack);
    }

    private IEnumerable<ItemStack> AllStacks() =>
        inventory.GetHugeSlots().Concat(inventory.GetNormalSlots()).Where(stack => stack != null && stack.definition != null);

    /// <summary>Wszystkie zasoby bazy w jednej linii.</summary>
    public string GetResourcesLabel() =>
        string.Join("    ", resources.GetResourceAmounts().Select(entry => $"{entry.Key.displayName} <color=#E3B04A>{entry.Value}</color>"));

    private void LateUpdate()
    {
        if (!isDirty || resources == null) return;

        isDirty = false;
        foreach (StockPile pile in piles)
        {
            int amount = resources.GetResourceAmount(pile.Resource);
            if (pile.Resource == ammo) amount += ammoPerStack * AllStacks().Count(stack => stack.definition is WeaponAmmoItemSO);
            pile.Show(amount);
        }
        ShowWeapons();
    }

    private void ShowWeapons()
    {
        List<ItemStack> weapons = AllStacks().Where(stack => stack.definition is WeaponItemSO).ToList();

        // zabrana bron zwalnia miejsce, a reszta zostaje tam, gdzie wisiala
        foreach (Transform place in shownWeapons.Keys.ToList())
        {
            if (weapons.Remove(shownWeapons[place].stack)) continue;

            Destroy(shownWeapons[place].model);
            shownWeapons.Remove(place);
        }

        foreach (ItemStack stack in weapons) TryShowWeapon(stack);
    }

    private void TryShowWeapon(ItemStack stack)
    {
        var item = (WeaponItemSO)stack.definition;
        Component prefab = item.useMelee ? item.meleeWeaponTypeSO.prefab : item.weaponTypeSO.prefab;
        GameObject model = Instantiate(prefab, transform).gameObject;
        model.transform.localPosition = Vector3.zero;

        model.transform.rotation = Quaternion.identity;
        bool isLong = !item.useMelee && MeasureBounds(model).size.z > longWeaponLength;
        Transform place = (isLong ? longPlaces : shortPlaces).FirstOrDefault(free => !shownWeapons.ContainsKey(free));
        if (place == null)
        {
            Destroy(model);
            return;
        }

        // lufa celuje wzdluz Z, wiec dluga trzeba postawic
        Quaternion turn = isLong ? Quaternion.Euler(-90f, 0f, 0f) : Quaternion.identity;
        model.transform.rotation = turn;
        Bounds bounds = MeasureBounds(model);
        Vector3 anchor = isLong ? bounds.center - Vector3.up * bounds.extents.y : bounds.center;
        Vector3 offset = model.transform.position - anchor;

        model.transform.SetParent(place, false);
        model.transform.SetLocalPositionAndRotation(offset, turn);
        shownWeapons[place] = (stack, model);
    }

    private static Bounds MeasureBounds(GameObject model)
    {
        Renderer[] parts = model.GetComponentsInChildren<Renderer>();
        Bounds bounds = parts[0].bounds;
        foreach (Renderer part in parts) bounds.Encapsulate(part.bounds);
        return bounds;
    }
}
