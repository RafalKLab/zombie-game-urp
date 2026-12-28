using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>Jedno miejsce do spania. Stoi na wierzchu materaca, tam gdzie leza biodra, a jego przod (os Z) wskazuje poduszke.</summary>
public class SleepSpot : MonoBehaviour
{
    public enum EntryType
    {
        [Tooltip("Siada bokiem na brzegu lozka.")] Side,
        [Tooltip("Materac na podlodze.")] Floor,
        [Tooltip("Gorne lozko, wchodzi po drabince.")] Ladder,
    }

    [SerializeField] private EntryType entry;
    [Tooltip("Ile metrow od srodka lozka siada postac (tylko Side).")]
    [SerializeField] private float edgeDistance = 0.4f;
    [Tooltip("Dol drabinki, przod w strone lozka (tylko Ladder).")]
    [SerializeField] private Transform ladder;

    private const float StandDistance = 0.5f;
    private const float FootOfBed = 1.35f;
    private const float SampleRadius = 0.5f;

    private static readonly List<SleepSpot> all = new();
    public static IReadOnlyList<SleepSpot> All => all;

    public EntryType Entry => entry;
    public float EdgeDistance => edgeDistance;
    public Transform Ladder => ladder;
    public CharacterSleeper User { get; set; }

    private void OnEnable()
    {
        if (GetComponentInParent<SleepingRoom>() != null) all.Add(this);
    }

    private void OnDisable() => all.Remove(this);

    /// <summary>Miejsce na podlodze, z ktorego postac wchodzi do lozka. Side: z ktorej strony lozka stoi (1 = prawa).</summary>
    public bool TryGetStandPoint(Vector3 from, NavMeshPath path, out Vector3 point, out float side, out float distance)
    {
        point = default;
        side = 1f;
        distance = float.MaxValue;

        // materac moze lezec wysoko, a podloga jest tam, gdzie stoi lozko
        Vector3 onFloor = transform.position;
        onFloor.y = transform.parent.position.y;

        switch (entry)
        {
            case EntryType.Side:
                for (int i = -1; i <= 1; i += 2)
                    if (TryReach(from, onFloor + transform.right * (i * (edgeDistance + StandDistance)), path, ref point, ref distance)) side = i;
                break;

            case EntryType.Floor:
                TryReach(from, onFloor - transform.forward * FootOfBed, path, ref point, ref distance);
                break;

            case EntryType.Ladder:
                TryReach(from, ladder.position - ladder.forward * StandDistance, path, ref point, ref distance);
                break;
        }
        return distance < float.MaxValue;
    }

    private static bool TryReach(Vector3 from, Vector3 wanted, NavMeshPath path, ref Vector3 point, ref float best)
    {
        if (!NavMesh.SamplePosition(wanted, out NavMeshHit hit, SampleRadius, NavMesh.AllAreas)) return false;
        if (!NavMesh.CalculatePath(from, hit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) return false;

        float length = 0f;
        Vector3[] corners = path.corners;
        for (int i = 1; i < corners.Length; i++) length += Vector3.Distance(corners[i - 1], corners[i]);
        if (length >= best) return false;

        best = length;
        point = hit.position;
        return true;
    }
}
