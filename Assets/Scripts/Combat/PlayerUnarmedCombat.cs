using UnityEngine;

/// <summary>
/// Gole rece i kopniaki. Klikniecia to seria, przytrzymanie mocny cios, osobny klawisz kopniak (takze z bronia w rece).
/// Co postac umie, zalezy od jej poziomu Fighting: liczby sa w UnarmedStyleSO.
/// Postac sama staje w dobrej odleglosci, a StrikeReach dociaga piesc lub stope do glowy wroga.
/// </summary>
public class PlayerUnarmedCombat : PlayerMeleeCombat
{
    private const string StanceState = "Fist Idle";
    private const float StanceTime = 3f;
    private const float StanceBlend = 0.2f;
    // tyle sekund przed trafieniem konczyna zaczyna isc do celu i tyle po nim wraca
    private const float ReachIn = 0.13f;
    private const float ReachOut = 0.16f;
    private const float MaxStepBack = 1.2f;
    private const float MaxStepForward = 4.5f;
    private const float HeadCenter = 0.08f;
    private const float HeadRadius = 0.1f;
    private const float BodyRadius = 0.2f;
    // lezacego dobija stojac z boku jego glowy
    private const float BesideHead = 0.4f;
    private const float BelowHead = 0.4f;
    private const float HeadDistance = 2f;

    private static readonly HumanBodyBones[] LyingTargets = { HumanBodyBones.Head, HumanBodyBones.Chest, HumanBodyBones.Hips };

    private readonly CharacterSkills skills;
    private readonly StrikeReach reach;

    private UnarmedStyleSO.Series series;
    private UnarmedStrike lastHeavy;
    private UnarmedStrike lastKick;
    private Transform aimedAt;
    private Transform targetHead;
    private Transform targetBody;
    private Vector3 lastGoal;
    private bool handsFree;
    private bool inStance;
    private bool weaponHeldUp;
    private float stanceUntil;

    public PlayerUnarmedCombat(CharacterCore core, CharacterAnimatorFacade animatorFacade) : base(core, animatorFacade)
    {
        skills = core.GetComponent<CharacterSkills>();
        if (!core.TryGetComponent(out reach)) reach = core.gameObject.AddComponent<StrikeReach>();
    }

    private static UnarmedStyleSO Style => UnarmedStyleSO.Current;
    private int Level => skills != null ? skills.GetLevel(SkillType.Fighting) : 1;
    private UnarmedStrike Strike => attack as UnarmedStrike;

    public override bool CanUse => Style != null && !core.IsMeleeChanging && !core.IsRangedChanging && !core.IsReloading;
    protected override float HeavyHoldTime => Style.heavyHoldTime;
    protected override LayerMask TargetMask => Style.targetableMask;
    // Animator liczy start w sekundach juz przyspieszonego stanu, a nie klipu
    protected override float AnimationStart => attack.startTime / speed;
    protected override float SkillSpeed => Style.SpeedAt(Level);

    public void AskKick() => Ask(Request.Kick);

    public void Tick(bool pressed, bool held, bool kick, bool handsAreFree, Vector3 wantedDirection, bool wantsToMove, bool crouching)
    {
        handsFree = handsAreFree;
        if (kick) AskKick();
        Tick(pressed && handsFree, held && handsFree, wantedDirection, wantsToMove);
        UpdateReach();
        if (inStance && attack == null && (wantsToMove || crouching || !handsFree || Time.time > stanceUntil))
            LeaveStance(wantsToMove);
    }

    /// <summary>Od razu oddaje cialo ciosowi broni, bez powrotu do stania.</summary>
    public void Yield()
    {
        attack = null;
        target = null;
        inStance = false;
        HoldWeaponUp(false);
        reach.End();
    }

    public override void Cancel()
    {
        base.Cancel();
        reach.End();
        if (inStance) LeaveStance(false);
    }

    /// <summary>Ktos inny zaczal grac animacje (np. ogluszenie), wiec nie ma z czego wracac.</summary>
    private void LeaveStance(bool moving)
    {
        inStance = false;
        animatorFacade.EndMeleeState(moving, StanceBlend);
    }

    protected override MeleeAttack Pick(Request wanted, bool continues)
    {
        if (wanted == Request.Kick)
        {
            comboStep = -1;
            return lastKick = Style.PickStrike(StrikeUse.Kick, Level, !handsFree, lastKick);
        }
        if (wanted == Request.Heavy)
        {
            comboStep = -1;
            return lastHeavy = Style.PickStrike(StrikeUse.Heavy, Level, false, lastHeavy);
        }

        comboStep = continues ? comboStep + 1 : 0;
        if (series == null || comboStep == 0 || comboStep >= series.strikes.Length)
        {
            comboStep = 0;
            series = Style.PickSeries(Level, series);
        }
        return Style.Find(series.strikes[comboStep]);
    }

    /// <summary>Lezacego kopie sie z gory, a cios idzie w strone glowy, nie w srodek ciala.</summary>
    protected override MeleeAttack Adjust(MeleeAttack picked)
    {
        FindBones();
        if (target != null && target.TryGetComponent(out ZombieAi zombie) && zombie.IsDown)
        {
            picked = Style.finisher;
            if (targetHead == null || FlatTo(targetHead).magnitude > HeadDistance)
                targetHead = targetBody = FindNearestBone(target.GetComponentInChildren<Animator>());
            else targetBody = targetHead;
            // wstanie, wiec nastepnym razem trzeba znalezc glowe od nowa
            aimedAt = null;
        }
        if (targetHead != null)
        {
            Vector3 toHead = FlatTo(targetHead);
            if (toHead.sqrMagnitude > 0.04f) direction = toHead.normalized;
        }
        return picked;
    }

    private void FindBones()
    {
        if (target != null && target == aimedAt && targetHead != null) return;

        aimedAt = target;
        targetHead = targetBody = null;
        if (target == null) return;

        Animator body = target.GetComponentInChildren<Animator>();
        if (body != null && body.isHuman)
        {
            targetHead = body.GetBoneTransform(HumanBodyBones.Head);
            targetBody = body.GetBoneTransform(HumanBodyBones.Chest);
            if (targetBody == null) targetBody = body.GetBoneTransform(HumanBodyBones.Spine);
        }
        if (targetHead == null && target.TryGetComponent(out AiTarget info)) targetHead = info.GetAimPoint();
        if (targetBody == null) targetBody = targetHead;
    }

    /// <summary>Lezacego kopie w to, co jest najblizej: glowe, tulow albo biodra.</summary>
    private Transform FindNearestBone(Animator body)
    {
        Transform nearest = targetHead;
        if (body == null || !body.isHuman) return nearest;

        foreach (HumanBodyBones bone in LyingTargets)
        {
            Transform candidate = body.GetBoneTransform(bone);
            if (candidate != null && (nearest == null || FlatTo(candidate).sqrMagnitude < FlatTo(nearest).sqrMagnitude)) nearest = candidate;
        }
        return nearest;
    }

    /// <summary>W czasie kopniaka bron biala jest trzymana oburacz przed soba, inaczej ostrze przechodziloby przez glowe.</summary>
    private void HoldWeaponUp(bool up)
    {
        if (up == weaponHeldUp) return;

        weaponHeldUp = up;
        animatorFacade.SetMeleeBlock(up);
    }

    protected override void OnBegin()
    {
        inStance = false;
        HoldWeaponUp(core.IsMeleeInHand);
        Style.PlaySwing(core.transform.position + Vector3.up * 1.3f);
        if (targetHead != null && target != null) reach.Begin(Strike.limb, GetGoal, Strike == Style.finisher);
        else reach.End();
    }

    /// <summary>Punkt na powierzchni glowy albo tulowia od strony bijacego.</summary>
    private Vector3 GetGoal()
    {
        // wrog mogl zniknac w trakcie ciosu
        Transform bone = Strike != null && Strike.atBody ? targetBody : targetHead;
        if (bone == null) return lastGoal;

        bool body = Strike != null && Strike.atBody;
        Vector3 center = body ? bone.position : bone.position + bone.up * HeadCenter;
        return lastGoal = center - BlowDirection * (body ? BodyRadius : HeadRadius);
    }

    private Vector3 BlowDirection => Strike != null ? (Quaternion.LookRotation(direction) * Strike.blow).normalized : direction;

    private void UpdateReach()
    {
        if (attack == null) return;

        // obchodzi lezacego, wiec caly czas musi odwracac sie do jego glowy
        if (Strike == Style.finisher && targetHead != null && clock < attack.hitTime)
        {
            Vector3 toHead = FlatTo(targetHead);
            if (toHead.sqrMagnitude > 0.04f) direction = toHead.normalized;
        }

        float toHit = (attack.hitTime - clock) / speed;
        float part = toHit >= 0f ? 1f - toHit / ReachIn : 1f + toHit / ReachOut;
        reach.SetWeight(Mathf.SmoothStep(0f, 1f, part));
    }

    /// <summary>Krok, ktory konczy sie w dobrej odleglosci dokladnie w chwili trafienia. Za blisko: cofa sie.</summary>
    public override Vector3 LungeVelocity
    {
        get
        {
            if (target == null || targetHead == null) return base.LungeVelocity * 0.6f;
            if (attack == null || freeze > 0f || clock >= attack.hitTime) return Vector3.zero;

            if (Strike == Style.finisher) return StepBesideHead();

            float gap = FlatTo(Strike.atBody ? targetBody : targetHead).magnitude - Strike.distance;
            float left = Mathf.Max((attack.hitTime - clock) / speed, 0.04f);
            return direction * Mathf.Clamp(gap / left, -MaxStepBack, MaxStepForward);
        }
    }

    /// <summary>Droga do miejsca przy barku lezacego, po tej stronie, po ktorej postac juz stoi.</summary>
    private Vector3 StepBesideHead()
    {
        Vector3 along = targetHead.position - target.position;
        along.y = 0f;
        along = along.sqrMagnitude > 0.01f ? along.normalized : direction;
        Vector3 side = Vector3.Cross(Vector3.up, along);
        if (Vector3.Dot(side, FlatTo(targetHead)) > 0f) side = -side;

        Vector3 way = FlatTo(targetHead) + side * BesideHead - along * BelowHead;
        float left = Mathf.Max((attack.hitTime - clock) / speed, 0.04f);
        return Vector3.ClampMagnitude(way / left, MaxStepForward);
    }

    protected override int Hit(float hitStrength)
    {
        int level = Level;
        return core.DirectUnarmedHit(Strike, hitStrength, Style.DamageAt(level), Style.KnockdownAt(level), Style, target, GetGoal(), BlowDirection);
    }

    protected override void PlayEnd(bool moving)
    {
        HoldWeaponUp(false);
        reach.End();
        if (moving || !handsFree)
        {
            base.PlayEnd(moving);
            return;
        }

        inStance = true;
        stanceUntil = Time.time + StanceTime;
        animatorFacade.PlayMeleeState(StanceState, 0f, 1f, StanceBlend);
    }
}
