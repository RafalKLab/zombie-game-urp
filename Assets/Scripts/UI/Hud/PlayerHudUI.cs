using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// HUD w czasie gry: po lewej kondycja i zycie, po prawej bronie z klawiszami i skroty (baza, ekwipunek, postacie).
/// Tylko pokazuje stan, niczym nie steruje.
/// </summary>
public class PlayerHudUI : MonoBehaviour
{
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [Tooltip("Wszystko, co znika, gdy nie ma postaci albo otwarte jest menu.")]
    [SerializeField] private GameObject content;

    [Header("Bars")]
    [SerializeField] private Image staminaFill;
    [SerializeField] private Image healthFill;
    [Tooltip("Jasny slad po obrazeniach, dogania pasek zycia.")]
    [SerializeField] private Image healthTrail;
    [Tooltip("Czesc paska zabrana przez glod, od prawej strony. Moze byc puste.")]
    [SerializeField] private Image healthLost;
    [SerializeField] private Image staminaLost;
    [SerializeField] private float trailSpeed = 0.5f;
    [SerializeField] private Color staminaColor = new Color(0.90f, 0.88f, 0.80f);
    [SerializeField] private Color staminaLowColor = new Color(0.86f, 0.52f, 0.18f);
    [SerializeField, Range(0f, 1f)] private float staminaLow = 0.15f;

    [Header("Fatigue")]
    [Tooltip("Ikonka przy pasku kondycji, widoczna od progu Tired.")]
    [SerializeField] private Image fatigueIcon;
    [Tooltip("Kolor czesci paska zabranej przez zmeczenie. Przy glodzie zostaje kolor z prefabu.")]
    [SerializeField] private Color fatigueLostColor = new Color(0.33f, 0.40f, 0.52f, 0.9f);
    [Tooltip("Ciemniejsze brzegi ekranu u padnietego.")]
    [SerializeField] private Volume darkEdges;
    [SerializeField, Min(0.01f)] private float darkEdgesSpeed = 0.5f;

    [Header("Weapons")]
    [SerializeField] private HudWeaponSlotUI pistolSlot;
    [SerializeField] private HudWeaponSlotUI rifleSlot;
    [SerializeField] private HudWeaponSlotUI meleeSlot;
    [Tooltip("Kreska miedzy bronia a skrotami, znika razem z bronia.")]
    [SerializeField] private GameObject separator;

    [Header("Shortcuts")]
    [SerializeField] private GameObject baseShortcut;
    [SerializeField] private TextMeshProUGUI baseKey;
    [SerializeField] private TextMeshProUGUI inventoryKey;
    [SerializeField] private GameObject charactersShortcut;
    [SerializeField] private TextMeshProUGUI charactersKey;

    [Header("Stealth")]
    [Tooltip("Podpowiedz, gdy mozna zabic po cichu.")]
    [SerializeField] private GameObject stealthPrompt;
    [SerializeField] private TextMeshProUGUI stealthKey;

    private CharacterCore core;
    private CharacterStamina stamina;
    private Health health;
    private CharacterFatigue fatigue;
    private Color hungerLostColor;

    private void Start()
    {
        // napisy biora sie z ustawien klawiszy, wiec zmienia sie razem z nimi
        GameInput input = GameInput.Instance;
        pistolSlot.SetKey(KeyName(input.Character.Pistol));
        rifleSlot.SetKey(KeyName(input.Character.Rifle));
        meleeSlot.SetKey(KeyName(input.Character.Melee));
        if (stealthKey != null) stealthKey.text = KeyName(input.Character.Attack);
        baseKey.text = KeyName(input.BaseViewAction);
        inventoryKey.text = KeyName(input.InventoryAction);
        charactersKey.text = KeyName(input.CharactersAction);

        baseShortcut.SetActive(mainOverviewUI.BaseViewEnabled);
        charactersShortcut.SetActive(mainOverviewUI.CharacterMenuEnabled);
        content.SetActive(false);
        hungerLostColor = staminaLost.color;
    }

    /// <summary>Najkrotsza nazwa klawisza, np. "N" zamiast "Tab", gdy dziala jedno i drugie.</summary>
    private static string KeyName(InputAction action)
    {
        string best = "";
        for (int i = 0; i < action.bindings.Count; i++)
        {
            string label = action.GetBindingDisplayString(i);
            if (label.Length > 0 && (best.Length == 0 || label.Length < best.Length)) best = label;
        }
        return best;
    }

    private void LateUpdate()
    {
        PlayableCharacter active = ActiveCharacterManager.Instance != null
            ? ActiveCharacterManager.Instance.GetActivePlayableCharacter()
            : null;
        bool visible = active != null && mainOverviewUI.IsGameplayUi;
        if (content.activeSelf != visible) content.SetActive(visible);
        UpdateDarkEdges(visible);
        if (!visible) return;

        CharacterCore activeCore = active.GetCharacterCore();
        if (activeCore != core)
        {
            core = activeCore;
            stamina = core.GetComponent<CharacterStamina>();
            health = core.GetComponent<Health>();
            fatigue = core.GetComponent<CharacterFatigue>();
            healthTrail.fillAmount = health.CurrentHealth / health.FullMaxHealth;
        }

        UpdateBars();
        UpdateFatigue();
        UpdateWeapons();
        if (stealthPrompt != null && stealthPrompt.activeSelf != core.StealthKillReady) stealthPrompt.SetActive(core.StealthKillReady);
    }

    private void UpdateBars()
    {
        // paski licza sie od pelnego maksimum, wiec widac, ile zabral glod
        float healthLeft = health.CurrentHealth / health.FullMaxHealth;
        healthFill.fillAmount = healthLeft;
        if (healthLost != null) healthLost.fillAmount = 1f - health.MaxHealth / health.FullMaxHealth;
        if (staminaLost != null) staminaLost.fillAmount = stamina != null ? 1f - stamina.MaxPart : 0f;
        healthTrail.fillAmount = Mathf.Max(healthLeft, healthTrail.fillAmount - trailSpeed * Time.deltaTime);

        float left = stamina != null ? stamina.Normalized : 1f;
        staminaFill.fillAmount = left;
        staminaFill.color = left <= staminaLow ? staminaLowColor : staminaColor;
    }

    private void UpdateFatigue()
    {
        bool tired = fatigue != null && fatigue.Level != FatigueLevel.Rested;
        if (fatigueIcon.gameObject.activeSelf != tired) fatigueIcon.gameObject.SetActive(tired);
        if (tired) fatigueIcon.color = fatigue.Stage.color;
        staminaLost.color = stamina != null && stamina.IsLimitedByFatigue ? fatigueLostColor : hungerLostColor;
    }

    private void UpdateDarkEdges(bool visible)
    {
        float target = visible && fatigue != null ? fatigue.Stage.darkEdges : 0f;
        darkEdges.weight = visible ? Mathf.MoveTowards(darkEdges.weight, target, darkEdgesSpeed * Time.deltaTime) : 0f;
    }

    private void UpdateWeapons()
    {
        UpdateRanged(pistolSlot, WeaponType.Pistol);
        UpdateRanged(rifleSlot, WeaponType.Rifle);
        meleeSlot.Show(core.GetCarriedMelee(), core.IsMeleeInHand);

        bool anyWeapon = pistolSlot.gameObject.activeSelf || rifleSlot.gameObject.activeSelf || meleeSlot.gameObject.activeSelf;
        if (separator.activeSelf != anyWeapon) separator.SetActive(anyWeapon);
    }

    private void UpdateRanged(HudWeaponSlotUI slot, WeaponType type)
    {
        WeaponItemSO weapon = core.GetCarriedRanged(type, out int magazine);
        slot.Show(weapon, core.IsRangedInHand && core.HasRangedOfType(type));
        if (weapon != null) slot.ShowAmmo(magazine, core.HasUnlimitedAmmo ? HudWeaponSlotUI.Unlimited : core.inventory.GetTotalAmount(weapon.weaponTypeSO.requiredAmmoItemSO));
    }
}
