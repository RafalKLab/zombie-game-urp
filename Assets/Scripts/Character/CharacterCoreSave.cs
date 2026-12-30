public partial class CharacterCore
{
    /// <summary>Wymienia zalozona bron na te z zapisu gry. Null = bez broni.</summary>
    public void RestoreWeapons(WeaponItemSO ranged, int rangedAmmo, WeaponItemSO melee)
    {
        characterWeaponHandler.TakeWeapon();
        characterMeleeWeaponHandler.TakeWeapon();
        weaponItemSO = null;
        meleeWeaponItemSO = null;

        if (ranged != null) TrySetWeapon(ranged, new WeaponRuntimeState(ranged, rangedAmmo));
        if (melee != null) TrySetWeapon(melee);

        OnWeaponChanged?.Invoke();
        OnAmmoChanged?.Invoke();
    }
}
