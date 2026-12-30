using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static CharacterWeaponHandler;

public class EquippedInventoryUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image weaponImage;
    [SerializeField] private TextMeshProUGUI weaponName;
    [SerializeField] private TextMeshProUGUI weaponAmmo;
    [Tooltip("Napis widoczny, gdy nie ma broni. Moze byc puste.")]
    [SerializeField] private GameObject emptyLabel;
    [Tooltip("Kreska pod zalozona bronia. Moze byc pusta.")]
    [SerializeField] private GameObject equippedMark;

    [Header("Drop button (moze byc pusty)")]
    [SerializeField] private GameObject hoverMark;
    [Tooltip("Przycisk wyrzucenia, widoczny po najechaniu myszka.")]
    [SerializeField] private InventoryItemActionButtonUI dropButton;

    private bool hasWeapon;
    private bool canDrop;

    public void Init(WeaponItemSO weaponItemSO, AmmoInfo ammoInfo, UnityAction onDrop)
    {
        hasWeapon = weaponItemSO != null;
        // bez onDrop broni nie da sie wyrzucic, np. gdy klikniecie oddaje ja drugiej osobie
        canDrop = onDrop != null;
        ShowHover(false);
        if (dropButton != null && canDrop) dropButton.Init("Drop", onDrop);

        if (weaponImage == null) return;
        if (weaponName == null) return;
        if (weaponAmmo == null) return;

        if (emptyLabel != null) emptyLabel.SetActive(weaponItemSO == null);
        if (equippedMark != null) equippedMark.SetActive(weaponItemSO != null);

        if (weaponItemSO == null)
        {
            weaponImage.gameObject.SetActive(false);
            weaponName.gameObject.SetActive(false);
            weaponAmmo.gameObject.SetActive(false);

            return;
        }

        weaponImage.gameObject.SetActive(true);
        weaponName.gameObject.SetActive(true);
        weaponAmmo.gameObject.SetActive(true);

        weaponImage.sprite = weaponItemSO.UiIcon;
        weaponName.text = weaponItemSO.displayName;

        if (weaponItemSO.useMelee)
        {
            weaponAmmo.gameObject.SetActive(false);
        } else
        {
            weaponAmmo.text = $"{ammoInfo.CurrentAmmo} / {ammoInfo.MagazineSize}";
        }
    }

    public void OnPointerEnter(PointerEventData eventData) => ShowHover(hasWeapon);
    public void OnPointerExit(PointerEventData eventData) => ShowHover(false);

    private void ShowHover(bool visible)
    {
        if (hoverMark != null) hoverMark.SetActive(visible);
        if (dropButton != null) dropButton.gameObject.SetActive(visible && canDrop);
    }
}
