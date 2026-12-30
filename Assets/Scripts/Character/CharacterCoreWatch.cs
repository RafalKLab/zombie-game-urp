using UnityEngine;

/// <summary>Czesc CharacterCore: warta na wiezy. Reszta jest w CharacterGuard i WatchPost.</summary>
public partial class CharacterCore
{
    /// <summary>Idzie na warte, wartuje albo z niej schodzi.</summary>
    public bool IsOnWatch { get; set; }

    /// <summary>Siada, siedzi albo wstaje z krzesla.</summary>
    public bool IsSeated { get; set; }

    /// <summary>Przeladowanie nie bierze amunicji z ekwipunku.</summary>
    public bool HasUnlimitedAmmo
    {
        get => characterWeaponHandler.UnlimitedAmmo;
        set => characterWeaponHandler.UnlimitedAmmo = value;
    }

    /// <summary>Wlasna oslona, przez ktora wartownik sie wychyla. Balustrada nie zaslania mu celu.</summary>
    public Transform OwnCover { get; set; }

    private bool IsOwnCover(Collider hit) => OwnCover != null && hit is BoxCollider && hit.transform.IsChildOf(OwnCover);

    public bool CanSee(AiTarget target, Vector3 fromPosition, Transform cover)
    {
        Transform before = OwnCover;
        OwnCover = cover;
        bool sees = HasLineOfSightToTarget(target, fromPosition);
        OwnCover = before;
        return sees;
    }

    /// <summary>Czy kula z lufy doleci do celu. Oczy widza ponad balustrada, ale lufa moze byc nizej.</summary>
    public bool IsMuzzleClear(AiTarget target)
    {
        Weapon weapon = characterWeaponHandler.GetWeapon();
        if (weapon == null || weapon.GetMuzzle() == null) return false;

        // od ciala, a nie od konca lufy: lufa wbita w deski tez jest zaslonieta
        Vector3 muzzle = weapon.GetMuzzle().position;
        Vector3 aim = target.GetAimPoint().position;
        Vector3 back = (muzzle - aim).normalized * BarrelLength;
        return !Physics.Linecast(muzzle + back, aim, 1 << envLayer, QueryTriggerInteraction.Ignore);
    }

    private const float BarrelLength = 0.3f;

    /// <summary>Kilka krokow bez chowania broni.</summary>
    public void WalkArmed(Vector3 point)
    {
        if (isDead) return;
        agent.isStopped = false;
        characterMoveHandler.MoveTo(point);
    }

    public void TurnTowards(Vector3 point) => characterMoveHandler.RotateTowardsTarget(point);

    public void LeaveWeaponAt(Transform place)
    {
        FinishPistolModel();
        characterWeaponHandler.LeaveAt(place);
    }

    public void TakeWeaponBack() => characterWeaponHandler.TakeBack();
}
