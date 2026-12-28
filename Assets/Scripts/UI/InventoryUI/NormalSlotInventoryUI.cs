using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NormalSlotInventoryUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Slot")]
    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemAmount;
    [Tooltip("Nazwa pod ikonka. Moze byc puste.")]
    [SerializeField] private TextMeshProUGUI itemName;
    [Tooltip("Obrot dlugiej ikonki broni, zeby wypelniala kwadratowy slot.")]
    [SerializeField] private float weaponIconAngle = 0f;

    [Tooltip("Podswietlenie slotu pod kursorem. Moze byc puste.")]
    [SerializeField] private GameObject hoverMark;

    [Header("Item actions")]
    [SerializeField] private Transform actionMenu;
    [SerializeField] private InventoryItemActionButtonUI actionButtonPrefab;

    private ItemStack itemStack;

    private readonly List<InventoryItemActionButtonUI> actionButtonPool = new();

    public void Init(ItemStack itemStack, CharacterCore characterCore, bool initItemActions = true)
    {
        if (itemImage == null) return;
        if (itemAmount == null) return;

        this.itemStack = itemStack;

        if (hoverMark != null) hoverMark.SetActive(false);

        // ukryj menu przy re-inicie
        if (actionMenu != null)
            actionMenu.gameObject.SetActive(false);

        // schowaj wszystkie buttony z puli
        for (int i = 0; i < actionButtonPool.Count; i++)
        {
            if (actionButtonPool[i] != null)
                actionButtonPool[i].gameObject.SetActive(false);
        }

        if (itemStack == null)
        {
            itemImage.gameObject.SetActive(false);
            itemAmount.gameObject.SetActive(false);
            if (itemName != null) itemName.gameObject.SetActive(false);
            return;
        }

        itemImage.gameObject.SetActive(true);
        itemAmount.gameObject.SetActive(true);
        itemImage.sprite = itemStack.definition.UiIcon;
        itemImage.transform.localRotation = Quaternion.Euler(0f, 0f, itemStack.definition is WeaponItemSO ? weaponIconAngle : 0f);
        // przy rzeczach, ktorych nie da sie skladac, liczba 1 nic nie mowi
        itemAmount.text = itemStack.definition.stackable ? itemStack.amount.ToString() : string.Empty;
        if (itemName != null)
        {
            itemName.gameObject.SetActive(true);
            itemName.text = itemStack.definition.displayName;
        }

        if (initItemActions)
        {
            int index = 0;
            foreach (var itemAction in itemStack.definition.actions)
            {
                InventoryItemActionButtonUI btn;

                if (index < actionButtonPool.Count && actionButtonPool[index] != null)
                {
                    btn = actionButtonPool[index];
                }
                else
                {
                    btn = Instantiate(actionButtonPrefab, actionMenu);
                    actionButtonPool.Add(btn);
                }

                btn.Init(itemAction, itemStack, characterCore);
                btn.gameObject.SetActive(true);

                index++;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemStack == null) return;

        if (hoverMark != null) hoverMark.SetActive(true);
        if (actionMenu != null)
            actionMenu.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverMark != null) hoverMark.SetActive(false);
        if (actionMenu != null)
            actionMenu.gameObject.SetActive(false);
    }
}