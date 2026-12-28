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

    /// <summary>Kilka krokow bez chowania broni.</summary>
    public void WalkArmed(Vector3 point)
    {
        if (isDead) return;
        agent.isStopped = false;
        characterMoveHandler.MoveTo(point);
    }

    public void TurnTowards(Vector3 point) => characterMoveHandler.RotateTowardsTarget(point);

    public void LeaveWeaponAt(Transform place) => characterWeaponHandler.LeaveAt(place);
    public void TakeWeaponBack() => characterWeaponHandler.TakeBack();
}
