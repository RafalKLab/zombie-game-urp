using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Kiedy ludzie ida spac i kiedy wstaja. Kazdy ma na kazda noc wlasne, losowe godziny.
/// Postac gracza nigdy nie kladzie sie sama. Gdy gracz ja odda, tez pojdzie spac, ale nie od razu.
/// </summary>
public class CommunitySleep : MonoBehaviour
{
    [Header("Hours")]
    [Tooltip("Najwczesniejsza godzina, o ktorej ktos idzie spac.")]
    [SerializeField, Range(12f, 24f)] private float bedFrom = 23f;
    [Tooltip("Ostatni klada sie najpozniej o tej godzinie (po polnocy).")]
    [SerializeField, Range(0f, 6f)] private float bedTo = 2f;
    [SerializeField, Range(4f, 12f)] private float wakeFrom = 6f;
    [SerializeField, Range(4f, 12f)] private float wakeTo = 7.5f;
    [Tooltip("Ile godzin gry po oddaniu postaci albo po alarmie ktos jeszcze nie spi (najmniej, najwiecej).")]
    [SerializeField] private Vector2 stayAwakeHours = new Vector2(0.5f, 1.5f);

    [Header("Rest")]
    [Tooltip("Ile zdrowia wraca przez godzine snu.")]
    [SerializeField, Min(0f)] private float healthPerHour = 8f;

    [Header("Alarm")]
    [Tooltip("Zombie blizej niz tyle metrow od spiacego budzi wszystkich.")]
    [SerializeField] private float wakeDistance = 12f;
    [Tooltip("Tyle sekund bez zombie w poblizu i ludzie wracaja do swoich spraw.")]
    [SerializeField] private float calmDownTime = 6f;

    private const float CheckInterval = 0.5f;
    private const float Noon = 12f;
    // ostatnie chwile przed pobudka nikt juz sie nie kladzie
    private const float ShortestSleep = 0.5f;
    private const float GuardDistance = 6f;
    private const float FarThreat = 10f;

    private class Plan
    {
        public float night = -1f;
        public float bed;
        public float wake;
        public bool wasPlayer;
        public bool alarmed;
        // od kiedy odsypia zmeczenie, takze w dzien; konczy, gdy jest wypoczety
        public float napFrom = float.MaxValue;
        public Vector3 guardPoint;
        public float damageTaken;
    }

    private readonly Dictionary<PlayableCharacter, Plan> plans = new();
    private NavMeshPath path;
    private float nextCheck;
    private float lastCheckHours;
    private float lastThreatTime;

    /// <summary>Godziny od poczatku gry, bez zerowania o polnocy.</summary>
    private static float Now => (DayNightManager.Instance.CurrentDay - 1) * 24f + DayNightManager.Instance.Hour;

    private void Awake() => path = new NavMeshPath();

    private void Update()
    {
        if (Time.time < nextCheck || DayNightManager.Instance == null || CommunityManager.Instance == null) return;
        nextCheck = Time.time + CheckInterval;

        float now = Now;
        float hoursPassed = Mathf.Max(0f, now - lastCheckHours);
        lastCheckHours = now;

        PlayableCharacter[] people = CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Where(person => person != null && !person.GetCharacterAi().IsDead).ToArray();

        UpdateAlarm(people, now);

        foreach (PlayableCharacter person in people)
        {
            CharacterAi ai = person.GetCharacterAi();
            Plan plan = GetPlan(person, now);

            CharacterFatigue fatigue = person.GetComponent<CharacterFatigue>();
            if (ai.IsAsleep) person.GetComponent<Health>().Heal(healthPerHour * hoursPassed);
            fatigue.Resting = ai.IsAsleep ? CharacterFatigue.RestType.InBed : CharacterFatigue.RestType.None;

            if (ai.IsAiSuspended)
            {
                plan.wasPlayer = true;
                continue;
            }
            if (plan.wasPlayer)
            {
                plan.wasPlayer = false;
                StayAwake(plan, now);
            }
            if (plan.alarmed) continue;

            UpdateNap(plan, fatigue, now);
            bool bedtime = now >= plan.napFrom
                || (now >= plan.bed && now < plan.wake - (ai.IsSleeping ? 0f : ShortestSleep));
            if (ai.IsSleeping && !bedtime) ai.CommandWakeUp();
            else if (!ai.IsSleeping && bedtime && ai.CanGoToBed && !TrySendToBed(person, ai) && ai.IsIdle)
            {
                // nie ma wolnego lozka: odpoczywa, ale wolniej
                fatigue.Resting = CharacterFatigue.RestType.WithoutBed;
            }
        }
    }

    private Plan GetPlan(PlayableCharacter person, float now)
    {
        if (!plans.TryGetValue(person, out Plan plan))
        {
            plan = new Plan { damageTaken = person.GetComponent<Health>().DamageTaken };
            plans.Add(person, plan);
        }

        // jedna noc liczy sie od poludnia do poludnia
        float night = Mathf.Floor((now - Noon) / 24f) * 24f + Noon;
        if (plan.night == night) return plan;

        plan.night = night;
        plan.bed = night + PickBedHour(person) - Noon;
        plan.wake = night + 24f - Noon + Random.Range(wakeFrom, wakeTo);
        return plan;
    }

    /// <summary>
    /// Godzina pojscia spac, po polnocy liczona dalej (25 = 1:00).
    /// Zmeczony moze polozyc sie wczesniej, patrz UpdateNap. Tu jest miejsce na mechaniki, ktore beda na to wplywac, np. rany.
    /// </summary>
    private float PickBedHour(PlayableCharacter person) => Random.Range(bedFrom, bedTo + 24f);

    /// <summary>Po nocnej warcie: od razu odsypia tyle godzin, a przy zerze juz sie nie kladzie.</summary>
    public void SetNap(PlayableCharacter person, float hours)
    {
        Plan plan = GetPlan(person, Now);
        plan.bed = Now;
        plan.wake = Now + hours;
    }

    private void StayAwake(Plan plan, float now)
    {
        plan.bed = Mathf.Max(plan.bed, now + Random.Range(stayAwakeHours.x, stayAwakeHours.y));
        plan.napFrom = float.MaxValue;
    }

    /// <summary>Zmeczony idzie spac o dowolnej porze, im bardziej zmeczony, tym szybciej, i wstaje dopiero wypoczety.</summary>
    private static void UpdateNap(Plan plan, CharacterFatigue fatigue, float now)
    {
        if (plan.napFrom == float.MaxValue)
        {
            if (fatigue.Level == FatigueLevel.Rested) return;

            Vector2 delay = fatigue.Stage.goesToBedAfter;
            plan.napFrom = now + Random.Range(delay.x, delay.y);
        }
        else if (fatigue.HoursAwake <= 0f) plan.napFrom = float.MaxValue;
    }

    private bool TrySendToBed(PlayableCharacter person, CharacterAi ai)
    {
        SleepSpot best = null;
        float bestCost = float.MaxValue;
        foreach (SleepSpot spot in SleepSpot.All)
        {
            if (spot.User != null) continue;
            if (!spot.TryGetStandPoint(person.GetCharacterCore().StandingPosition, path, out _, out _, out float cost)) continue;

            // podloga na koncu, gorne lozko, gdy dolne sa zajete
            if (spot.Entry == SleepSpot.EntryType.Floor) cost += 40f;
            else if (spot.Entry == SleepSpot.EntryType.Ladder) cost += 15f;
            if (cost >= bestCost) continue;

            best = spot;
            bestCost = cost;
        }

        if (best != null) ai.CommandSleep(best);
        return best != null;
    }

    // ===== Alarm =====

    private void UpdateAlarm(PlayableCharacter[] people, float now)
    {
        bool anyoneInvolved = false;
        bool hurtInBed = false;
        foreach (PlayableCharacter person in people)
        {
            Plan plan = GetPlan(person, now);
            CharacterAi ai = person.GetCharacterAi();
            float damageTaken = person.GetComponent<Health>().DamageTaken;

            // przejety przez gracza sam decyduje, co robi
            if (ai.IsAiSuspended) plan.alarmed = false;
            if (ai.IsSleeping || plan.alarmed) anyoneInvolved = true;
            if (ai.IsSleeping && damageTaken > plan.damageTaken) hurtInBed = true;
            plan.damageTaken = damageTaken;
        }
        if (!anyoneInvolved) return;

        ZombieAi[] zombies = FindObjectsByType<ZombieAi>(FindObjectsSortMode.None)
            .Where(zombie => !zombie.GetComponent<Health>().IsDead).ToArray();

        bool danger = hurtInBed;
        foreach (PlayableCharacter person in people)
        {
            CharacterAi ai = person.GetCharacterAi();
            Plan plan = plans[person];
            // juz obudzeni pilnuja troche dalej, zeby zombie na granicy nie budzilo co chwile
            float distance = plan.alarmed ? wakeDistance * 1.5f : wakeDistance;
            // do domu zombie nie wejda, wiec tam spi sie dalej
            bool safe = HouseArea.IsInside(person.GetCharacterCore().StandingPosition);
            if (!safe && (ai.IsSleeping || plan.alarmed) && FindClosest(zombies, person.transform.position, distance) != null) danger = true;
        }
        if (danger) lastThreatTime = Time.time;

        foreach (PlayableCharacter person in people)
        {
            CharacterAi ai = person.GetCharacterAi();
            Plan plan = plans[person];

            if (danger && ai.IsSleeping)
            {
                plan.alarmed = true;
                Guard(person, plan, FindClosest(zombies, person.transform.position, float.MaxValue));
            }
            else if (danger && plan.alarmed)
            {
                ZombieAi threat = FindClosest(zombies, person.transform.position, float.MaxValue);
                if (threat != null && Vector3.Distance(threat.transform.position, plan.guardPoint) > FarThreat) Guard(person, plan, threat);
            }
            else if (plan.alarmed && Time.time - lastThreatTime > calmDownTime)
            {
                plan.alarmed = false;
                StayAwake(plan, now);
                ai.CommandIdle();
            }
        }
    }

    /// <summary>Wybiega w strone zagrozenia i staje kilka metrow przed nim. Reszta to zwykla obrona punktu.</summary>
    private void Guard(PlayableCharacter person, Plan plan, ZombieAi threat)
    {
        plan.guardPoint = person.GetCharacterCore().StandingPosition;
        if (threat != null
            && NavMesh.CalculatePath(plan.guardPoint, threat.transform.position, NavMesh.AllAreas, path)
            && path.status == NavMeshPathStatus.PathComplete)
        {
            plan.guardPoint = PointBeforeEnd(path.corners, GuardDistance);
        }
        person.GetCharacterAi().CommandDefendPoint(plan.guardPoint);
    }

    private static Vector3 PointBeforeEnd(Vector3[] corners, float distance)
    {
        for (int i = corners.Length - 1; i > 0; i--)
        {
            float length = Vector3.Distance(corners[i], corners[i - 1]);
            if (length >= distance) return Vector3.MoveTowards(corners[i], corners[i - 1], distance);
            distance -= length;
        }
        return corners[0];
    }

    private static ZombieAi FindClosest(ZombieAi[] zombies, Vector3 position, float maxDistance)
    {
        ZombieAi closest = null;
        foreach (ZombieAi zombie in zombies)
        {
            float distance = Vector3.Distance(zombie.transform.position, position);
            if (distance > maxDistance) continue;

            closest = zombie;
            maxDistance = distance;
        }
        return closest;
    }
}
