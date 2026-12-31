using System;
using UnityEngine;

/// <summary>
/// Obrona gracza: blok pod prawym przyciskiem, idealny blok (wcisniety tuz przed ciosem),
/// a po trafieniu krotkie ogluszenie i odepchniecie. Liczby bloku sa w MeleeWeaponTypeSO, a golych rak w UnarmedStyleSO.
/// </summary>
public class PlayerMeleeDefense
{
    // klikanie na oslep nie daje idealnego bloku
    private const float ParryRest = 0.6f;
    // po ogluszeniu chwila spokoju, zeby tlum nie trzymal gracza w miejscu
    private const float StunRest = 1.3f;
    private const float PushTime = 0.25f;
    private const float BlockedPush = 0.25f;

    private readonly CharacterCore core;
    private readonly CharacterAnimatorFacade animatorFacade;
    private readonly CharacterStamina stamina;
    private readonly CharacterSkills skills;

    private float raisedAt = -10f;
    private bool parryReady;
    // blok pekl: trzeba puscic i wcisnac jeszcze raz
    private bool broken;
    private bool blocksWithFists;

    private float stunTimer;
    private float noStunUntil;
    private Vector3 pushVelocity;
    private float pushTimer;

    /// <summary>Szarpniecie kamery: x = w bok, y = w gore, w stopniach.</summary>
    public event Action<Vector2> OnShake;
    public event Action OnStunned;

    public PlayerMeleeDefense(CharacterCore core, CharacterAnimatorFacade animatorFacade)
    {
        this.core = core;
        this.animatorFacade = animatorFacade;
        stamina = core.GetComponent<CharacterStamina>();
        skills = core.GetComponent<CharacterSkills>();
    }

    public bool IsBlocking { get; private set; }
    public bool IsStunned => stunTimer > 0f;
    public float ViewYaw { get; set; }

    /// <summary>Odepchniecie: na poczatku szybkie, na koncu wolne.</summary>
    public Vector3 PushVelocity => pushTimer > 0f ? pushVelocity * (2f * pushTimer / PushTime) : Vector3.zero;

    private static UnarmedStyleSO Fists => UnarmedStyleSO.Current;
    private bool HandsFree => !core.IsMeleeInHand && !core.IsRangedInHand && Fists != null;
    private MeleeBlock Block => HandsFree ? Fists.BlockAt(skills != null ? skills.GetLevel(SkillType.Fighting) : 1)
        : core.MeleeType != null ? core.MeleeType.block : null;

    public bool CanBlock => !IsStunned && (core.IsMeleeInHand || HandsFree) && !core.IsMeleeChanging && !core.IsRangedChanging
        && Block != null && Block.canBlock;

    public void Tick(bool pressed, bool held, bool attacking)
    {
        if (pushTimer > 0f) pushTimer -= Time.deltaTime;
        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
            {
                noStunUntil = Time.time + StunRest;
                animatorFacade.EndMeleeState(false, 0.2f);
            }
        }

        if (!held) broken = false;
        if (pressed)
        {
            parryReady = Time.time - raisedAt > ParryRest;
            raisedAt = Time.time;
        }

        SetBlocking(held && !broken && !attacking && CanBlock);
        if (IsBlocking && stamina != null) stamina.Drain(Block.holdCostPerSecond * Time.deltaTime);
    }

    public void Stop()
    {
        stunTimer = pushTimer = 0f;
        SetBlocking(false);
    }

    private void SetBlocking(bool blocking)
    {
        if (blocking == IsBlocking) return;

        IsBlocking = blocking;
        if (blocking) blocksWithFists = HandsFree;
        animatorFacade.SetMeleeBlock(blocking, blocksWithFists);
    }

    /// <summary>Wola to core, gdy dolatuje cios wroga.</summary>
    public MeleeStrikeResult Receive(MeleeStrike strike)
    {
        MeleeEffectsSO effects = core.MeleeType != null ? core.MeleeType.effects : Fists != null ? Fists.effects : null;
        Vector3 toAttacker = strike.attacker.position - core.transform.position;
        toAttacker.y = 0f;
        Vector3 contact = core.transform.position + Vector3.up * 1.25f + toAttacker.normalized * 0.45f;
        float side = UnityEngine.Random.value < 0.5f ? -1f : 1f;

        if (IsBlocking && IsInFront(toAttacker))
        {
            if (parryReady && Time.time - raisedAt <= Block.parryWindow)
            {
                if (effects != null) effects.PlayParry(contact, toAttacker);
                animatorFacade.PlayMeleeBlockHit(blocksWithFists);
                animatorFacade.Freeze(0.1f);
                OnShake?.Invoke(new Vector2(side * 0.8f, 0.8f));
                return MeleeStrikeResult.Parried;
            }

            if (stamina == null || stamina.Spend(strike.blockCost))
            {
                if (effects != null) effects.PlayBlock(contact);
                animatorFacade.PlayMeleeBlockHit(blocksWithFists);
                Push(strike.push.normalized * BlockedPush);
                OnShake?.Invoke(new Vector2(side * 0.5f, 0.3f));
                if (Block.damageThrough > 0f) core.TakeMeleeDamage(strike.damage * Block.damageThrough);
                return MeleeStrikeResult.Blocked;
            }

            broken = true;
            SetBlocking(false);
            strike.stun = Mathf.Max(strike.stun, Block.breakStun);
            noStunUntil = 0f;
            if (effects != null) effects.PlayBlock(contact);
        }

        if (effects != null) effects.PlayHurt(contact, strike.push.normalized);
        OnShake?.Invoke(new Vector2(side * 1.6f, 1.2f));
        core.TakeMeleeDamage(strike.damage);
        if (core.IsDead) return MeleeStrikeResult.Hit;

        if (strike.stun > 0f && !IsStunned && Time.time >= noStunUntil)
        {
            stunTimer = strike.stun;
            SetBlocking(false);
            OnStunned?.Invoke();
            Push(strike.push);
            animatorFacade.PlayHurt(core.transform.InverseTransformDirection(toAttacker.normalized), strike.stun);
        }
        else Push(strike.push * 0.4f);

        return MeleeStrikeResult.Hit;
    }

    private void Push(Vector3 push)
    {
        pushVelocity = push / PushTime;
        pushTimer = PushTime;
    }

    // liczy sie i cialo, i kamera: tuz po obrocie myszki cialo jeszcze dogania
    private bool IsInFront(Vector3 toAttacker)
    {
        Vector3 view = Quaternion.Euler(0f, ViewYaw, 0f) * Vector3.forward;
        float angle = Mathf.Min(Vector3.Angle(core.transform.forward, toAttacker), Vector3.Angle(view, toAttacker));
        return angle <= Block.arc * 0.5f;
    }
}
