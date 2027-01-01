using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

/// <summary>Czesc CharacterFighter: ruch, ciosy, blok i ucieczka.</summary>
public partial class CharacterFighter
{
    private const float RunSpeed = 4.5f;
    // przerazony czlowiek jest troche szybszy od zombie, dopoki ma kondycje
    private const float FleeSpeed = 5.8f;
    private const float Acceleration = 30f;
    private const float TurnSpeed = 540f;
    private const float RepathInterval = 0.25f;

    // z tej odleglosci zaczyna cios, sam doskok jest juz w ciosie
    private const float StrikeDistance = 1.9f;
    private const float FistDistance = 1.7f;
    private const float WalkInDistance = 3f;
    // tyle przed trafieniem podnosi zaslone, a idealny blok jest dopiero w ostatniej chwili
    private const float BlockLead = 0.4f;
    private const float ParryLead = 0.14f;
    private const float BlockTail = 0.2f;
    private const float BlockStepBack = 0.8f;
    private const int ParryLevel = 5;
    private const int HeavyLevel = 4;
    private const int KickLevel = 3;
    private const float HeavyHold = 0.3f;
    private const float MinStamina = 15f;

    private const float HouseSearch = 60f;
    private const float DeepEnough = 3f;
    private const float CorneredDistance = 1.5f;
    private const float FleeStep = 9f;
    // zanim ucieknie do domu, strzela, dopoki zombie sa dalej niz tyle
    private const float ShootWhileFleeing = 6f;

    private class Reaction
    {
        public bool blocks;
        public bool parries;
        public bool interrupts;
    }

    private readonly Dictionary<ZombieAi, Reaction> reactions = new();
    private static NavMeshPath path;

    private PlayerMeleeCombat combat;
    private PlayerUnarmedCombat unarmed;
    private PlayerMeleeDefense defense;
    private Func<MeleeStrike, MeleeStrikeResult> defender;
    private Vector3 velocity;
    private bool runsPath;
    private float nextRepath;
    private int strikesLeft;
    private float restUntil;
    private float heavyUntil;
    private bool wasBlocking;
    private float blockUntil;
    private Vector3 escapePoint;
    private float escapeCheck;
    private bool houseFound;
    private Vector3 housePoint;

    private bool Attacking => combat.IsAttacking || unarmed.IsAttacking;
    private bool IsBusyFighting => Attacking || defense.IsStunned;

    private void TakeBody()
    {
        if (combat == null)
        {
            combat = new PlayerMeleeCombat(core, animatorFacade);
            unarmed = new PlayerUnarmedCombat(core, animatorFacade);
            defense = new PlayerMeleeDefense(core, animatorFacade);
            defense.OnStunned += () =>
            {
                combat.Cancel();
                unarmed.Yield();
            };
        }
        defender = defense.Receive;
        core.MeleeDefender = defender;
        velocity = Vector3.zero;
        runsPath = false;
        gunRaised = core.IsAimModeEnabled();
        reactions.Clear();
        strikesLeft = 0;
        restUntil = 0f;
        escapeCheck = 0f;
        houseFound = false;
    }

    private void ReleaseBody()
    {
        // gracz, ktory przejal cialo, ma juz wlasny blok
        if (core.MeleeDefender == defender) core.MeleeDefender = null;
        if (!core.IsDead && gameObject.activeInHierarchy)
        {
            combat.Cancel();
            unarmed.Cancel();
            defense.Stop();
            animatorFacade.SetAimPitch(0f);
            animatorFacade.SetPlayerRun(false, false, false);
        }
    }

    private void Act()
    {
        if (CurrentPlan != Plan.Flee) core.SlipThroughCrowd(false);
        UpdateHands();
        bool wantsBlock = CurrentPlan != Plan.Safe && !(CurrentPlan == Plan.Flee && !IsCornered) && WantsBlock();
        if (wantsBlock && !wasBlocking && defense.CanBlock)
        {
            combat.Cancel();
            unarmed.Cancel();
        }
        defense.ViewYaw = transform.eulerAngles.y;
        defense.Tick(wantsBlock && !wasBlocking, wantsBlock, Attacking);
        wasBlocking = wantsBlock;

        if (defense.IsStunned)
        {
            Strike(false, false, false);
            Move(Vector3.zero);
        }
        else if (defense.IsBlocking) Block();
        else if (CurrentPlan == Plan.Melee || (CurrentPlan == Plan.Flee && IsCornered)) Melee();
        else
        {
            if (Attacking) Melee();
            else if (CurrentPlan == Plan.Shoot) Shoot();
            else if (CurrentPlan == Plan.Safe && CanShootFromInside) Shoot();
            else if (CurrentPlan == Plan.Flee) Flee();
            else Hold();
        }

        bool sprinting = runsPath && velocityOnPath > RunSpeed + 0.5f;
        bool running = !Attacking && !defense.IsBlocking && !defense.IsStunned && !gunRaised && core.Velocity.magnitude > 0.5f;
        animatorFacade.SetPlayerRun(running, core.IsRangedInHand && core.HasRangedOfType(WeaponType.Rifle), running && sprinting);
        if (CurrentPlan != Plan.Shoot && !(CurrentPlan == Plan.Safe && CanShootFromInside) && gunRaised) LowerGun(false);
    }

    // ===== Ruch =====

    private float velocityOnPath;

    private void Move(Vector3 wantedVelocity)
    {
        if (runsPath)
        {
            runsPath = false;
            velocity = core.Velocity;
            core.ResetPath();
        }
        velocity = Vector3.MoveTowards(velocity, wantedVelocity, Acceleration * Time.deltaTime);
        core.DirectMove(velocity + defense.PushVelocity);
    }

    private void StandStill() => Move(Vector3.zero);

    private void RunTo(Vector3 point, float speed)
    {
        velocityOnPath = speed;
        if (!runsPath || Time.time >= nextRepath)
        {
            runsPath = true;
            nextRepath = Time.time + RepathInterval;
            core.FightRun(point, speed);
        }
        Face(core.Velocity);
    }

    private void Face(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.04f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), TurnSpeed * Time.deltaTime);
    }

    /// <summary>Stoi na swoim miejscu z bronia gotowa i pilnuje najblizszego.</summary>
    private void Hold()
    {
        ReloadWhenQuiet();
        Vector3 back = anchor - transform.position;
        back.y = 0f;
        if (CurrentPlan == Plan.Hold && back.magnitude > (runsPath ? 0.8f : 2f))
        {
            RunTo(anchor, RunSpeed);
            return;
        }
        StandStill();
        if (Nearest != null) Face(FlatTo(Nearest.transform));
    }

    // ===== Wrecz =====

    private void Melee()
    {
        ZombieAi enemy = CurrentPlan == Plan.Flee ? Nearest : target;
        if (enemy == null || !enemy.IsThreat)
        {
            Strike(false, false, false);
            if (Attacking) MoveWithStrike();
            else StandStill();
            return;
        }

        Vector3 to = FlatTo(enemy.transform);
        bool fists = !core.IsMeleeInHand;
        // karabin w rece i zombie przy twarzy: kopniak, zanim zdazy schowac bron
        bool armed = HandsReady || (wanted == Held.Gun);
        bool inReach = to.magnitude <= (fists ? FistDistance : StrikeDistance);

        bool press = false, kick = false;
        bool chains = !Attacking || (fists ? unarmed.CanChain : combat.CanChain);
        if (armed && inReach && chains && Time.time >= restUntil && Time.time >= heavyUntil && stamina.Current > MinStamina)
        {
            if (strikesLeft <= 0) strikesLeft = PickStrikes();
            press = true;
            strikesLeft--;
            if (Level >= KickLevel && !enemy.IsDown && Random.value < 0.08f + 0.12f * Skill)
            {
                kick = true;
                press = false;
            }
            else if (Level >= HeavyLevel && strikesLeft == 0 && Random.value < 0.5f) heavyUntil = Time.time + HeavyHold;
            if (strikesLeft <= 0) restUntil = Time.time + Random.Range(0.7f, 1.3f) * Mathf.Lerp(1.5f, 0.6f, Skill);
        }

        bool held = Time.time < heavyUntil;
        Strike(press, held || (press && heavyUntil > Time.time), kick);
        if (Attacking)
        {
            MoveWithStrike();
            return;
        }

        Face(to);
        if (to.magnitude > WalkInDistance) RunTo(enemy.transform.position, RunSpeed);
        else if (!inReach) Move(to.normalized * RunSpeed * 0.7f);
        else StandStill();
    }

    private int PickStrikes() => Random.Range(1, Level >= 7 ? 5 : Level >= 4 ? 4 : 3);

    private void Strike(bool press, bool held, bool kick)
    {
        Vector3 direction = target != null && FlatTo(target.transform).sqrMagnitude > 0.01f ? FlatTo(target.transform).normalized : transform.forward;
        bool weapon = combat.CanUse;
        if (!combat.IsAttacking) unarmed.Tick(press, held, kick, !weapon && !core.IsRangedInHand, direction, false, false);
        if (weapon && !unarmed.IsAttacking) combat.Tick(press, held, direction, false);
    }

    private void MoveWithStrike()
    {
        PlayerMeleeCombat active = unarmed.IsAttacking ? unarmed : combat;
        Move(active.LungeVelocity);
        Face(active.Facing * Vector3.forward);
    }

    // ===== Blok =====

    /// <summary>Kazdy cios zombie to jeden rzut: czy w ogole go zauwazyl, i czy trafi z idealnym blokiem.</summary>
    private bool WantsBlock()
    {
        bool wants = Time.time < blockUntil;
        foreach (ZombieAi zombie in threats)
        {
            if (zombie == null) continue;

            float time = zombie.GetTimeToHit(transform);
            if (float.IsInfinity(time))
            {
                reactions.Remove(zombie);
                continue;
            }
            if (!reactions.TryGetValue(zombie, out Reaction reaction))
            {
                reaction = new Reaction
                {
                    blocks = Random.value < Mathf.Lerp(0.3f, 0.9f, Skill),
                    parries = Level >= ParryLevel && Random.value < Mathf.Lerp(0.1f, 0.45f, (Level - ParryLevel) / 5f),
                    interrupts = Random.value < Mathf.Lerp(0.1f, 0.8f, Skill),
                };
                reactions.Add(zombie, reaction);
            }

            if (!reaction.blocks || FlatDistance(zombie.transform) > 3f || time > (reaction.parries ? ParryLead : BlockLead)) continue;
            if (Attacking && !reaction.interrupts || stamina.Current < MinStamina) continue;

            blockUntil = Time.time + time + BlockTail;
            wants = true;
            blockFacing = zombie;
        }
        return wants;
    }

    private ZombieAi blockFacing;

    private void Block()
    {
        animatorFacade.HoldGuard(!core.IsMeleeInHand);
        Strike(false, false, false);
        Vector3 to = blockFacing != null ? FlatTo(blockFacing.transform) : transform.forward;
        Face(to);
        Move(-to.normalized * BlockStepBack);
        // zaraz po bloku oddaje
        restUntil = 0f;
    }

    // ===== Ucieczka =====

    private bool IsCornered => Nearest != null && FlatDistance(Nearest.transform) < CorneredDistance && Nearest.IsHunting(transform)
        && (core.Velocity.magnitude < 1f || Attacking);

    private void PlanEscape(bool guns)
    {
        target = Nearest;
        targetHealth = target != null ? target.GetComponent<Health>() : null;
        if (HouseArea.IsInside(transform.position) && Vector3.Distance(transform.position, escapePoint) < 1f)
        {
            CurrentPlan = Plan.Safe;
            return;
        }

        bool hasHouse = TryFindHouse(out Vector3 house);
        if (guns && !wounded && Nearest != null && FlatDistance(Nearest.transform) > ShootWhileFleeing && core.CanSee(Nearest.GetComponent<AiTarget>()))
        {
            CurrentPlan = Plan.Shoot;
            return;
        }

        bool starts = CurrentPlan != Plan.Flee;
        CurrentPlan = Plan.Flee;
        if (hasHouse) escapePoint = house;
        else if (starts || Vector3.Distance(transform.position, escapePoint) < 2f) escapePoint = FindWayOut();
    }

    private bool TryFindHouse(out Vector3 point)
    {
        point = housePoint;
        int mask = HouseArea.Mask;
        if (mask == 0) return false;
        // raz wybranego miejsca nie zmienia w biegu
        if (Time.time < escapeCheck || (houseFound && CurrentPlan == Plan.Flee)) return houseFound;

        escapeCheck = Time.time + 2f;
        houseFound = false;
        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit hit, HouseSearch, mask)) return false;

        Vector3 inside = FindDeepInside(hit.position, mask);
        path ??= new NavMeshPath();
        if (!NavMesh.CalculatePath(transform.position, inside, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) return false;
        point = housePoint = inside;
        return houseFound = true;
    }

    /// <summary>Z dala od progu, zeby zombie nie wypchnely go z powrotem na dwor.</summary>
    private static Vector3 FindDeepInside(Vector3 start, int mask)
    {
        Vector3 best = start;
        float deepest = 0f;
        for (int i = 0; i < 24; i++)
        {
            Vector3 wanted = start + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * (1.5f * (1 + i / 8));
            if (!NavMesh.SamplePosition(wanted, out NavMeshHit hit, 0.7f, mask)) continue;

            float depth = NavMesh.SamplePosition(hit.position, out NavMeshHit outside, DeepEnough, ~mask) ? outside.distance : DeepEnough;
            // przy rownych wygrywa blizsze
            if (depth <= deepest + 0.2f) continue;

            deepest = depth;
            best = hit.position;
        }
        return best;
    }

    /// <summary>Bez domu: w strone, w ktorej jest najdalej do zombie, najchetniej do swoich.</summary>
    private Vector3 FindWayOut()
    {
        Vector3 best = transform.position;
        float bestScore = float.MinValue;
        for (int i = 0; i < 12; i++)
        {
            Vector3 wanted = transform.position + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * FleeStep;
            if (NavMesh.Raycast(transform.position, wanted, out NavMeshHit wall, NavMesh.AllAreas)) wanted = wall.position;

            float score = Vector3.Distance(transform.position, wanted) * 0.5f;
            float closest = float.MaxValue;
            foreach (ZombieAi zombie in threats) closest = Mathf.Min(closest, Vector3.Distance(zombie.transform.position, wanted));
            score += Mathf.Min(closest, 15f);
            foreach (CharacterCore person in people)
                if (IsFriend(person) && Vector3.Distance(person.transform.position, wanted) < AllyRange) score += 3f;
            if (score <= bestScore) continue;

            bestScore = score;
            best = wanted;
        }
        return best;
    }

    private void Flee()
    {
        core.SlipThroughCrowd(true);
        Strike(false, false, false);
        bool sprints = stamina.CanStartSprint || (velocityOnPath > RunSpeed && stamina.Current > 1f);
        if (sprints) stamina.DrainSprint();
        RunTo(escapePoint, sprints ? FleeSpeed : RunSpeed);
    }
}
