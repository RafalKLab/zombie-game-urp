using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static CharacterWeaponHandler;

public class InventoryUI : MonoBehaviour
{
    [Header("Player inventory")]
    [SerializeField] private Transform inventoryBlock;
    [SerializeField] private Transform normalSlotContainer;
    [SerializeField] private Transform hugeSlotContainer;

    [Header("Base inventory")]
    [SerializeField] private Transform baseInventoryBlock;
    [SerializeField] private Transform baseNormalSlotContainer;
    [SerializeField] private Transform baseHugeSlotContainer;
    [Tooltip("Naglowek magazynu. Przy ciele jest w nim imie, a domek znika.")]
    [SerializeField] private TextMeshProUGUI baseInventoryTitle;
    [SerializeField] private GameObject baseInventoryIcon;
    [Tooltip("Zasoby bazy pod oknem magazynu. Widac je tylko przy budynku magazynu.")]
    [SerializeField] private GameObject baseResourcesBlock;
    [SerializeField] private TextMeshProUGUI baseResourcesText;

    [Header("Player equipped")]
    [SerializeField] private EquippedInventoryUI equippedInventoryUI;
    [SerializeField] private EquippedInventoryUI equippedMeleeInventoryUI;

    [Header("Druga osoba (Transfer Items)")]
    [Tooltip("Bez niego plecak drugiej osoby pokazuje sie jak magazyn, bez zalozonej broni.")]
    [SerializeField] private PersonPanel personPanel;

    [Header("Labels (moga byc puste)")]
    [SerializeField] private TextMeshProUGUI hugeSlotCountText;
    [SerializeField] private TextMeshProUGUI normalSlotCountText;

    [Header("Prefabs")]
    [SerializeField] private NormalSlotInventoryUI normalSlotPrefab;
    [SerializeField] private HugeSlotInventoryUI hugeSlotPrefab;
    [SerializeField] private InventoryItemTransferButton inventoryItemTransferButton;

    [Serializable]
    private class PersonPanel
    {
        public GameObject block;
        public TextMeshProUGUI nameText;
        public Transform normalSlotContainer;
        public Transform hugeSlotContainer;
        public EquippedInventoryUI equipped;
        public EquippedInventoryUI equippedMelee;
        public TextMeshProUGUI hugeSlotCountText;
        public TextMeshProUGUI normalSlotCountText;
    }

    private PlayableCharacter playableCharacter;
    private CharacterCore characterCore;
    private Inventory characterInventory;

    private List<HugeSlotInventoryUI> uiHugeSlotList = new();
    private List<NormalSlotInventoryUI> uiNormalSlotList = new();

    private List<HugeSlotInventoryUI> uiBaseHugeSlotList = new();
    private List<NormalSlotInventoryUI> uiBaseNormalSlotList = new();

    private readonly List<HugeSlotInventoryUI> uiPersonHugeSlotList = new();
    private readonly List<NormalSlotInventoryUI> uiPersonNormalSlotList = new();

    /// <summary>Osoba, z ktora gracz wlasnie wymienia sie rzeczami. Null, gdy okno jest zamkniete.</summary>
    public static CharacterCore TransferPerson { get; private set; }
    private CharacterAi transferPersonAi;

    public bool IsOpen => inventoryBlock.gameObject.activeSelf;

    private bool CanTransfer =>
        mainInventory != null &&
        secondaryInventory != null &&
        inventoryItemTransferButton != null;

    private Inventory mainInventory;
    private Inventory secondaryInventory;
    private Warehouse openWarehouse;

    private string defaultStorageTitle;

    private void Awake()
    {
        bool ok = true;
        if (baseInventoryTitle != null) defaultStorageTitle = baseInventoryTitle.text;

        if (inventoryBlock == null)
        {
            Debug.LogError($"{name} InventoryUI: missing reference: inventoryBlock", this);
            ok = false;
        }

        if (equippedInventoryUI == null)
        {
            Debug.LogError($"{name} InventoryUI: missing reference: equippedInventoryUI", this);
            ok = false;
        }

        if (equippedMeleeInventoryUI == null)
        {
            Debug.LogError($"{name} InventoryUI: missing reference: equippedMeleeInventoryUI", this);
            ok = false;
        }

        if (hugeSlotContainer == null)
        {
            Debug.LogError($"{name} InventoryUI: missing reference: hugeSlotContainer", this);
            ok = false;
        }

        if (hugeSlotPrefab == null)
        {
            Debug.LogError($"{name} InventoryUI: missing reference: hugeSlotPrefab", this);
            ok = false;
        }

        if (normalSlotContainer == null)
        {
            Debug.LogError($"{name} InventoryUI: missing reference: normalSlotContainer", this);
            ok = false;
        }

        if (normalSlotPrefab == null)
        {
            Debug.LogError($"{name} InventoryUI: missing reference: normalSlotPrefab", this);
            ok = false;
        }

        if (!ok)
        {
            enabled = false;
            return;
        }

        HideAll();
    }

    private void Start()
    {
        GameInput.Instance.OnInventoryOpen += GameInput_OnInventoryOpen;
        GameInput.Instance.OnInventoryClose += GameInput_OnInventoryClose;
        UiEventsManager.Instance.OnOpenStorageRequested += Instance_OnOpenStorageRequested;
        UiEventsManager.Instance.OnTransferRequested += OpenTransfer;
    }

    private void Update()
    {
        // odszedl (alarm, zombie obok) albo zginal
        if (TransferPerson is not null && (TransferPerson == null || !transferPersonAi.IsWaiting)) GameInput_OnInventoryClose();
    }

    private void OpenTransfer(CharacterCore person)
    {
        if (!UiEventsManager.Instance.IsGameplayUi() || !ActiveCharacterManager.Instance.HasActiveCharacter()) return;

        HideAll();
        TransferPerson = person;
        transferPersonAi = person.GetComponent<CharacterAi>();
        secondaryInventory = person.GetComponent<Inventory>();
        secondaryInventory.OnChanged += SecondaryInventory_OnChanged;

        GameInput_OnInventoryOpen();
        ShowPerson();
    }

    private void Instance_OnOpenStorageRequested(object sender, UiEventsManager.OnOpenStorageRequestedEventArgs e)
    {
        // we allow open stoarge alwasy with main invetory, this does
        // not suppoer openning storage where there is no active character

        if (secondaryInventory != null)
            secondaryInventory.OnChanged -= SecondaryInventory_OnChanged;
        
        secondaryInventory = e.inventory;

        if (secondaryInventory != null)
        {
            secondaryInventory.OnChanged -= SecondaryInventory_OnChanged;
            secondaryInventory.OnChanged += SecondaryInventory_OnChanged;
        }


        if (baseInventoryTitle != null) baseInventoryTitle.text = e.title ?? defaultStorageTitle;
        if (baseInventoryIcon != null) baseInventoryIcon.SetActive(e.title == null);
        openWarehouse = secondaryInventory != null ? secondaryInventory.GetComponent<Warehouse>() : null;
        GameInput_OnInventoryOpen();
        ShowSecondary(e.inventory);
    }

    private void GameInput_OnInventoryOpen()
    {
        // refactor maybe
        // open only when gameplay ui active
        if (UiEventsManager.Instance.IsGameplayUi() != true) return;

        playableCharacter = ActiveCharacterManager.Instance.GetActivePlayableCharacter();
        if (playableCharacter == null) return;

        characterCore = playableCharacter.GetCharacterCore();
        if (characterCore == null) return;

        characterInventory = playableCharacter.GetComponent<Inventory>();
        if (characterInventory == null) return;

        mainInventory = characterInventory;

        characterInventory.OnChanged -= CharacterInventory_OnChanged;
        characterInventory.OnChanged += CharacterInventory_OnChanged;

        // subscribe death
        characterCore.OnKilled -= CharacterCore_OnKilled;
        characterCore.OnKilled += CharacterCore_OnKilled;

        ShowMain();
    }

    private void GameInput_OnInventoryClose()
    {
        HideAll();

        // unsubscribe first
        if (characterInventory != null)
            characterInventory.OnChanged -= CharacterInventory_OnChanged;

        if (characterCore != null)
            characterCore.OnKilled -= CharacterCore_OnKilled;

        playableCharacter = null;
        characterCore = null;
        characterInventory = null;
    }

    private void OnDisable()
    {
        GameInput.Instance.OnInventoryOpen -= GameInput_OnInventoryOpen;
        GameInput.Instance.OnInventoryClose -= GameInput_OnInventoryClose;

        TransferPerson = null;

        // safety unsubs
        if (characterInventory != null)
            characterInventory.OnChanged -= CharacterInventory_OnChanged;

        if (characterCore != null)
            characterCore.OnKilled -= CharacterCore_OnKilled;
    }

    private void CharacterInventory_OnChanged()
    {
        if (inventoryBlock == null) return;
        if (!inventoryBlock.gameObject.activeSelf) return;

        if (characterCore == null || characterInventory == null)
        {
            HideAll();
            return;
        }

        ShowMain();
    }

    private void SecondaryInventory_OnChanged()
    {
        if (TransferPerson != null)
        {
            ShowPerson();
            return;
        }

        if (baseInventoryBlock == null) return;
        if (!baseInventoryBlock.gameObject.activeSelf) return;

        if (secondaryInventory == null || mainInventory == null)
        {
            HideAll();
            return;
        }

        ShowSecondary(secondaryInventory);
    }

    private void CharacterCore_OnKilled(object sender, System.EventArgs e)
    {
        GameInput_OnInventoryClose();
    }

    public void ShowMain()
    {
        ShowEquipped(equippedInventoryUI, characterCore, secondaryInventory, false);
        ShowEquipped(equippedMeleeInventoryUI, characterCore, secondaryInventory, true);

        UpdateSlots(
            characterInventory.GetHugeSlots(),
            uiHugeSlotList,
            () => Instantiate(hugeSlotPrefab, hugeSlotContainer),
            // przy otwartym magazynie klikniecie przenosi, wiec menu akcji nie jest potrzebne
            (ui, stack) => ui.Init(stack, characterCore, !CanTransfer),
            mainInventory,
            secondaryInventory,
            true
        );

        UpdateSlots(
            characterInventory.GetNormalSlots(),
            uiNormalSlotList,
            () => Instantiate(normalSlotPrefab, normalSlotContainer),
            (ui, stack) => ui.Init(stack, characterCore, !CanTransfer),
            mainInventory,
            secondaryInventory,
            true
        );

        ShowCount(hugeSlotCountText, characterInventory.GetHugeSlots());
        ShowCount(normalSlotCountText, characterInventory.GetNormalSlots());

        inventoryBlock.gameObject.SetActive(true);
    }

    /// <summary>Drugi plecak: tak samo jak u gracza, z zalozona bronia i pustymi miejscami.</summary>
    private void ShowPerson()
    {
        if (personPanel.block == null)
        {
            ShowSecondary(secondaryInventory);
            return;
        }

        personPanel.nameText.text = TransferPerson.GetCharacterSO().characterName;
        ShowEquipped(personPanel.equipped, TransferPerson, mainInventory, false);
        ShowEquipped(personPanel.equippedMelee, TransferPerson, mainInventory, true);

        UpdateSlots(
            secondaryInventory.GetHugeSlots(),
            uiPersonHugeSlotList,
            () => Instantiate(hugeSlotPrefab, personPanel.hugeSlotContainer),
            (ui, stack) => ui.Init(stack, TransferPerson, false),
            secondaryInventory,
            mainInventory,
            true
        );

        UpdateSlots(
            secondaryInventory.GetNormalSlots(),
            uiPersonNormalSlotList,
            () => Instantiate(normalSlotPrefab, personPanel.normalSlotContainer),
            (ui, stack) => ui.Init(stack, TransferPerson, false),
            secondaryInventory,
            mainInventory,
            true
        );

        ShowCount(personPanel.hugeSlotCountText, secondaryInventory.GetHugeSlots());
        ShowCount(personPanel.normalSlotCountText, secondaryInventory.GetNormalSlots());

        personPanel.block.SetActive(true);
    }

    /// <summary>Zalozona bron. Z drugim plecakiem albo magazynem klikniecie ja tam oddaje, a bez niego mozna ja wyrzucic.</summary>
    private void ShowEquipped(EquippedInventoryUI ui, CharacterCore owner, Inventory receiver, bool melee)
    {
        WeaponItemSO item = melee ? owner.GetMeleeWeaponItemSO() : owner.GetWeaponItemSO();
        ui.Init(item, melee ? new AmmoInfo() : owner.GetAmmoInfo(), receiver == null ? () => DropEquipped(melee) : null);

        InventoryItemTransferButton giveButton = ui.GetComponentInChildren<InventoryItemTransferButton>(true);
        bool canGive = receiver != null && item != null;
        if (canGive)
        {
            if (giveButton == null) giveButton = Instantiate(inventoryItemTransferButton, ui.transform);
            giveButton.Init(() =>
            {
                if (!owner.TryGiveEquipped(melee, receiver)) return;
                ShowMain();
                if (TransferPerson != null) ShowPerson();
            });
        }
        if (giveButton != null) giveButton.gameObject.SetActive(canGive);
    }

    private void DropEquipped(bool melee)
    {
        if (characterCore != null && characterCore.TryDropEquipped(melee)) ShowMain();
    }

    private static void ShowCount(TextMeshProUGUI label, IReadOnlyList<ItemStack> slots)
    {
        if (label == null) return;

        int used = 0;
        foreach (ItemStack stack in slots)
            if (stack != null) used++;
        label.text = $"{used} / {slots.Count}";
    }

    private void Transfer(ItemStack stack, Inventory from, Inventory to)
    {
        if (stack == null || stack.definition == null) return;

        if (!to.TryGetComponent(out CharacterCore person))
        {
            from.MoveStack(stack, to);
            return;
        }

        // bron mogla trafic do reki, a wtedy plecak sie nie zmienil
        if (!person.TryTakeFrom(from, stack)) return;
        ShowMain();
        if (TransferPerson != null) ShowPerson();
    }

    public void ShowSecondary(Inventory inventory)
    {
        UpdateSlots(
            inventory.GetHugeSlots(),
            uiBaseHugeSlotList,
            () => Instantiate(hugeSlotPrefab, baseHugeSlotContainer),
            (ui, stack) => ui.Init(stack, characterCore, false),
            secondaryInventory,
            mainInventory,
            false
        );

        UpdateSlots(
            inventory.GetNormalSlots(),
            uiBaseNormalSlotList,
            () => Instantiate(normalSlotPrefab, baseNormalSlotContainer),
            (ui, stack) => ui.Init(stack, characterCore, false),
            secondaryInventory,
            mainInventory,
            false
        );

        ShowBaseResources();
        baseInventoryBlock.gameObject.SetActive(true);
    }

    private void ShowBaseResources()
    {
        if (baseResourcesBlock == null) return;

        baseResourcesBlock.SetActive(openWarehouse != null);
        if (openWarehouse != null) baseResourcesText.text = openWarehouse.GetResourcesLabel();
    }

    // always hide main and secondary invenotry windows
    public void HideAll()
    {
        if (secondaryInventory != null)
            secondaryInventory.OnChanged -= SecondaryInventory_OnChanged;

        mainInventory = null;
        secondaryInventory = null;
        openWarehouse = null;
        TransferPerson = null;
        transferPersonAi = null;
        if (personPanel.block != null) personPanel.block.SetActive(false);

        inventoryBlock.gameObject.SetActive(false);
        baseInventoryBlock.gameObject.SetActive(false);
    }

    private void UpdateSlots<TUI>(
    IReadOnlyList<ItemStack> inventorySlots,
    List<TUI> uiSlots,
    System.Func<TUI> createUI,
    System.Action<TUI, ItemStack> bindData,
    Inventory fromInventory,
    Inventory toInventory,
    bool includeEmptySlots
) where TUI : MonoBehaviour
    {
        int uiIndex = 0;

        for (int i = 0; i < inventorySlots.Count; i++)
        {
            ItemStack itemStack = inventorySlots[i];

            if (!includeEmptySlots && itemStack == null)
                continue;

            if (uiIndex >= uiSlots.Count || uiSlots[uiIndex] == null)
            {
                TUI uiBlock = createUI();
                if (uiIndex < uiSlots.Count) uiSlots[uiIndex] = uiBlock;
                else uiSlots.Add(uiBlock);
            }

            // Bind visuals
            bindData(uiSlots[uiIndex], itemStack);
            uiSlots[uiIndex].gameObject.SetActive(true);

            InventoryItemTransferButton transferBtn =
                uiSlots[uiIndex].GetComponentInChildren<InventoryItemTransferButton>(true);

            bool allowTransferHere =
                CanTransfer &&
                fromInventory != null &&
                toInventory != null;

            if (!allowTransferHere)
            {
                if (transferBtn != null)
                    transferBtn.gameObject.SetActive(false);
            }
            else
            {
                if (transferBtn == null)
                    transferBtn = Instantiate(inventoryItemTransferButton, uiSlots[uiIndex].transform);

                transferBtn.gameObject.SetActive(true);
                transferBtn.Init(() => Transfer(itemStack, fromInventory, toInventory));
            }

            uiIndex++;
        }

        for (int i = uiIndex; i < uiSlots.Count; i++)
        {
            if (uiSlots[i] == null) continue;

            uiSlots[i].gameObject.SetActive(false);

            var transferBtn = uiSlots[i].GetComponentInChildren<InventoryItemTransferButton>(true);
            if (transferBtn != null)
                transferBtn.gameObject.SetActive(false);
        }
    }
}
