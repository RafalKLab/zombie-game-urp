using UnityEngine;

/// <summary>Czesc CharacterFighter: co ma byc w rece i strzelanie.</summary>
public partial class CharacterFighter
{
    private enum Held { None, Gun, Melee }

    private const float ChangeTimeout = 2f;
    // z tej odleglosci zmiana karabinu na topor trwalaby dluzej niz dojscie zombie
    private const float TooCloseToSwap = 4.5f;
    private const float FacingAngle = 6f;
    private const float ShoulderHeight = 1.4f;
    private const float SideStepSpeed = 1.5f;

    // magazynek pusty, a zombie blizej niz tyle: nie ma czasu ladowac
    private const float NoTimeToReload = 4f;
    // topor wziety z powodu pustego magazynka zostaje w rece, dopoki nie zrobi sie luzno
    private const float TimeToReload = 8f;
    private const float KickAwayDistance = 2f;
    private const float ReloadAfterKick = 3f;
    private const float QuietReloadPart = 0.4f;
    private const float AimMemory = 1.5f;

    private Held wanted;
    private float loweredAt = -10f;
    private float kickedAt = -10f;
    private float changeStarted = -1f;
    private float aimedSince;
    private bool gunRaised;

    private bool HandsReady => !core.IsMeleeChanging && !core.IsRangedChanging && wanted switch
    {
        Held.Gun => core.IsRangedInHand && !core.IsMeleeInHand,
        Held.Melee => core.IsMeleeInHand && !core.IsRangedInHand,
        _ => !core.IsRangedInHand && !core.IsMeleeInHand,
    };

    /// <summary>
    /// Jeden zombie: topor albo noz, naboje zostaja. Grupa albo rana: bron palna. Piesci tylko wtedy, gdy nie ma nic innego.
    /// Zwraca true, gdy bedzie strzelal.
    /// </summary>
    private bool ChooseWeapon()
    {
        if (!core.HasWeapon()) core.TryEquipWeaponFromInventory();
        bool melee = core.TryEquipAnyMelee();
        bool gun = core.HasAmmo;

        if (gun && melee && threats.Count <= 1 && !wounded)
        {
            bool tooLate = wanted == Held.Gun && core.IsRangedInHand && threats.Count == 1 && FlatDistance(threats[0].transform) < TooCloseToSwap;
            gun = tooLate;
        }
        bool empty = core.GetAmmoInfo().CurrentAmmo <= 0;
        if (gun && melee && threats.Count > 0 && FlatDistance(threats[0].transform) < (empty && wanted == Held.Melee ? TimeToReload : NoTimeToReload))
        {
            // topor juz w rece i tylko jeden zombie przy nim: konczy tym, co trzyma
            bool busy = core.IsMeleeInHand && threats.FindAll(zombie => FlatDistance(zombie.transform) < NoTimeToReload).Count <= 1;
            if (empty || busy) gun = false;
        }
        wanted = gun ? Held.Gun : melee ? Held.Melee : Held.None;
        return gun;
    }

    /// <summary>Zmiana po kolei: schowaj stara bron, wyciagnij nowa.</summary>
    private void UpdateHands()
    {
        if (core.IsMeleeChanging || core.IsRangedChanging)
        {
            if (changeStarted < 0f) changeStarted = Time.time;
            else if (Time.time - changeStarted > ChangeTimeout && core.IsMeleeChanging) core.ForceFinishMeleeChange(wanted == Held.Melee);
            return;
        }
        changeStarted = -1f;
        if (HandsReady) return;

        if (core.IsMeleeInHand && wanted != Held.Melee)
        {
            combat.Cancel();
            core.HideMelee();
        }
        else if (core.IsRangedInHand && wanted != Held.Gun) LowerGun(true);
        else if (wanted == Held.Gun) core.PrepareWeapon();
        else if (wanted == Held.Melee) core.DrawMelee();
    }

    /// <summary>Bezpieczny w domu strzela przez drzwi i okna do tych, ktorych widzi.</summary>
    private bool CanShootFromInside => wanted == Held.Gun && threats.Count > 1 && HasTarget && core.CanSee(target.GetComponent<AiTarget>());

    private bool PutWeaponsAway()
    {
        wanted = Held.None;
        UpdateHands();
        return HandsReady;
    }

    private void LowerGun(bool holster)
    {
        if (gunRaised) loweredAt = Time.time;
        gunRaised = false;
        animatorFacade.SetAimPitch(0f);
        if (holster)
        {
            core.CancelReload();
            core.HolsterWeapon();
        }
        else if (core.IsRangedInHand)
        {
            core.DisableAim();
            core.EnableRifleIdle();
        }
    }

    private void Shoot()
    {
        if (!HasTarget || !HandsReady)
        {
            StandStill();
            if (HasTarget) Face(FlatTo(target.transform));
            return;
        }

        if (!gunRaised)
        {
            gunRaised = true;
            // na chwile opuszczona bron nie zaczyna celowania od poczatku
            if (Time.time - loweredAt > AimMemory) aimedSince = Time.time;
            core.DisableRifleIdle();
            core.EnableAim();
        }

        if (KicksAway()) return;

        AiTarget enemy = target.GetComponent<AiTarget>();
        Vector3 to = FlatTo(target.transform);
        Face(to);
        float up = enemy.GetAimPoint().position.y - transform.position.y - ShoulderHeight;
        animatorFacade.SetAimPitch(-Mathf.Atan2(up, Mathf.Max(to.magnitude, 0.5f)) * Mathf.Rad2Deg);

        // swoj na linii strzalu: krok w bok zamiast strzalu
        if (core.IsFriendInLine(enemy))
        {
            // z domu nie wychodzi nawet o krok
            if (CurrentPlan == Plan.Safe) StandStill();
            else Move(transform.right * SideStepSpeed);
            return;
        }

        StandStill();
        if (!core.CanSee(enemy)) return;
        if (Time.time - aimedSince < core.GetCharacterSO().aimingTime * SkillEffects.Aiming(core)) return;
        if (Vector3.Angle(transform.forward, to) <= FacingAngle) core.FightShoot(enemy);
    }

    /// <summary>Pusty magazynek i zombie przy twarzy: najpierw kopniak, potem ladowanie.</summary>
    private bool KicksAway()
    {
        if (unarmed.IsAttacking)
        {
            Strike(false, false, false);
            MoveWithStrike();
            return true;
        }
        if (core.GetAmmoInfo().CurrentAmmo > 0 || core.IsReloading || FlatDistance(target.transform) > KickAwayDistance || Time.time - kickedAt < ReloadAfterKick) return false;

        kickedAt = Time.time;
        Strike(false, false, true);
        return unarmed.IsAttacking;
    }

    /// <summary>W spokojnej chwili uzupelnia magazynek.</summary>
    private void ReloadWhenQuiet()
    {
        if (!core.IsRangedInHand || core.IsReloading || (Nearest != null && FlatDistance(Nearest.transform) < DangerRange)) return;

        CharacterWeaponHandler.AmmoInfo ammo = core.GetAmmoInfo();
        if (ammo.CurrentAmmo < ammo.MagazineSize * QuietReloadPart) core.Reload();
    }
}
