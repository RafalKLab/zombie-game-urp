using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Glowa do walki ludzi sterowanych przez AI. Najpierw liczy, ilu jest wrogow, a dopiero potem walczy:
/// jednego zombie zalatwia bronia biala, do grupy strzela, a gdy nie ma szans albo jest ranny, ucieka do domu.
/// Bije tymi samymi ciosami i blokiem co gracz (PlayerMeleeCombat, PlayerUnarmedCombat, PlayerMeleeDefense).
/// Ruch i ciosy sa w CharacterFighterMoves, a bron w CharacterFighterWeapons. Wartownik na wiezy ma wlasny CharacterGuard.
/// </summary>
public partial class CharacterFighter : MonoBehaviour
{
    public enum Plan { Hold, Melee, Shoot, Flee, Safe }

    // kto odpoczywa, rusza dopiero wtedy, gdy zombie kogos goni albo jest tuz obok
    private const float HuntedNotice = 10f;
    private const float CloseNotice = 6f;
    private const float DefendNotice = 14f;
    // wieksze od Notice, zeby walka nie zaczynala sie i nie konczyla na zmiane
    private const float KeepNotice = 4f;
    private const float CalmTime = 3f;
    // tylu zombie wokol liczy, gdy ocenia szanse, a tylu, gdy oszczedza amunicje
    private const float DangerRange = 10f;
    private const float AmmoRange = 25f;
    private const float AllyRange = 8f;
    private const float AllyInDanger = 3.5f;
    // kto juz ruszyl na pomoc, nie rozmysla sie po pol sekundy
    private const float HelpTime = 4f;
    // tak daleko od swojego miejsca idzie za wrogiem
    private const float Leash = 6f;
    private const float WoundedHealth = 0.35f;
    private const float RecoveredHealth = 0.5f;
    private const int GunBonus = 5;
    // w ucieczce liczy tylko tych, ktorzy go doganiaja: rozciagnieta grupe bije po kolei
    private const float ChaseRange = 4.5f;
    private const float TurnBackRange = 8f;
    private const float ThinkInterval = 0.25f;

    private static readonly List<ZombieAi> zombies = new();
    private static readonly List<CharacterCore> people = new();
    private static float nextLook = -1f;

    private CharacterCore core;
    private CharacterAnimatorFacade animatorFacade;
    private CharacterStamina stamina;
    private CharacterSkills skills;
    private Health health;

    private readonly List<ZombieAi> threats = new();
    private Vector3 anchor;
    private bool defending;
    private bool wounded;
    private float nextThink;
    private float nextNotice;
    private float lastThreat;
    private float helpsUntil;
    private ZombieAi target;
    private Health targetHealth;

    public Plan CurrentPlan { get; private set; }
    public bool IsActive { get; private set; }
    private int Level => skills != null ? skills.GetLevel(SkillType.Fighting) : 1;
    private float Skill => (Level - 1f) / 9f;

    private void Awake()
    {
        core = GetComponent<CharacterCore>();
        animatorFacade = GetComponent<CharacterAnimatorFacade>();
        stamina = GetComponent<CharacterStamina>();
        skills = GetComponent<CharacterSkills>();
        health = GetComponent<Health>();
    }

    // ===== Kiedy walczyc =====

    /// <summary>Czy zostawic to, co robi, i zajac sie zombie.</summary>
    public bool ShouldFight(bool isDefending)
    {
        if (Time.time < nextNotice) return false;
        nextNotice = Time.time + ThinkInterval;

        Look();
        // do domu zombie nie wejda, wiec odpoczywajacy nie wybiega z niego do bojki
        if (!isDefending && HouseArea.IsInside(transform.position)) return false;
        return IsAnyoneDangerous(isDefending, 0f);
    }

    /// <summary>Pilnujacy z bronia biala nie strzela do pojedynczego zombie, poczeka na niego z toporem.</summary>
    public bool SavesAmmo()
    {
        Look();
        return core.GetCarriedMelee() != null && CountThreats(AmmoRange) <= 1;
    }

    public void Begin(bool isDefending, Vector3 place)
    {
        if (IsActive) return;

        IsActive = true;
        defending = isDefending;
        anchor = isDefending ? place : transform.position;
        lastThreat = Time.time;
        nextThink = 0f;
        helpsUntil = 0f;
        CurrentPlan = Plan.Hold;
        core.SetFighting(true);
        TakeBody();
    }

    /// <summary>Nowy rozkaz w czasie walki zmienia tylko miejsce, ktorego pilnuje.</summary>
    public void MoveAnchor(bool isDefending, Vector3 place)
    {
        defending = isDefending;
        if (isDefending) anchor = place;
    }

    public void End()
    {
        if (!IsActive) return;

        IsActive = false;
        target = null;
        targetHealth = null;
        ReleaseBody();
        core.SetFighting(false);
    }

    private void OnDisable() => End();

    /// <summary>Jedna klatka walki. False, gdy jest juz po wszystkim i bron wrocila na miejsce.</summary>
    public bool Tick()
    {
        if (core.IsDead) return false;

        Look();
        if (IsAnyoneDangerous(defending, KeepNotice)) lastThreat = Time.time;
        bool over = Time.time - lastThreat > CalmTime;

        if (!over && Time.time >= nextThink)
        {
            nextThink = Time.time + ThinkInterval;
            Think();
        }
        if (over && !IsBusyFighting)
        {
            StandStill();
            return !PutWeaponsAway();
        }

        Act();
        return true;
    }

    private static void Look()
    {
        // jedno szukanie na wszystkich ludzi
        if (Time.time < nextLook && Time.time > nextLook - 1f) return;

        nextLook = Time.time + ThinkInterval;
        zombies.Clear();
        zombies.AddRange(FindObjectsByType<ZombieAi>(FindObjectsSortMode.None));
        people.Clear();
        foreach (PlayableCharacter person in FindObjectsByType<PlayableCharacter>(FindObjectsSortMode.None))
            people.Add(person.GetCharacterCore());
    }

    private bool IsAnyoneDangerous(bool isDefending, float margin)
    {
        foreach (ZombieAi zombie in zombies)
        {
            if (zombie == null || !zombie.IsThreat) continue;

            float distance = FlatDistance(zombie.transform);
            if (isDefending && distance <= DefendNotice + margin) return true;
            if (distance <= CloseNotice + margin * 0.5f || (distance <= HuntedNotice + margin && zombie.IsHuntingAnyone)) return true;
        }
        return false;
    }

    private int CountThreats(float range)
    {
        int count = 0;
        foreach (ZombieAi zombie in zombies)
            if (zombie != null && zombie.IsThreat && FlatDistance(zombie.transform) <= range) count++;
        return count;
    }

    // ===== Co robic =====

    private void Think()
    {
        threats.Clear();
        foreach (ZombieAi zombie in zombies)
            if (zombie != null && zombie.IsThreat && FlatDistance(zombie.transform) <= AmmoRange) threats.Add(zombie);
        threats.Sort((a, b) => FlatDistance(a.transform).CompareTo(FlatDistance(b.transform)));

        float part = health.GetNormalizedHealth();
        wounded = part < WoundedHealth || (wounded && part < RecoveredHealth);
        int danger = threats.FindAll(zombie => FlatDistance(zombie.transform) <= DangerRange).Count;
        bool guns = ChooseWeapon();

        int strength = CountStrength(guns);
        bool outnumbered = danger > strength;
        // kto ma bron palna, strzela, dopoki go nie otocza. Bez broni palnej i bez domu, do ktorego mozna wbiec, wiec odgryza sie, gdy tylko jest szansa
        if (outnumbered && !wounded && (guns || !TryFindHouse(out _)))
        {
            float range = guns || CurrentPlan != Plan.Flee ? ChaseRange : TurnBackRange;
            int close = threats.FindAll(zombie => FlatDistance(zombie.transform) <= range).Count;
            outnumbered = guns ? close > strength + 1 : CurrentPlan == Plan.Flee ? close > strength || close == 0 : close > strength + 1;
        }
        bool leaves = danger > 0 && (outnumbered || (wounded && !IsFriendInDanger()));
        if (leaves || (CurrentPlan is Plan.Flee or Plan.Safe && threats.Count > 0 && (outnumbered || (wounded && !IsFriendInDanger()))))
        {
            PlanEscape(guns);
            return;
        }

        PickTarget(guns);
        CurrentPlan = target == null ? Plan.Hold : guns ? Plan.Shoot : Plan.Melee;
    }

    /// <summary>Z iloma zombie naraz poradzi sobie on i ci, ktorzy stoja obok.</summary>
    private int CountStrength(bool guns)
    {
        int strength = OwnStrength + (guns ? GunBonus : 0);
        foreach (CharacterCore person in people)
            if (IsFriend(person) && FlatDistance(person.transform) <= AllyRange)
                strength += person.TryGetComponent(out CharacterFighter fighter) ? fighter.OwnStrength : 1;
        return strength;
    }

    private int OwnStrength
    {
        get
        {
            int strength = Level >= 8 ? 3 : Level >= 4 ? 2 : 1;
            return core.GetCarriedMelee() == null ? Mathf.Max(1, strength - 1) : strength;
        }
    }

    private bool IsFriend(CharacterCore person) =>
        person != null && person != core && !person.IsDead && !person.IsOccupied
        && !person.GetComponent<AiTarget>().IsHidden && !HouseArea.IsInside(person.transform.position);

    /// <summary>Ranny zostaje dla kogos, kto ma zombie przy sobie.</summary>
    private bool IsFriendInDanger()
    {
        if (Time.time < helpsUntil) return true;

        foreach (CharacterCore person in people)
        {
            if (!IsFriend(person) || FlatDistance(person.transform) > AllyRange) continue;
            // z dwoch rannych zostaje ten w lepszym stanie
            float part = person.GetNormalizedHealth();
            if (part < WoundedHealth && part >= health.GetNormalizedHealth()) continue;

            foreach (ZombieAi zombie in threats)
                if (zombie.IsHunting(person.transform) && Vector3.Distance(zombie.transform.position, person.transform.position) <= AllyInDanger)
                {
                    helpsUntil = Time.time + HelpTime;
                    return true;
                }
        }
        return false;
    }

    private void PickTarget(bool guns)
    {
        ZombieAi best = null;
        float bestCost = float.MaxValue;
        foreach (ZombieAi zombie in threats)
        {
            float distance = FlatDistance(zombie.transform);
            // za zombie nie chodzi daleko, chyba ze ono samo juz tu jest
            bool inReach = Vector3.Distance(zombie.transform.position, anchor) <= Leash || distance <= 2.5f;
            if (!guns && !inReach) continue;

            float cost = distance;
            // zasloniety przez innego zombie dalej jest celem, ale gorszym
            if (guns && !core.CanSee(zombie.GetComponent<AiTarget>())) cost += 20f;
            if (zombie.IsHunting(transform)) cost -= 1f;
            // nie skacze miedzy celami
            if (zombie == target) cost -= 0.8f;
            // lezacego latwo dobic, ale nie wtedy, gdy obok stoi drugi
            if (zombie.IsDown && threats.Count > 1) cost += 1f;
            if (cost >= bestCost) continue;

            bestCost = cost;
            best = zombie;
        }
        target = best;
        targetHealth = best != null ? best.GetComponent<Health>() : null;
    }

    private bool HasTarget => target != null && targetHealth != null && !targetHealth.IsDead;
    private ZombieAi Nearest => threats.Find(zombie => zombie != null && zombie.IsThreat);

    private Vector3 FlatTo(Transform other)
    {
        Vector3 to = other.position - transform.position;
        to.y = 0f;
        return to;
    }

    private float FlatDistance(Transform other) => FlatTo(other).magnitude;
}
