using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static CharacterWeaponHandler;

public class EquippedInventoryUI : MonoBehaviour
{
    [SerializeField] private Image weaponImage;
    [SerializeField] private TextMeshProUGUI weaponName;
    [SerializeField] private TextMeshProUGUI weaponAmmo;
    [Tooltip("Napis widoczny, gdy nie ma broni. Moze byc puste.")]
    [SerializeField] private GameObject emptyLabel;
    [Tooltip("Kreska pod zalozona bronia. Moze byc pusta.")]
    [SerializeField] private GameObject equippedMark;

    public void Init(WeaponItemSO weaponItemSO, AmmoInfo ammoInfo)
    {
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
}
