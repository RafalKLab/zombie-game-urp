using System;
using UnityEngine;

/// <summary>
/// Ciche zabojstwo gracza: w kucaniu, z bronia biala w rece, za plecami wroga, ktory go nie widzi.
/// Zawsze zabija. Animacja i czasy sa w MeleeWeaponTypeSO, pole Stealth.
/// </summary>
public class PlayerStealthKill
{
    private const float Reach = 1.9f;
    private const float MaxHeightDifference = 0.8f;
    // o tyle stopni mozna sie odchylic od linii dokladnie za plecami
    private const float BackAngle = 75f;
    private const float ViewAngle = 65f;
    private const float ApproachSpeed = 4f;
    private const float BlendIn = 0.12f;
    private const float BlendOut = 0.25f;

    private static readonly Collider[] nearby = new Collider[64];
    private static readonly int wallMask = LayerMask.GetMask("Environment");

    private readonly CharacterCore core;
    private readonly CharacterAnimatorFacade animatorFacade;

    private IStealthVictim victim;
    private Transform victimBody;
    private StealthAttack attack;
    private float clock;
    private bool hitDone;
    private Vector3 direction;
    private Vector3 spot;

    public event Action<StealthAttack> OnHit;

    public PlayerStealthKill(CharacterCore core, CharacterAnimatorFacade animatorFacade)
    {
        this.core = core;
        this.animatorFacade = animatorFacade;
    }

    public bool IsActive => attack != null;
    public Quaternion Facing => Quaternion.LookRotation(direction);

    /// <summary>Dojscie na miejsce za ofiara, tylko przed ciosem.</summary>
    public Vector3 Velocity
    {
        get
        {
            if (attack == null || hitDone) return Vector3.zero;

            Vector3 missing = spot - core.transform.position;
            missing.y = 0f;
            return Vector3.ClampMagnitude(missing * 12f, ApproachSpeed);
        }
    }

    /// <summary>Czy jest kogo zabic: najblizszy wrog odwrocony plecami, w strone, w ktora patrzy gracz.</summary>
    public bool HasVictim(Vector3 view) => TryFindVictim(view, out _, out _);

    public bool TryStart(Vector3 view)
    {
        if (IsActive || !TryFindVictim(view, out IStealthVictim found, out Transform body)) return false;

        victim = found;
        victimBody = body;
        attack = core.MeleeType.stealth;
        clock = attack.startTime;
        hitDone = false;

        Vector3 toVictim = FlatTo(body);
        direction = toVictim.sqrMagnitude > 0.01f ? toVictim.normalized : body.forward;
        spot = body.position - direction * attack.distance;

        victim.HoldForStealth(true);
        animatorFacade.PlayMeleeState(attack.animatorState, attack.startTime, attack.speed, BlendIn);
        return true;
    }

    public void Tick()
    {
        if (attack == null) return;

        clock += Time.deltaTime * attack.speed;

        if (!hitDone && clock >= attack.hitTime)
        {
            hitDone = true;
            Hit();
        }

        if (clock >= attack.endTime) End();
    }

    /// <summary>Przerwane, np. inny zombie uderzyl gracza. Niezabita ofiara jest znowu wolna.</summary>
    public void Cancel()
    {
        if (attack == null) return;

        if (!hitDone && victimBody != null) victim.HoldForStealth(false);
        End();
    }

    private void Hit()
    {
        // ofiara mogla w tym czasie zniknac albo zginac od kogos innego
        if (victimBody == null) return;

        MeleeWeaponTypeSO type = core.MeleeType;
        Animator body = victimBody.GetComponentInChildren<Animator>();
        Transform head = body != null && body.isHuman ? body.GetBoneTransform(HumanBodyBones.Head) : null;
        Vector3 wound = head != null ? head.position : victimBody.position + Vector3.up * 1.5f;

        victim.KillByStealth(attack.victimFallStart);
        CharacterExperience.CreditKills(core, 1, SkillType.Fighting);

        if (core.HeldMeleeWeapon != null) core.HeldMeleeWeapon.PlayHitFleshSound(true);
        if (type != null && type.effects != null)
        {
            type.effects.PlayBlood(wound, direction, 1.3f);
            type.effects.PlayBlood(wound, -direction, 0.7f);
        }

        OnHit?.Invoke(attack);
    }

    private void End()
    {
        attack = null;
        victim = null;
        victimBody = null;
        animatorFacade.EndMeleeState(false, BlendOut);
    }

    private bool TryFindVictim(Vector3 view, out IStealthVictim found, out Transform body)
    {
        found = null;
        body = null;
        if (!core.IsMeleeInHand || core.IsMeleeChanging || core.MeleeType == null) return false;

        float best = float.MaxValue;
        Vector3 chest = core.transform.position + Vector3.up;
        int count = Physics.OverlapSphereNonAlloc(chest, Reach + 0.5f, nearby, core.MeleeType.targetableMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            if (!core.IsMeleeEnemy(nearby[i], out Health enemy) || enemy.transform == body) continue;
            if (!enemy.TryGetComponent(out IStealthVictim candidate) || !candidate.CanBeStealthKilledBy(core)) continue;

            Vector3 toEnemy = FlatTo(enemy.transform);
            float distance = toEnemy.magnitude;
            if (distance > Reach || distance >= best) continue;
            if (Mathf.Abs(enemy.transform.position.y - core.transform.position.y) > MaxHeightDifference) continue;
            if (Vector3.Angle(enemy.transform.forward, toEnemy) > BackAngle) continue;
            if (Vector3.Angle(view, toEnemy) > ViewAngle) continue;
            if (Physics.Linecast(chest, enemy.transform.position + Vector3.up, wallMask, QueryTriggerInteraction.Ignore)) continue;

            best = distance;
            found = candidate;
            body = enemy.transform;
        }

        return found != null;
    }

    private Vector3 FlatTo(Transform other)
    {
        Vector3 to = other.position - core.transform.position;
        to.y = 0f;
        return to;
    }
}
