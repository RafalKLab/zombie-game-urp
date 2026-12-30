using UnityEngine;

/// <summary>
/// Czesc CharacterCore: wyciaganie i chowanie pistoletu przez AI.
/// Bron od razu liczy sie jako wyjeta albo schowana, a jej model przechodzi do dloni lub za pasek w chwili chwytu z animacji.
/// Gracz ma to samo w DrawRanged i HideRanged.
/// </summary>
public partial class CharacterCore
{
    // model pistoletu czeka na chwyt
    private bool pistolModelPending;
    private bool aimAfterDraw;

    private bool AnimatesPistol => !IsDirectControl && !isDead && characterAnimatorFacade != null
        && HasRangedOfType(WeaponType.Pistol) && characterAnimatorFacade.isActiveAndEnabled;

    private void TakeRangedInHand()
    {
        bool animated = AnimatesPistol;
        characterWeaponHandler.PrepareWeapon(moveModel: !animated);
        if (!animated || !characterWeaponHandler.GetIsPrepared()) return;

        // chowanie jeszcze nie doszlo do paska, wiec pistolet jest wciaz w dloni
        if (characterWeaponHandler.IsModelInHand)
        {
            CancelPistolModel();
            return;
        }

        pistolModelPending = true;
        characterAnimatorFacade.PlayPistolDraw();
    }

    private void PutRangedAway()
    {
        if (!characterWeaponHandler.GetIsPrepared()) return;

        bool animated = AnimatesPistol;
        characterWeaponHandler.HolsterWeapon(moveModel: !animated);
        if (!animated) return;

        // dlon jeszcze nie siegnela po pistolet
        if (!characterWeaponHandler.IsModelInHand)
        {
            CancelPistolModel();
            return;
        }

        pistolModelPending = true;
        characterAnimatorFacade.PlayPistolHolster();
    }

    private void CancelPistolModel()
    {
        pistolModelPending = false;
        characterAnimatorFacade.CancelPistol();
    }

    /// <summary>Przeklada model tam, gdzie bron juz jest wedlug gry. Wola to chwyt z animacji albo kod, ktory nie moze czekac.</summary>
    private void FinishPistolModel()
    {
        if (!pistolModelPending) return;

        pistolModelPending = false;
        Transform weapon = characterWeaponHandler.WeaponTransform;
        if (weapon == null) return;

        Vector3 position = weapon.position;
        Quaternion rotation = weapon.rotation;
        if (characterWeaponHandler.GetIsPrepared()) characterWeaponHandler.ShowInHand();
        else characterWeaponHandler.ShowHolstered();
        characterWeaponHandler.SlideFrom(position, rotation);

        if (aimAfterDraw) EnableAim();
        aimAfterDraw = false;
    }
}
