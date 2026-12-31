using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Nocna warta na wiezy. Kto idzie, wybiera sie samo: najpierw ci z bronia palna, a z nich ten, kto najdawniej wartowal.
/// Gdy gracz przejmie wartownika, na jego miejsce idzie ktos inny. W dzien nikt nie musi tam stac.
/// </summary>
public class NightWatch : MonoBehaviour
{
    [Header("Hours")]
    [SerializeField, Range(12f, 24f)] private float watchFrom = 19f;
    [SerializeField, Range(0f, 12f)] private float watchTo = 6f;

    [Header("After the watch")]
    [Tooltip("Jaka czesc wartownikow idzie potem odespac.")]
    [SerializeField, Range(0f, 1f)] private float napChance = 0.65f;
    [Tooltip("Ile godzin spi po warcie (najmniej, najwiecej).")]
    [SerializeField] private Vector2 napHours = new Vector2(3.5f, 4.5f);

    private const float CheckInterval = 0.5f;
    // na ostatnie chwile nocy nikogo juz nie wola
    private const float ShortestWatch = 0.5f;
    // kto wartowal krocej, ten nie jest zmeczony
    private const float TiringWatch = 2f;

    private readonly Dictionary<PlayableCharacter, float> lastWatch = new();
    private CommunitySleep sleep;
    private NavMeshPath path;
    private PlayableCharacter guard;
    private float guardSince;
    private float nextCheck;

    /// <summary>Kto teraz wartuje albo idzie na wieze. Moze byc puste.</summary>
    public PlayableCharacter Guard => guard;

    private static float Now => (DayNightManager.Instance.CurrentDay - 1) * 24f + DayNightManager.Instance.Hour;

    private void Awake()
    {
        sleep = GetComponent<CommunitySleep>();
        path = new NavMeshPath();
    }

    private void Update()
    {
        if (Time.time < nextCheck || DayNightManager.Instance == null || CommunityManager.Instance == null) return;
        nextCheck = Time.time + CheckInterval;

        // zginal, przejal go gracz albo dostal inny rozkaz
        if (guard != null && !guard.GetCharacterAi().IsOnWatch) guard = null;

        float hour = DayNightManager.Instance.Hour;
        bool watchTime = WatchPost.Active != null && (hour >= watchFrom || hour < watchTo);
        if (!watchTime)
        {
            if (guard != null) Dismiss();
            return;
        }

        PlayableCharacter best = FindGuard();
        if (guard == null)
        {
            if (best != null && Mathf.Repeat(watchTo - hour, 24f) > ShortestWatch) Send(best);
        }
        else if (best != null && IsOnTower(best) && !IsOnTower(guard))
        {
            // gracz zostawil kogos na gorze, zanim nowy zdazyl dojsc
            guard.GetCharacterAi().CommandIdle();
            Send(best);
        }
    }

    private void Send(PlayableCharacter person)
    {
        guard = person;
        guardSince = Now;
        lastWatch[person] = Now;
        person.GetCharacterAi().CommandGuard(WatchPost.Active);
    }

    private void Dismiss()
    {
        guard.GetCharacterAi().CommandEndWatch();
        if (sleep != null && Now - guardSince > TiringWatch)
        {
            bool tired = Random.value < napChance;
            sleep.SetNap(guard, tired ? Random.Range(napHours.x, napHours.y) : 0f);
        }
        guard = null;
    }

    private PlayableCharacter FindGuard()
    {
        return CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Where(person => person != null && person != guard && person.GetCharacterAi().CanGoOnWatch && CanReachTower(person))
            .OrderByDescending(IsOnTower)
            // padniety idzie na warte dopiero, gdy nie ma nikogo innego
            .ThenBy(IsWornOut)
            .ThenByDescending(HasGun)
            .ThenBy(person => person.GetCharacterAi().IsSleeping)
            .ThenBy(person => lastWatch.TryGetValue(person, out float when) ? when : float.MinValue)
            .ThenBy(_ => Random.value)
            .FirstOrDefault();
    }

    private static bool IsWornOut(PlayableCharacter person) =>
        person.TryGetComponent(out CharacterFatigue fatigue) && fatigue.Level >= FatigueLevel.VeryTired;

    // bez broni tylko patrzy, wiec idzie, gdy nikt inny nie moze
    private static bool HasGun(PlayableCharacter person)
    {
        CharacterCore core = person.GetCharacterCore();
        return core.HasOrCarriesRangedOfType(WeaponType.Rifle) || core.HasOrCarriesRangedOfType(WeaponType.Pistol);
    }

    private static bool IsOnTower(PlayableCharacter person) => WatchPost.Active.Ladder.IsAbove(person.GetCharacterCore());

    private bool CanReachTower(PlayableCharacter person)
    {
        if (IsOnTower(person)) return true;
        return NavMesh.CalculatePath(person.GetCharacterCore().StandingPosition, WatchPost.Active.Ladder.Bottom, NavMesh.AllAreas, path)
            && path.status == NavMeshPathStatus.PathComplete;
    }
}
