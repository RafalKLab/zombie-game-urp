using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jeden slot broni w HUD: biala ikonka, klawisz i amunicja. Bez broni znika.</summary>
public class HudWeaponSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI keyText;
    [Tooltip("Puste przy broni bialej.")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [Tooltip("Kreska pod bronia, ktora jest w rece.")]
    [SerializeField] private GameObject selectedMark;

    [Header("Visibility")]
    [SerializeField, Range(0f, 1f)] private float inHandAlpha = 1f;
    [SerializeField, Range(0f, 1f)] private float carriedAlpha = 0.7f;

    private int shownMagazine = -1;
    private int shownReserve = -1;

    public void SetKey(string key) => keyText.text = key;

    public void Show(WeaponItemSO weapon, bool inHand)
    {
        if (gameObject.activeSelf != (weapon != null)) gameObject.SetActive(weapon != null);
        if (weapon == null) return;

        Sprite sprite = weapon.UiIcon;
        if (icon.sprite != sprite) icon.sprite = sprite;

        group.alpha = inHand ? inHandAlpha : carriedAlpha;
        selectedMark.SetActive(inHand);
    }

    /// <summary>Na wiezy naboje sie nie koncza.</summary>
    public const int Unlimited = -1;

    public void ShowAmmo(int magazine, int reserve)
    {
        if (magazine == shownMagazine && reserve == shownReserve) return;

        shownMagazine = magazine;
        shownReserve = reserve;
        ammoText.text = $"{magazine} <size=75%><alpha=#A0>/ {(reserve == Unlimited ? "\u221E" : reserve.ToString())}</size>";
    }
}
