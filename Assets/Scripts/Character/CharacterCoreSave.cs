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

    /// <summary>Zalozona bron trafia do plecaka, a bez miejsca na ziemie obok.</summary>
    public void PutWeaponsInBackpack()
    {
        foreach (bool melee in new[] { false, true })
        {
            ItemStack weapon = TakeEquipped(melee);
            if (weapon != null && !inventory.InsertStack(weapon)) ItemDropHandler.Instance.PutInFront(weapon, transform);
        }
    }
}
