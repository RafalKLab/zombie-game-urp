using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Czesc Interactor: gdy postacia steruje gracz, z rzeczy w zasiegu reki wybiera te, na ktora patrzy kamera.
/// Postacie bez gracza nadal biora najblizsza.
/// </summary>
public partial class Interactor
{
    [Header("Look (direct control)")]
    [Tooltip("O ile stopni w bok od srodka ekranu rzecz jeszcze sie liczy.")]
    [SerializeField] private float lookSideAngle = 15f;
    [Tooltip("To samo w gore i w dol. Wiecej, bo na podloge patrzy sie z ukosa.")]
    [SerializeField] private float lookUpAngle = 30f;
    [SerializeField] private float lookDetectInterval = 0.06f;

    // tyle dalej niz zasieg moze byc samo miejsce, na ktore sie patrzy
    private const float LookReachMargin = 1.1f;
    // otwarta lista nie znika, gdy zaczepiony czlowiek odwroci sie albo zrobi sie pol kroku w tyl
    private const float ChoosingRangeBonus = 0.7f;
    // wybrana rzecz nie znika przy drgnieciu myszy
    private const float KeepBonus = 0.15f;
    // ponizej tej roznicy decyduje priorytet, a potem odleglosc
    private const float SameScore = 0.05f;
    private const float BehindPlayer = 0.6f;
    private const float FrontAngle = 75f;
    // tuz pod nogami kierunek nic nie znaczy
    private const float AtFeet = 0.35f;
    // napis trzyma sie srodka rzeczy, a przy dlugich (plot) idzie za wzrokiem
    private const float PointSpread = 0.7f;
    private const float PointFreeSize = 0.5f;

    private readonly Collider[] lookHits = new Collider[64];
    private readonly HashSet<IInteractable> lookSeen = new();
    private readonly List<LookArea> lookAreas = new();

    /// <summary>Miejsce na wybranej rzeczy, przy ktorym pokazuje sie podpowiedz.</summary>
    public Vector3 LookPoint { get; private set; }
    public bool HasLookPoint { get; private set; }

    private bool UsesLook => Character != null && Character.IsDirectControl && Camera.main != null;

    private void DetectLookedAt()
    {
        Transform view = Camera.main.transform;
        var ray = new Ray(view.position, view.forward);
        Vector3 origin = interactionPivot.position;
        float playerDepth = Vector3.Dot(origin - view.position, view.forward);

        float range = IsChoosing ? interactionRange + ChoosingRangeBonus : interactionRange;
        int count = Physics.OverlapSphereNonAlloc(origin, range, lookHits, interactableLayerMask, QueryTriggerInteraction.Collide);
        lookSeen.Clear();

        IInteractable best = null;
        float bestScore = 1f;
        float bestDepth = 0f;
        Vector3 bestPoint = default;

        for (int i = 0; i < count; i++)
        {
            Collider hit = lookHits[i];
            if (hit.transform.root == transform.root) continue;

            var interactable = hit.GetComponentInParent<IInteractable>();
            if (interactable == null || !lookSeen.Add(interactable) || !interactable.CanInteract(this)) continue;

            bool current = ReferenceEquals(interactable, interactableCurrent);
            // otwarta lista akcji zostaje, dopoki gracz nie odejdzie
            bool choosing = current && IsChoosing;
            if (!TryLookAt(interactable, hit, ray, origin, playerDepth, choosing, out float score, out float depth, out Vector3 point)) continue;

            if (choosing) score = -1f;
            else if (current) score -= KeepBonus;

            if (best != null && !IsBetter(interactable, score, depth, best, bestScore, bestDepth)) continue;
            if (best == null && score > 1f) continue;

            best = interactable;
            bestScore = score;
            bestDepth = depth;
            bestPoint = point;
        }

        LookPoint = bestPoint;
        HasLookPoint = best != null;
        SetCurrentInteractable(best);
    }

    private static bool IsBetter(IInteractable candidate, float score, float depth, IInteractable best, float bestScore, float bestDepth)
    {
        if (Mathf.Abs(score - bestScore) > SameScore) return score < bestScore;
        if (candidate.Priority != best.Priority) return candidate.Priority > best.Priority;
        return depth < bestDepth;
    }

    /// <summary>Score: 0 = prosto w srodku ekranu, 1 = na granicy.</summary>
    private bool TryLookAt(IInteractable interactable, Collider hit, Ray ray, Vector3 origin, float playerDepth, bool anyAngle,
        out float score, out float depth, out Vector3 point)
    {
        score = float.MaxValue;
        depth = 0f;
        point = default;

        lookAreas.Clear();
        if (interactable is ILookAreas own) own.CollectLookAreas(lookAreas);
        else lookAreas.Add(GetArea(hit));

        foreach (LookArea area in lookAreas)
        {
            Vector3 nearest = area.space.TransformPoint(area.bounds.ClosestPoint(area.space.InverseTransformPoint(origin)));
            if (Vector3.Distance(nearest, origin) > interactionRange + LookReachMargin) continue;

            Vector3 seen = ClosestToRay(area, area.bounds, ray, playerDepth, out float along);
            if (along < playerDepth - BehindPlayer) continue;
            if (!anyAngle && !IsInFrontOfPlayer(seen, origin, ray.direction)) continue;

            float areaScore = GetScore(ray, seen);
            if (areaScore > 1f && !anyAngle) continue;
            if (areaScore > score || (areaScore == score && along >= depth)) continue;

            score = areaScore;
            depth = along;
            point = ClosestToRay(area, GetPointBounds(area), ray, playerDepth, out _);
        }

        return score < float.MaxValue;
    }

    /// <summary>Kamera stoi za plecami, wiec widzi tez to, co jest z tylu i z boku postaci. To sie nie liczy.</summary>
    private static bool IsInFrontOfPlayer(Vector3 point, Vector3 origin, Vector3 view)
    {
        Vector3 to = point - origin;
        to.y = view.y = 0f;
        return to.magnitude < AtFeet || Vector3.Angle(to, view) < FrontAngle;
    }

    private static LookArea GetArea(Collider hit)
    {
        if (hit is BoxCollider box) return new LookArea(box.transform, new Bounds(box.center, box.size));

        Transform space = hit.transform;
        Bounds world = hit.bounds;
        Vector3 scale = space.lossyScale;
        var size = new Vector3(world.size.x / Mathf.Abs(scale.x), world.size.y / Mathf.Abs(scale.y), world.size.z / Mathf.Abs(scale.z));
        return new LookArea(space, new Bounds(space.InverseTransformPoint(world.center), size));
    }

    private static Bounds GetPointBounds(LookArea area)
    {
        Vector3 scale = area.space.lossyScale;
        Vector3 size = area.bounds.size;
        for (int i = 0; i < 3; i++) size[i] = Mathf.Max(0f, size[i] * PointSpread - PointFreeSize / Mathf.Max(0.01f, Mathf.Abs(scale[i])));
        return new Bounds(area.bounds.center, size);
    }

    /// <summary>Punkt obszaru najblizej linii wzroku. Gdy wzrok w niego trafia, jest to punkt na tej linii.</summary>
    private static Vector3 ClosestToRay(LookArea area, Bounds bounds, Ray ray, float playerDepth, out float along)
    {
        var local = new Ray(area.space.InverseTransformPoint(ray.origin), area.space.InverseTransformDirection(ray.direction));
        if (bounds.IntersectRay(local, out float entry) && entry > 0f)
        {
            Vector3 hit = area.space.TransformPoint(local.GetPoint(entry));
            along = Vector3.Dot(hit - ray.origin, ray.direction);
            // blizsza sciana moze byc jeszcze przed postacia
            if (along >= playerDepth - BehindPlayer) return hit;
        }

        Vector3 point = area.space.TransformPoint(bounds.center);
        for (int i = 0; i < 4; i++)
        {
            float t = Mathf.Max(playerDepth, Vector3.Dot(point - ray.origin, ray.direction));
            point = area.space.TransformPoint(bounds.ClosestPoint(area.space.InverseTransformPoint(ray.GetPoint(t))));
        }
        along = Vector3.Dot(point - ray.origin, ray.direction);
        return point;
    }

    private float GetScore(Ray ray, Vector3 point)
    {
        Quaternion view = Quaternion.LookRotation(ray.direction);
        Vector3 local = Quaternion.Inverse(view) * (point - ray.origin);
        float side = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg / lookSideAngle;
        float up = Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg / lookUpAngle;
        return Mathf.Sqrt(side * side + up * up);
    }
}
