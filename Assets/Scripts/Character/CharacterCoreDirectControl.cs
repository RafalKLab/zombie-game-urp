using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Czesc CharacterCore dla bezposredniego sterowania (WASD, DirectPlayerController).
/// Automatyczna walka AI jest w CharacterCore.cs i zostaje bez zmian.
/// </summary>
public partial class CharacterCore
{
    private static readonly Collider[] directMeleeHits = new Collider[128];

    public bool IsDirectControl { get; private set; }
    public bool IsDead => isDead;

    public bool IsRangedInHand => characterWeaponHandler.GetIsPrepared();
    public bool IsMeleeInHand => characterMeleeWeaponHandler.MeleeWeaponInHand;
    public bool IsMeleeChanging => characterMeleeWeaponHandler.MeleeWeaponPositionPending;

    /// <summary>Trwa animacja wyciagania albo chowania broni palnej.</summary>
    public bool IsRangedChanging { get; private set; }

    public void SetDirectControl(bool enabled)
    {
        IsDirectControl = enabled;
        IsRangedChanging = false;

        characterAnimatorFacade.OnRangedEquiped -= RangedEquipped;
        characterAnimatorFacade.OnRangedDisarm -= RangedDisarmed;
        if (enabled)
        {
            characterAnimatorFacade.OnRangedEquiped += RangedEquipped;
            characterAnimatorFacade.OnRangedDisarm += RangedDisarmed;
        }

        if (isDead) return;

        ClearAttackTarget();
        ResetPath();
        agent.updateRotation = !enabled;

        if (!enabled) HolsterWeapon();
    }

    /// <summary>Ruch po NavMesh bez wyznaczania trasy, wiec sciany i schody dzialaja jak przy kliknieciu.</summary>
    public void DirectMove(Vector3 velocity)
    {
        if (isDead || !agent.isOnNavMesh) return;
        agent.velocity = velocity;
    }

    public bool HasRangedOfType(WeaponType type)
    {
        return HasWeapon() && EquippedWeaponTypeSO.weaponType == type;
    }

    public bool HasOrCarriesRangedOfType(WeaponType type)
    {
        return HasRangedOfType(type) || FindRangedInInventory(type) != null;
    }

    private ItemStack FindRangedInInventory(WeaponType type)
    {
        return FindInInventory(inventory.GetHugeSlots(),
            w => !w.useMelee && w.weaponTypeSO != null && w.weaponTypeSO.weaponType == type);
    }

    /// <summary>Upewnia sie, ze zalozona bron palna jest danego typu. W razie potrzeby bierze ja z ekwipunku.</summary>
    public bool TryEquipRangedOfType(WeaponType type)
    {
        if (HasRangedOfType(type)) return true;

        ItemStack stack = FindRangedInInventory(type);
        if (stack == null) return false;

        characterWeaponHandler.CancelReload();
        return TryToEquipItem(stack);
    }

    public bool TryEquipAnyMelee()
    {
        if (HasMeleeWeapon()) return true;

        bool IsMelee(WeaponItemSO w) => w.useMelee && w.meleeWeaponTypeSO != null;
        ItemStack stack = FindInInventory(inventory.GetNormalSlots(), IsMelee)
                          ?? FindInInventory(inventory.GetHugeSlots(), IsMelee);

        return stack != null && TryToEquipItem(stack);
    }

    private static ItemStack FindInInventory(IReadOnlyList<ItemStack> slots, Func<WeaponItemSO, bool> match)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null && slots[i].definition is WeaponItemSO weapon && match(weapon))
                return slots[i];
        }
        return null;
    }

    /// <summary>Wyciaga bron palna z animacja. Bron trafia do reki w momencie chwytu.</summary>
    public void DrawRanged()
    {
        IsRangedChanging = true;
        characterAnimatorFacade.PlayRangedEquip();
    }

    /// <summary>Chowa bron palna z animacja.</summary>
    public void HideRanged()
    {
        CancelReload();
        DisableAim();
        DisableRifleIdle();
        IsRangedChanging = true;
        characterAnimatorFacade.PlayRangedDisarm();
    }

    /// <summary>Konczy wyciaganie/chowanie. Wola to animacja albo awaryjnie sterowanie, gdy animacja zostala przerwana.</summary>
    public void FinishRangedChange(bool inHand)
    {
        if (!IsRangedChanging || isDead) return;

        IsRangedChanging = false;
        if (inHand) PrepareWeapon();
        else HolsterWeapon();
    }

    private void RangedEquipped() => FinishRangedChange(true);
    private void RangedDisarmed() => FinishRangedChange(false);

    public void DrawMelee() => characterMeleeWeaponHandler.TryEquip();
    public void HideMelee() => characterMeleeWeaponHandler.TryDisarm();

    /// <summary>Awaryjnie konczy wyciaganie/chowanie, gdy animacja zostala przerwana i nie wyslala zdarzenia.</summary>
    public void ForceFinishMeleeChange(bool inHand)
    {
        if (inHand) characterMeleeWeaponHandler.OnEquipSnapEvent();
        else characterMeleeWeaponHandler.OnDisarmSnapEvent();
    }

    public bool IsReloading => characterWeaponHandler.GetIsReloading();
    public void CancelReload() => characterWeaponHandler.CancelReload();
    public void Reload() => characterWeaponHandler.TryStartReload();

    /// <summary>Strzal w punkt pod celownikiem. Zwraca true, gdy padl strzal.</summary>
    public bool DirectShoot(Vector3 aimPoint, float spreadMultiplier)
    {
        if (isDead || !characterWeaponHandler.WeaponIsReadyToShoot()) return false;

        if (characterWeaponHandler.GetMagazineAmmo() <= 0)
        {
            characterWeaponHandler.TryStartReload();
            return false;
        }

        Weapon weapon = characterWeaponHandler.GetWeapon();
        Transform muzzle = weapon.GetMuzzle();
        WeaponTypeSO type = EquippedWeaponTypeSO;
        if (muzzle == null || type == null) return false;

        Vector3 origin = muzzle.position;
        float accuracy = IsTargetInWeaponEffectiveRange(aimPoint, origin)
            ? type.accuracy
            : type.accuracyOutEffectiveRange;
        float spread = Mathf.Lerp(type.maxSpreadAngle, 0f, accuracy) * spreadMultiplier;
        Vector3 direction = AimSpreadService.ApplyConeSpread((aimPoint - origin).normalized, spread);

        ShotResult shot = hitscanShooterService.Shoot(
            origin, direction, type, transform.root, null, useHitZones: true);
        weapon.PlayShot(shot);
        weapon.PlayCooldown();
        characterWeaponHandler.UpdateAfterShot();
        return true;
    }

    /// <summary>Cios wrecz: trafia wrogow przed postacia, w zasiegu broni. Zwraca liczbe trafionych.</summary>
    public int DirectMeleeHit()
    {
        MeleeWeapon weapon = characterMeleeWeaponHandler.MeleeWeapon;
        MeleeWeaponTypeSO type = characterMeleeWeaponHandler.MeleeWeaponItemSO?.meleeWeaponTypeSO;
        if (isDead || weapon == null || type == null) return 0;

        Faction myFaction = GetComponent<AiTarget>().GetFaction();
        Vector3 center = transform.position + Vector3.up + transform.forward * (type.range * 0.5f);
        int count = Physics.OverlapSphereNonAlloc(
            center, type.range * 0.75f, directMeleeHits, type.targetableMask, QueryTriggerInteraction.Ignore);

        HashSet<Health> hit = new HashSet<Health>();
        for (int i = 0; i < count; i++)
        {
            Health target = directMeleeHits[i].GetComponentInParent<Health>();
            AiTarget targetInfo = directMeleeHits[i].GetComponentInParent<AiTarget>();
            if (target == null || target == health || target.IsDead) continue;
            if (targetInfo == null || targetInfo.GetFaction() == myFaction) continue;

            Vector3 toTarget = target.transform.position - transform.position;
            toTarget.y = 0f;
            if (Vector3.Angle(transform.forward, toTarget) > 75f) continue;
            if (hit.Add(target)) target.TakeDamage(type.damage);
        }

        if (hit.Count > 0) weapon.PlayHitFleshSound();
        else DirectDemolishHit(type.range);
        return hit.Count;
    }

    /// <summary>Cios w stary mebel albo skrzynie (InteractableActionDemolish) przed postacia.</summary>
    private void DirectDemolishHit(float range)
    {
        Vector3 center = transform.position + Vector3.up * 0.8f + transform.forward * (range * 0.5f);
        int count = Physics.OverlapSphereNonAlloc(
            center, range * 0.75f, directMeleeHits, LayerMask.GetMask("Interactable"), QueryTriggerInteraction.Collide);

        InteractableActionDemolish best = null;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            var target = directMeleeHits[i].GetComponentInParent<InteractableActionDemolish>();
            if (target == null || !target.CanExecute(interactor)) continue;

            Vector3 toTarget = directMeleeHits[i].bounds.ClosestPoint(transform.position) - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.01f && Vector3.Angle(transform.forward, toTarget) > 75f) continue;
            if (toTarget.sqrMagnitude >= bestDistance) continue;

            bestDistance = toTarget.sqrMagnitude;
            best = target;
        }

        if (best != null) best.FinalizeExecute(interactor);
    }

    public float MeleeCooldown => characterMeleeWeaponHandler.MeleeWeaponItemSO?.meleeWeaponTypeSO != null
        ? characterMeleeWeaponHandler.MeleeWeaponItemSO.meleeWeaponTypeSO.hitCooldown
        : 0.5f;

    public WeaponTypeSO RangedType => EquippedWeaponTypeSO;

    public LayerMask RangedLayerMask => EquippedWeaponTypeSO != null ? EquippedWeaponTypeSO.layerMask : (LayerMask)0;
}
