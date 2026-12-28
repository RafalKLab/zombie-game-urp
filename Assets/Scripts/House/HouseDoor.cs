using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Drzwi wejsciowe. Gracz otwiera je klawiszem, ludziom z osady otwieraja sie same,
/// a po chwili sie zamykaja. Postacie chodza po NavMesh i kolizja ich nie zatrzymuje, wiec robia to drzwi.
/// </summary>
public class HouseDoor : MonoBehaviour, IInteractable, ILookAreas
{
    [SerializeField] private Transform leaf;
    [SerializeField] private Transform promptAnchor;
    [Tooltip("O ile stopni sie otwieraja. Minus = do srodka.")]
    [SerializeField] private float openAngle = -100f;
    [SerializeField] private float moveTime = 0.45f;
    [Tooltip("Po tylu sekundach same sie zamykaja, gdy nikt nie stoi w przejsciu.")]
    [SerializeField] private float closeAfter = 4f;

    [Tooltip("Skrzydlo w ukladzie Leaf: na nie trzeba patrzec.")]
    [SerializeField] private Bounds leafBounds = new(new Vector3(0.525f, 1.05f, 0f), new Vector3(1.05f, 2.1f, 0.1f));

    [Header("Sound")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private const float LookInterval = 0.1f;
    private const float LookRadius = 2.2f;
    private const float PassageHalfWidth = 0.85f;
    // tak daleko od skrzydla staje ktos, kto idzie w zamkniete drzwi
    private const float HoldDistance = 0.4f;
    private const float ClearDistance = 0.95f;
    private const float AutoOpenDistance = 1.7f;
    private const float PassableFrom = 0.6f;

    private readonly HashSet<CharacterCore> nearby = new();
    private readonly Collider[] hits = new Collider[64];

    private float openness;
    private float closeAt;
    private float nextLook;

    public bool IsOpen { get; private set; }
    public int Priority => 0;

    private void Update()
    {
        if (Time.time >= nextLook)
        {
            nextLook = Time.time + LookInterval;
            FindPeople();
            if (WantsToPass()) Open();
        }

        if (IsOpen && Time.time >= closeAt && !IsAnyoneWithin(ClearDistance)) Close();
        // ktos wszedl pod zamykajace sie skrzydlo
        else if (!IsOpen && openness > 0f && IsAnyoneWithin(HoldDistance - 0.1f)) Open();

        openness = Mathf.MoveTowards(openness, IsOpen ? 1f : 0f, Time.deltaTime / moveTime);
        leaf.localRotation = Quaternion.Euler(0f, openAngle * Mathf.SmoothStep(0f, 1f, openness), 0f);
    }

    private void LateUpdate()
    {
        if (openness >= PassableFrom) return;

        foreach (CharacterCore person in nearby)
        {
            if (person == null || person.IsDead) continue;

            Vector3 local = transform.InverseTransformPoint(person.transform.position);
            if (!IsInPassage(local, HoldDistance)) continue;

            local.z = local.z < 0f ? -HoldDistance : HoldDistance;
            Vector3 held = transform.TransformPoint(local);
            person.GetComponent<NavMeshAgent>().nextPosition = held;
            person.transform.position = held;
        }
    }

    public void Open()
    {
        closeAt = Time.time + closeAfter;
        if (IsOpen) return;

        IsOpen = true;
        if (openSound != null) AudioSource.PlayClipAtPoint(openSound, transform.position, volume);
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        if (closeSound != null) AudioSource.PlayClipAtPoint(closeSound, transform.position, volume);
    }

    private void FindPeople()
    {
        nearby.Clear();
        int count = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up, LookRadius, hits, ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < count; i++)
        {
            CharacterCore person = hits[i].GetComponentInParent<CharacterCore>();
            if (person != null) nearby.Add(person);
        }
    }

    /// <summary>Komu sciezka prowadzi przez te drzwi, temu otwieraja sie same. Gracz otwiera sam.</summary>
    private bool WantsToPass()
    {
        foreach (CharacterCore person in nearby)
        {
            if (person.IsDead || person.IsDirectControl || person.IsOccupied) continue;
            if (Mathf.Abs(transform.InverseTransformPoint(person.transform.position).z) > AutoOpenDistance) continue;

            NavMeshAgent agent = person.GetComponent<NavMeshAgent>();
            if (!agent.hasPath || agent.isStopped) continue;

            Vector3 from = transform.InverseTransformPoint(person.transform.position);
            foreach (Vector3 corner in agent.path.corners)
            {
                Vector3 to = transform.InverseTransformPoint(corner);
                if (from.z < 0f != to.z < 0f)
                {
                    float x = Mathf.Lerp(from.x, to.x, from.z / (from.z - to.z));
                    if (Mathf.Abs(x) < PassageHalfWidth) return true;
                }
                from = to;
            }
        }
        return false;
    }

    private bool IsAnyoneWithin(float distance)
    {
        foreach (CharacterCore person in nearby)
        {
            if (person != null && !person.IsDead && IsInPassage(transform.InverseTransformPoint(person.transform.position), distance)) return true;
        }
        return false;
    }

    private static bool IsInPassage(Vector3 local, float distance)
    {
        return Mathf.Abs(local.x) < PassageHalfWidth && Mathf.Abs(local.z) < distance && Mathf.Abs(local.y) < 1f;
    }

    // ===== IInteractable =====

    public bool CanInteract(Interactor interactor) => true;
    public string GetInteractPrompt(Interactor interactor) => $"{Interactable.InteractKeyLabel} - {(IsOpen ? "Close" : "Open")}";
    public Transform GetUIAnchor() => promptAnchor;
    public void CollectLookAreas(List<LookArea> areas) => areas.Add(new LookArea(leaf, leafBounds));
    public IReadOnlyList<IInteractableAction> GetActions(Interactor interactor) => System.Array.Empty<IInteractableAction>();

    public InteractResult Interact(Interactor interactor)
    {
        if (IsOpen) Close();
        else Open();
        return InteractResult.Executed;
    }
}
