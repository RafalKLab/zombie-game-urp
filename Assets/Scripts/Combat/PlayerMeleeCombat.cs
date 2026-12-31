using System;
using UnityEngine;

/// <summary>
/// Ciosy gracza bronia biala: klikniecia lacza sie w serie, przytrzymanie to mocny cios.
/// Liczby kazdego ciosu sa w MeleeWeaponTypeSO. Bron bez serii bije po staremu (DirectPlayerController).
/// </summary>
public class PlayerMeleeCombat
{
    protected enum Request { None, Light, Heavy, Kick }

    private const float BlendIn = 0.1f;
    private const float BlendOut = 0.25f;
    // klikniecie troche za wczesnie tez sie liczy
    private const float RequestMemory = 0.6f;
    // tyle po ciosie nastepne klikniecie dalej ciagnie serie
    private const float ComboMemory = 0.35f;
    private const float AssistAngle = 70f;
    private const float AssistExtraReach = 0.4f;
    // blizej juz nie podchodzi, zeby nie wejsc we wroga
    private const float KeepDistance = 1.05f;

    private static readonly Collider[] nearby = new Collider[128];

    protected readonly CharacterCore core;
    protected readonly CharacterAnimatorFacade animatorFacade;
    private readonly CharacterStamina stamina;

    protected MeleeAttack attack;
    protected int comboStep = -1;
    // tempo i sila tego ciosu: bez kondycji obie sa mniejsze
    protected float speed;
    private float strength;
    protected float clock;
    protected float freeze;
    private float lastEnd;
    private bool hitDone;

    private bool charging;
    private float pressedAt;
    private Request request;
    private float requestedAt;

    protected Transform target;
    protected Vector3 direction;

    /// <summary>Trafienie: jaki cios i ilu wrogow.</summary>
    public event Action<MeleeAttack, int> OnHit;

    public PlayerMeleeCombat(CharacterCore core, CharacterAnimatorFacade animatorFacade)
    {
        this.core = core;
        this.animatorFacade = animatorFacade;
        stamina = core.GetComponent<CharacterStamina>();
    }

    public bool IsAttacking => attack != null;
    /// <summary>Cios juz trafil, nastepny moze sie zaczac.</summary>
    public bool CanChain => attack != null && clock >= attack.chainTime;
    /// <summary>Klikniecie czeka na swoja kolej.</summary>
    public bool HasRequest => request != Request.None;
    public Quaternion Facing => Quaternion.LookRotation(direction);

    /// <summary>Czy bron w rece ma nowe ciosy.</summary>
    public virtual bool CanUse => core.IsMeleeInHand && !core.IsMeleeChanging && core.MeleeType != null && core.MeleeType.HasCombo;
    protected virtual float HeavyHoldTime => core.MeleeType.heavyHoldTime;
    protected virtual LayerMask TargetMask => core.MeleeType.targetableMask;
    protected virtual float SkillSpeed => 1f;
    protected virtual float AnimationStart => attack.startTime;

    /// <summary>Krok w strone wroga, tylko w czasie zamachu.</summary>
    public virtual Vector3 LungeVelocity
    {
        get
        {
            if (attack == null || freeze > 0f || clock >= attack.hitTime || attack.hitTime <= attack.startTime) return Vector3.zero;
            if (target != null && FlatTo(target).magnitude <= KeepDistance) return Vector3.zero;

            return direction * (attack.lunge * speed / (attack.hitTime - attack.startTime));
        }
    }

    public void Tick(bool pressed, bool held, Vector3 wantedDirection, bool wantsToMove)
    {
        if (!CanUse)
        {
            Cancel();
            return;
        }

        ReadInput(pressed, held);
        if (attack != null) Advance(held, wantsToMove);

        bool ready = attack == null || clock >= attack.chainTime;
        if (request != Request.None && ready) Begin(wantedDirection);
    }

    /// <summary>Zapamietuje klikniecia, gdy cialo jest zajete czym innym (kopniak z bronia w rece).</summary>
    public void Listen(bool pressed, bool held)
    {
        ReadInput(pressed, held);
        // czeka tyle, ile trzeba, a nie tylko chwile
        requestedAt = Time.time;
    }

    public virtual void Cancel()
    {
        charging = false;
        request = Request.None;
        comboStep = -1;
        if (attack != null) End(false);
    }

    private void ReadInput(bool pressed, bool held)
    {
        if (pressed)
        {
            charging = true;
            pressedAt = Time.time;
        }

        if (charging && !held) Ask(Request.Light);
        else if (charging && Time.time - pressedAt >= HeavyHoldTime) Ask(Request.Heavy);

        if (request != Request.None && Time.time - requestedAt > RequestMemory) request = Request.None;
    }

    protected void Ask(Request wanted)
    {
        charging = false;
        request = wanted;
        requestedAt = Time.time;
    }

    private void Begin(Vector3 wantedDirection)
    {
        attack = Pick(request, comboStep >= 0 && (attack != null || Time.time - lastEnd <= ComboMemory));
        request = Request.None;
        if (attack == null) return;

        Aim(wantedDirection);
        attack = Adjust(attack);
        clock = attack.startTime;
        freeze = 0f;
        hitDone = false;
        bool tired = stamina != null && !stamina.Spend(attack.staminaCost);
        speed = attack.speed * SkillSpeed * (tired ? stamina.TiredSpeed : 1f);
        strength = tired ? stamina.TiredStrength : 1f;

        animatorFacade.PlayMeleeState(attack.animatorState, AnimationStart, speed, BlendIn);
        OnBegin();
    }

    /// <summary>Wybiera cios. Continues = to dalszy ciag serii.</summary>
    protected virtual MeleeAttack Pick(Request wanted, bool continues)
    {
        MeleeWeaponTypeSO type = core.MeleeType;
        if (wanted == Request.Heavy)
        {
            comboStep = -1;
            return type.heavyAttack;
        }

        comboStep = continues ? (comboStep + 1) % type.combo.Length : 0;
        return type.combo[comboStep];
    }

    /// <summary>Ostatnia zmiana ciosu, gdy cel jest juz znany.</summary>
    protected virtual MeleeAttack Adjust(MeleeAttack picked) => picked;

    protected virtual void OnBegin() => core.HeldMeleeWeapon.PlaySwing(attack.heavy);

    protected virtual int Hit(float hitStrength) => core.DirectMeleeHit(attack, hitStrength);

    protected virtual void PlayEnd(bool moving) => animatorFacade.EndMeleeState(moving, BlendOut);

    private void Advance(bool held, bool wantsToMove)
    {
        if (freeze > 0f)
        {
            freeze -= Time.deltaTime;
            return;
        }

        clock += Time.deltaTime * speed;

        if (!hitDone && clock >= attack.hitTime)
        {
            hitDone = true;
            int count = Hit(strength);
            if (count > 0)
            {
                freeze = attack.hitStop;
                animatorFacade.Freeze(attack.hitStop);
                OnHit?.Invoke(attack, count);
            }
        }

        if (clock < attack.chainTime || request != Request.None) return;
        if (clock < attack.endTime && !wantsToMove) return;

        End(wantsToMove);
        // przycisk dalej trzymany: kolejny mocny cios
        if (held && !charging)
        {
            charging = true;
            pressedAt = Time.time;
        }
    }

    private void End(bool moving)
    {
        attack = null;
        target = null;
        lastEnd = Time.time;
        PlayEnd(moving);
    }

    /// <summary>Lekkie dociaganie: cios idzie w najblizszego wroga w strone, w ktora gracz bije.</summary>
    private void Aim(Vector3 wantedDirection)
    {
        direction = wantedDirection;
        target = null;

        float best = float.MaxValue;
        float radius = attack.reach + attack.lunge + AssistExtraReach;
        int count = Physics.OverlapSphereNonAlloc(
            core.transform.position + Vector3.up, radius, nearby, TargetMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            if (!core.IsMeleeEnemy(nearby[i], out Health enemy)) continue;

            Vector3 toEnemy = FlatTo(enemy.transform);
            float angle = Vector3.Angle(wantedDirection, toEnemy);
            if (angle > AssistAngle || toEnemy.magnitude > radius) continue;

            float score = toEnemy.magnitude + angle / 60f;
            if (score >= best) continue;

            best = score;
            target = enemy.transform;
            if (toEnemy.sqrMagnitude > 0.01f) direction = toEnemy.normalized;
        }
    }

    protected Vector3 FlatTo(Transform other)
    {
        Vector3 to = other.position - core.transform.position;
        to.y = 0f;
        return to;
    }
}
