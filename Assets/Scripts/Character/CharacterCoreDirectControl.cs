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
    public bool IsRangedChanging => isPlayerChangingRanged || pistolModelPending;
    private bool isPlayerChangingRanged;

    public void SetDirectControl(bool enabled)
    {
        FinishPistolModel();
        IsDirectControl = enabled;
        isPlayerChangingRanged = false;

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
        bool IsRanged(WeaponItemSO w) => !w.useMelee && w.weaponTypeSO != null && w.weaponTypeSO.weaponType == type;
        return FindInInventory(inventory.GetHugeSlots(), IsRanged)
               ?? FindInInventory(inventory.GetNormalSlots(), IsRanged);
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

        ItemStack stack = FindMeleeInInventory();
        return stack != null && TryToEquipItem(stack);
    }

    /// <summary>
    /// Bierze rzecz z magazynu albo od ciala. Bron, na ktora nie ma miejsca w plecaku, trafia od razu do reki,
    /// a poprzednia idzie do plecaka, jesli sie tam miesci (np. Glock ustepuje karabinowi).
    /// </summary>
    public bool TryTakeFrom(Inventory from, ItemStack stack)
    {
        if (from.MoveStack(stack, inventory)) return true;

        if (stack.definition is WeaponItemSO weapon && TryFreeHandFor(weapon) && TrySetWeapon(weapon, stack.weaponRuntimeState))
            return from.RemoveStack(stack);

        if (IsDirectControl)
            ItemNotifications.Notify(new CommunityMessage { icon = stack.definition.UiIcon, title = "No room", detail = $"{stack.definition.displayName} does not fit in the backpack", isBad = true });
        return false;
    }

    private bool TryFreeHandFor(WeaponItemSO weapon)
    {
        WeaponItemSO held = weapon.useMelee ? GetMeleeWeaponItemSO() : GetWeaponItemSO();
        if (held == null) return true;
        if (inventory.GetAddableAmount(held) <= 0) return false;

        return inventory.InsertStack(TakeEquipped(weapon.useMelee));
    }

    private ItemStack FindMeleeInInventory()
    {
        static bool IsMelee(WeaponItemSO w) => w.useMelee && w.meleeWeaponTypeSO != null;
        return FindInInventory(inventory.GetNormalSlots(), IsMelee)
               ?? FindInInventory(inventory.GetHugeSlots(), IsMelee);
    }

    /// <summary>Bron biala, ktora wyciagnie gracz: zalozona albo pierwsza z ekwipunku.</summary>
    public WeaponItemSO GetCarriedMelee()
    {
        return HasMeleeWeapon() ? GetMeleeWeaponItemSO() : FindMeleeInInventory()?.definition as WeaponItemSO;
    }

    /// <summary>Bron palna, ktora wyciagnie gracz: zalozona albo pierwsza tego typu z ekwipunku.</summary>
    public WeaponItemSO GetCarriedRanged(WeaponType type, out int magazineAmmo)
    {
        magazineAmmo = 0;
        if (HasRangedOfType(type))
        {
            magazineAmmo = characterWeaponHandler.GetMagazineAmmo();
            return GetWeaponItemSO();
        }

        ItemStack stack = FindRangedInInventory(type);
        if (stack == null) return null;

        // jeszcze nie uzywana bron ma pelny magazynek
        WeaponItemSO weapon = (WeaponItemSO)stack.definition;
        magazineAmmo = stack.weaponRuntimeState?.CurrentMagazineAmmo ?? weapon.weaponTypeSO.magazineCapacity;
        return weapon;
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
        isPlayerChangingRanged = true;
        if (HasRangedOfType(WeaponType.Pistol)) characterAnimatorFacade.PlayPistolDraw();
        else characterAnimatorFacade.PlayRangedEquip();
    }

    /// <summary>Chowa bron palna z animacja.</summary>
    public void HideRanged()
    {
        CancelReload();
        DisableAim();
        DisableRifleIdle();
        isPlayerChangingRanged = true;
        if (HasRangedOfType(WeaponType.Pistol)) characterAnimatorFacade.PlayPistolHolster();
        else characterAnimatorFacade.PlayRangedDisarm();
    }

    /// <summary>Konczy wyciaganie/chowanie. Wola to animacja albo awaryjnie sterowanie, gdy animacja zostala przerwana.</summary>
    public void FinishRangedChange(bool inHand)
    {
        if (!isPlayerChangingRanged || isDead) return;

        isPlayerChangingRanged = false;
        Transform weapon = HasRangedOfType(WeaponType.Pistol) ? characterWeaponHandler.WeaponTransform : null;
        Vector3 position = weapon != null ? weapon.position : default;
        Quaternion rotation = weapon != null ? weapon.rotation : default;

        if (inHand) PrepareWeapon();
        else HolsterWeapon();

        if (weapon != null) characterWeaponHandler.SlideFrom(position, rotation);
    }

    private void RangedEquipped()
    {
        if (pistolModelPending) FinishPistolModel();
        else FinishRangedChange(true);
    }

    private void RangedDisarmed()
    {
        if (pistolModelPending) FinishPistolModel();
        else FinishRangedChange(false);
    }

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
        float spread = Mathf.Lerp(type.maxSpreadAngle, 0f, accuracy) * spreadMultiplier * SkillEffects.Aiming(this);
        Vector3 direction = AimSpreadService.ApplyConeSpread((aimPoint - origin).normalized, spread);

        ShotResult shot = hitscanShooterService.Shoot(
            origin, direction, type, transform.root, null, useHitZones: true);
        CharacterExperience.CreditKills(this, shot.Kills, SkillType.Shooting);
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
            if (!hit.Add(target)) continue;

            target.TakeDamage(type.damage * SkillEffects.MeleeDamage(this));
            ShowMeleeHit(type, target, toTarget.normalized, null);
            CharacterExperience.CreditHit(this, target, SkillType.Fighting);
        }

        if (hit.Count > 0) weapon.PlayHitFleshSound();
        else DirectDemolishHit(type.range);
        return hit.Count;
    }

    public MeleeWeaponTypeSO MeleeType => characterMeleeWeaponHandler.MeleeWeaponItemSO?.meleeWeaponTypeSO;
    public MeleeWeapon HeldMeleeWeapon => characterMeleeWeaponHandler.MeleeWeapon;

    /// <summary>Czy to zywy wrog, ktorego mozna uderzyc.</summary>
    public bool IsMeleeEnemy(Collider collider, out Health enemy)
    {
        enemy = collider.GetComponentInParent<Health>();
        if (enemy == null || enemy == health || enemy.IsDead) return false;

        AiTarget info = collider.GetComponentInParent<AiTarget>();
        return info != null && info.GetFaction() != GetComponent<AiTarget>().GetFaction();
    }

    /// <summary>Cios z serii albo mocny: najblizsi wrogowie w luku zamachu, najwyzej Max Targets. Strength 1 = pelna sila, mniej = zmeczenie. Zwraca liczbe trafionych.</summary>
    public int DirectMeleeHit(MeleeAttack attack, float strength = 1f)
    {
        MeleeWeapon weapon = HeldMeleeWeapon;
        MeleeWeaponTypeSO type = MeleeType;
        if (isDead || weapon == null || type == null) return 0;

        FindMeleeTargets(attack, type.targetableMask);
        if (meleeTargets.Count == 0)
        {
            DirectDemolishHit(type.range);
            return 0;
        }

        int hits = Mathf.Min(meleeTargets.Count, attack.maxTargets);
        for (int i = 0; i < hits; i++)
        {
            Vector3 toEnemy = FlatTo(meleeTargets[i]);
            Vector3 push = toEnemy.sqrMagnitude > 0.01f ? toEnemy.normalized : transform.forward;
            // ogluszony idealnym blokiem dostaje mocniej
            float counter = meleeTargets[i].TryGetComponent(out ZombieAi zombie) && zombie.IsParried ? type.block.counterDamage : 1f;
            meleeTargets[i].TakeDamage(attack.damage * strength * counter * SkillEffects.MeleeDamage(this));
            ShowMeleeHit(type, meleeTargets[i], push, attack, strength);
            // spiacy zombie ginie dopiero w reakcji na cios
            CharacterExperience.CreditHit(this, meleeTargets[i], SkillType.Fighting);
        }

        weapon.PlayHitFleshSound(attack.heavy);
        return hits;
    }

    /// <summary>
    /// Cios reka albo noga. Point = miejsce trafienia. Najpierw obrywa ten, w ktorego cios byl wymierzony.
    /// Lezacy zombie od niego ginie, a stojacy moze sie przewrocic.
    /// </summary>
    public int DirectUnarmedHit(UnarmedStrike strike, float strength, float damagePart, float knockdownPart,
        UnarmedStyleSO style, Transform aimed, Vector3 point, Vector3 blow)
    {
        if (isDead) return 0;

        FindMeleeTargets(strike, style.targetableMask);
        if (meleeTargets.Count == 0) return 0;

        int first = meleeTargets.FindIndex(enemy => enemy.transform == aimed);
        if (first > 0) (meleeTargets[0], meleeTargets[first]) = (meleeTargets[first], meleeTargets[0]);

        int hits = Mathf.Min(meleeTargets.Count, strike.maxTargets);
        for (int i = 0; i < hits; i++)
        {
            Health enemy = meleeTargets[i];
            Vector3 toEnemy = FlatTo(enemy);
            Vector3 push = toEnemy.sqrMagnitude > 0.01f ? toEnemy.normalized : transform.forward;
            // trafiony ktos inny niz ten, w kogo cios byl wymierzony
            if (enemy.transform != aimed) point = enemy.transform.position + Vector3.up * 1.4f;
            enemy.TryGetComponent(out ZombieAi zombie);
            float counter = zombie != null && zombie.IsParried ? style.skilledBlock.counterDamage : 1f;
            enemy.TakeDamage(strike.damage * strength * damagePart * counter * SkillEffects.MeleeDamage(this));

            if (zombie != null)
            {
                zombie.TakeMeleeHit(push * (strike.push * strength), strike.stagger * strength, strike.hitStop, strike.heavy, transform, !strike.atBody);
                if (strike.heavy && !strike.atBody) zombie.FallKnockedOut();
                if (UnityEngine.Random.value < strike.knockdown * strength * knockdownPart) zombie.KnockDown(transform);
            }

            if (!strike.atBody) HitRecoil.Play(enemy, blow, strike.heavy);

            // piesc rzadko rozcina skore, dopiero mocny cios albo smierc
            if (style.effects != null && (strike.heavy || enemy.IsDead))
                style.effects.PlayBlood(point, push, enemy.IsDead ? 0.8f : 0.5f);
            CharacterExperience.CreditHit(this, enemy, SkillType.Fighting);
        }

        style.PlayHit(point, strike.heavy);
        return hits;
    }

    /// <summary>Wrogowie w luku i zasiegu ciosu, od najblizszego.</summary>
    private void FindMeleeTargets(MeleeAttack attack, LayerMask mask)
    {
        int count = Physics.OverlapSphereNonAlloc(
            transform.position + Vector3.up, attack.reach + 0.5f, directMeleeHits, mask, QueryTriggerInteraction.Ignore);

        meleeTargets.Clear();
        for (int i = 0; i < count; i++)
        {
            if (!IsMeleeEnemy(directMeleeHits[i], out Health enemy) || meleeTargets.Contains(enemy)) continue;

            Vector3 toEnemy = FlatTo(enemy);
            if (toEnemy.magnitude > attack.reach) continue;
            // tuz przy postaci kat nic nie znaczy
            if (toEnemy.magnitude > 0.4f && Vector3.Angle(transform.forward, toEnemy) > attack.arc * 0.5f) continue;

            meleeTargets.Add(enemy);
        }

        meleeTargets.Sort((a, b) => FlatTo(a).sqrMagnitude.CompareTo(FlatTo(b).sqrMagnitude));
    }

    /// <summary>Obrona gracza (blok, ogluszenie). Puste u ludzi sterowanych przez AI: oni po prostu dostaja obrazenia.</summary>
    public Func<MeleeStrike, MeleeStrikeResult> MeleeDefender { get; set; }

    /// <summary>Wrog uderza te postac wrecz.</summary>
    public MeleeStrikeResult ReceiveMeleeStrike(MeleeStrike strike)
    {
        if (isDead) return MeleeStrikeResult.Hit;
        if (MeleeDefender != null) return MeleeDefender(strike);

        TakeMeleeDamage(strike.damage);
        return MeleeStrikeResult.Hit;
    }

    public void TakeMeleeDamage(float damage) => health.TakeDamage(damage);

    private static readonly List<Health> meleeTargets = new List<Health>();

    private Vector3 FlatTo(Component other)
    {
        Vector3 to = other.transform.position - transform.position;
        to.y = 0f;
        return to;
    }

    /// <summary>Krew i reakcja trafionego. Bez attack (noz, stary cios) reakcja jest slaba.</summary>
    private void ShowMeleeHit(MeleeWeaponTypeSO type, Health enemy, Vector3 push, MeleeAttack attack, float strength = 1f)
    {
        bool heavy = attack != null && attack.heavy;

        if (enemy.TryGetComponent(out ZombieAi zombie))
        {
            if (attack != null) zombie.TakeMeleeHit(push * (attack.push * strength), attack.stagger * strength, attack.hitStop, heavy, transform);
            else zombie.TakeMeleeHit(push * 0.2f, 0.35f, 0f, false, transform);
        }

        if (type.effects == null) return;

        // krew leci z tulowia, od strony ciosu
        float height = zombie != null && zombie.LyingWoundHeight.HasValue ? zombie.LyingWoundHeight.Value : UnityEngine.Random.Range(1.05f, 1.35f);
        Vector3 wound = enemy.transform.position + Vector3.up * height - push * 0.15f;
        type.effects.PlayBlood(wound, push, heavy || enemy.IsDead ? 1.4f : 1f);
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
