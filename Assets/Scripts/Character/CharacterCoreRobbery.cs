using UnityEngine;

/// <summary>Czesc CharacterCore: strzal i smierc w scence napadu.</summary>
public partial class CharacterCore
{
    private const string HeadshotState = "Death Headshot";
    private const float HeadshotSpeed = 1.4f;

    private bool shotInHead;
    private int lyingPose;

    /// <summary>Lezy na plecach po strzale w glowe.</summary>
    public bool FellBack => shotInHead;

    /// <summary>Ma przy sobie pistolet, w rece albo w plecaku, i chocby jeden naboj do niego.</summary>
    public bool HasPistolWithRound()
    {
        WeaponItemSO pistol = GetCarriedRanged(WeaponType.Pistol, out int magazineAmmo);
        return pistol != null && (magazineAmmo > 0 || inventory.GetTotalAmount(pistol.weaponTypeSO.requiredAmmoItemSO) > 0);
    }

    /// <summary>Zaklada pistolet i w razie potrzeby laduje magazynek, bez animacji.</summary>
    public void EquipLoadedPistol()
    {
        if (!TryEquipRangedOfType(WeaponType.Pistol)) return;

        characterWeaponHandler.CancelReload();
        if (characterWeaponHandler.GetMagazineAmmo() <= 0) characterWeaponHandler.FillMagazine();
    }

    /// <summary>Strzal, ktory zawsze leci prosto w cel. Zwraca kierunek lotu pocisku. Obrazenia zadaje ten, kto wola.</summary>
    public Vector3 ShootAt(Vector3 point)
    {
        Weapon weapon = characterWeaponHandler.GetWeapon();
        Vector3 origin = weapon.GetMuzzle().position;
        weapon.PlayShot(new ShotResult { Origin = origin, EndPoint = point, DidHitSomething = true });
        weapon.PlayCooldown();
        characterWeaponHandler.UpdateAfterShot();
        return (point - origin).normalized;
    }

    /// <summary>Zabija postac, ktora od razu lezy dokladnie tak, jak przy zapisie.</summary>
    public void KillLying(int pose)
    {
        lyingPose = pose;
        health.TakeDamage(health.CurrentHealth + health.MaxHealth);
    }

    /// <summary>Pada na plecy. FallStart to moment animacji, w sekundach.</summary>
    public void KillByHeadshot(float fallStart)
    {
        this.fallStart = fallStart;
        shotInHead = true;
        health.TakeDamage(health.CurrentHealth + health.MaxHealth);
    }
}
