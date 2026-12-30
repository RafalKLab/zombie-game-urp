using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Miejsce, przy ktorym wolny czlowiek z bazy moze sie czyms zajac. Stoi na podlodze tam, gdzie maja byc stopy,
/// a jego przod (os Z) wskazuje, w ktora strone patrzy postac. Siedzisko krzesla jest wtedy za nia.
/// </summary>
public class ActivitySpot : MonoBehaviour
{
    public enum ActivityKind
    {
        [Tooltip("Lawka, fotel, siano. Siedzisko 0.47 m za tym punktem.")] Chair,
        [Tooltip("Siedzi na ziemi.")] Ground,
        [Tooltip("Kleczy przy grzadce.")] Garden,
        [Tooltip("Stoi pochylony nad blatem.")] Table,
        [Tooltip("Stoi i siega na polke.")] Shelf,
    }

    [SerializeField] private ActivityKind kind;
    [Tooltip("O ile siedzisko jest wyzsze od zwyklego krzesla (tylko Chair).")]
    [SerializeField] private float seatOffset;
    [Tooltip("Po ciemku nikt tu nie przychodzi.")]
    [SerializeField] private bool onlyByDay;
    [Tooltip("Im wiecej, tym czesciej ktos wybiera to miejsce.")]
    [SerializeField, Min(0f)] private float weight = 1f;

    private const float SampleRadius = 0.7f;
    private const float MaxHeightDifference = 0.5f;
    private const float DayFrom = 6f;
    private const float DayTo = 20f;
    private const float CompanyDistance = 4f;
    private const float CompanyBonus = 3f;
    private const int Tries = 4;

    private static readonly List<ActivitySpot> all = new();
    private static readonly List<ActivitySpot> free = new();

    private InteractableActionDemolish furniture;

    public ActivityKind Kind => kind;
    public float SeatOffset => seatOffset;
    public CharacterActivity User { get; set; }
    /// <summary>Mebel, na ktorym jest to miejsce, jeszcze stoi. Rozbity znika dopiero po dzwieku.</summary>
    public bool IsUsable => isActiveAndEnabled && (furniture == null || !furniture.IsBroken);
    public bool IsAvailable => IsUsable && User == null && (!onlyByDay || IsDay);

    private bool IsRest => kind is ActivityKind.Chair or ActivityKind.Ground;

    private static bool IsDay
    {
        get
        {
            if (DayNightManager.Instance == null) return true;
            float hour = DayNightManager.Instance.Hour;
            return hour >= DayFrom && hour < DayTo;
        }
    }

    private void Awake() => furniture = GetComponentInParent<InteractableActionDemolish>();
    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

    /// <summary>Losuje wolne miejsce, do ktorego da sie dojsc. Chetniej tam, gdzie ktos juz siedzi.</summary>
    public static bool TryPick(Vector3 from, ActivitySpot last, NavMeshPath path, out ActivitySpot spot, out Vector3 standPoint)
    {
        free.Clear();
        foreach (ActivitySpot candidate in all)
            if (candidate != last && candidate.IsAvailable) free.Add(candidate);

        for (int i = 0; i < Tries && free.Count > 0; i++)
        {
            spot = PickRandom();
            if (spot.TryGetStandPoint(from, path, out standPoint)) return true;
            free.Remove(spot);
        }

        spot = null;
        standPoint = default;
        return false;
    }

    private static ActivitySpot PickRandom()
    {
        float sum = 0f;
        foreach (ActivitySpot spot in free) sum += spot.CurrentWeight;

        float roll = Random.value * sum;
        foreach (ActivitySpot spot in free)
        {
            roll -= spot.CurrentWeight;
            if (roll <= 0f) return spot;
        }
        return free[^1];
    }

    private float CurrentWeight => IsRest && HasCompany() ? weight * CompanyBonus : weight;

    private bool HasCompany()
    {
        foreach (ActivitySpot spot in all)
            if (spot != this && spot.User != null && spot.IsRest
                && Vector3.Distance(spot.transform.position, transform.position) < CompanyDistance) return true;
        return false;
    }

    /// <summary>Punkt na NavMesh. Przed fotelem bywa kawalek dalej niz stopy siedzacego.</summary>
    public bool TryGetStandPoint(Vector3 from, NavMeshPath path, out Vector3 point)
    {
        point = transform.position;
        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit hit, SampleRadius, NavMesh.AllAreas)) return false;
        if (Mathf.Abs(hit.position.y - transform.position.y) > MaxHeightDifference) return false;

        point = hit.position;
        return NavMesh.CalculatePath(from, point, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = kind switch
        {
            ActivityKind.Chair => Color.yellow,
            ActivityKind.Ground => new Color(1f, 0.6f, 0.2f),
            ActivityKind.Garden => Color.green,
            _ => Color.cyan,
        };
        Gizmos.DrawWireSphere(transform.position, 0.15f);
        Gizmos.DrawRay(transform.position, transform.forward * 0.5f);
    }
}
