using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Plac budowy na punkty. Powstaje sam na rusztowaniu, gdy budynek ma Build Points.
/// Rusztowanie i gotowy budynek zlozone z tylu samo czesci zamieniaja sie kawalek po kawalku.
/// </summary>
public class ConstructionSite : MonoBehaviour, IInteractable, ILookAreas
{
    // o tyle szerzej niz sama sciana mozna zaczac budowac
    private const float ReachMargin = 0.8f;
    private const float PromptHeight = 1.7f;
    // gdzie staje pracownik: tyle od sciany, zeby mlotek trafial
    private const float StandDistance = 0.55f;
    private const float SpaceBetweenWorkers = 1.2f;
    // chetniej wybierze kawalek, przy ktorym nikt nie stoi
    private const float TakenPartPenalty = 4f;
    // miejsce niezwiazane z zadna czescia, wazne do konca budowy
    private const int AnyPart = -1;
    // przy srodku czesci stoi belka oporowa, wiec staje sie z jej boku
    private static readonly float[] standSides = { 0.2f, 0.8f, 0.5f };

    // przy meblu w pokoju mozna stanac z kazdej strony, byle nie w scianie
    private static readonly Vector3[] roomSides = { Vector3.back, Vector3.left, Vector3.right, Vector3.forward };

    private static readonly IInteractableAction[] noActions = new IInteractableAction[0];

    private struct WorkArea
    {
        public int part;
        public Transform space;
        public Bounds bounds;
        // puste = miejsce liczy sie z kolizji
        public Vector3[] standPoints;
    }

    /// <summary>Miejsce jednego pracownika: gdzie stoi i w co uderza.</summary>
    public struct WorkSpot
    {
        public int part;
        public Vector3 standPoint;
        public Vector3 wallPoint;
    }

    private static readonly List<ConstructionSite> all = new();
    private readonly Dictionary<CharacterBuilder, WorkSpot> workers = new();

    private readonly List<WorkArea> workAreas = new();
    private readonly List<GameObject> frameParts = new();
    private readonly List<GameObject> finishedParts = new();

    private BaseManager baseManager;
    private BaseSlotRef slot;
    private Transform promptAnchor;
    private int partsDone;

    /// <summary>Wszystkie trwajace budowy, od najdawniej zleconej.</summary>
    public static IReadOnlyList<ConstructionSite> All => all;
    public int WorkerCount => workers.Count;

    public int Priority => 0;
    public int BuildPoints => slot.Data.BuildPoints;
    public int RequiredPoints => slot.Data.RequiredPoints;
    public string DisplayName => slot.Point.GetAttachBuildingDefinition().displayName;
    private bool IsOpen => this != null && slot.Data.SlotState == BaseSlotState.UnderConstruction;

    public static void Create(BaseManager manager, BaseSlotRef slotRef)
    {
        GameObject frame = slotRef.Point.GetSpawnedBuilding();
        if (frame == null) return;

        frame.AddComponent<ConstructionSite>().Init(manager, slotRef);
    }

    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

    private void Init(BaseManager manager, BaseSlotRef slotRef)
    {
        baseManager = manager;
        slot = slotRef;

        promptAnchor = new GameObject("Prompt").transform;
        promptAnchor.SetParent(transform, false);

        PrepareParts(slotRef.Point.GetAttachBuildingDefinition().finishedBuildingPrefab);
    }

    private void PrepareParts(GameObject finishedPrefab)
    {
        if (finishedPrefab == null) return;

        // ostatnie dziecko to napis podpowiedzi
        int frameCount = transform.childCount - 1;
        bool matching = finishedPrefab.transform.childCount == frameCount;

        int partIndex = -1;
        int childIndex = -1;
        foreach (Transform part in finishedPrefab.transform)
        {
            childIndex++;
            // przy ulepszaniu: ta sama nazwa w obu prefabach = zostaje z poprzedniego poziomu, bez pracy
            if (matching && transform.GetChild(childIndex).name == part.name) continue;
            partIndex++;

            // samo miejsce pracy bierze sie z kolizji gotowego budynku, bo rusztowanie jej nie ma
            var space = new GameObject("Work Area").transform;
            space.SetParent(transform, false);
            space.SetLocalPositionAndRotation(part.localPosition, part.localRotation);
            space.gameObject.layer = LayerMask.NameToLayer("Interactable");

            if (part.TryGetComponent(out BuildWorkSpots spots))
            {
                workAreas.Add(new WorkArea { part = partIndex, space = space, bounds = spots.Target, standPoints = spots.StandPoints });
                AddTrigger(space, spots.Target);
            }
            else foreach (BoxCollider box in part.GetComponents<BoxCollider>())
            {
                var bounds = new Bounds(box.center, box.size);
                workAreas.Add(new WorkArea { part = partIndex, space = space, bounds = bounds });
                AddTrigger(space, bounds);

                // przez rusztowanie sie nie przechodzi, inaczej plot moglby zamknac kogos po zlej stronie
                var obstacle = new GameObject("Block").AddComponent<NavMeshObstacle>();
                obstacle.transform.SetParent(space, false);
                obstacle.center = box.center;
                obstacle.size = box.size;
                obstacle.carveOnlyStationary = false;
                obstacle.carving = true;
            }

            if (!matching) continue;
            frameParts.Add(transform.GetChild(childIndex).gameObject);
            finishedParts.Add(part.gameObject);
        }
    }

    private static void AddTrigger(Transform space, Bounds bounds)
    {
        var trigger = space.gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = bounds.center;
        trigger.size = bounds.size + new Vector3(ReachMargin, 0f, ReachMargin) * 2f;
    }

    private void Update()
    {
        // podpowiedz idzie wzdluz sciany za graczem
        PlayableCharacter active = ActiveCharacterManager.Instance != null
            ? ActiveCharacterManager.Instance.GetActivePlayableCharacter()
            : null;
        if (active == null) return;

        Vector3 point = GetWorkPoint(active.transform.position);
        point.y = active.transform.position.y + PromptHeight;
        promptAnchor.position = point;
    }

    /// <summary>Najblizsze miejsce na scianie, w ktore mozna uderzac.</summary>
    public Vector3 GetWorkPoint(Vector3 from)
    {
        Vector3 best = transform.position;
        float bestDistance = float.MaxValue;

        foreach (WorkArea area in workAreas)
        {
            Vector3 point = area.space.TransformPoint(area.bounds.ClosestPoint(area.space.InverseTransformPoint(from)));
            float distance = (point - from).sqrMagnitude;
            if (distance >= bestDistance) continue;

            bestDistance = distance;
            best = point;
        }

        return best;
    }

    // ===== Miejsca dla ludzi z osady =====

    /// <summary>Zajmuje najblizsze wolne miejsce przy niegotowej czesci, od strony srodka bazy.</summary>
    public bool TryTakeSpot(CharacterBuilder worker, out WorkSpot spot)
    {
        workers.Remove(worker);

        // gdy do ostatniej czesci nie da sie dojsc, praca idzie przy ktorejkolwiek innej
        return TryFindSpot(worker, false, out spot) || TryFindSpot(worker, true, out spot);
    }

    private bool TryFindSpot(CharacterBuilder worker, bool anyPart, out WorkSpot spot)
    {
        spot = default;
        float bestCost = float.MaxValue;

        foreach (WorkArea area in workAreas)
        {
            if (!anyPart && IsPartDone(area.part)) continue;

            RoomArea room = slot.Point.GetRoom();
            int spotCount = area.standPoints != null ? area.standPoints.Length : room != null ? roomSides.Length : standSides.Length;
            for (int i = 0; i < spotCount; i++)
            {
                WorkSpot candidate;
                bool found = area.standPoints != null ? TryGetMarkedSpot(area, area.standPoints[i], out candidate) : room != null
                    ? TryGetRoomSpot(area, roomSides[i], room, out candidate)
                    : TryGetSpot(area, standSides[i], out candidate);
                if (!found) continue;
                if (!IsFree(candidate, out bool partTaken)) continue;

                float cost = Vector3.Distance(worker.transform.position, candidate.standPoint) + (partTaken ? TakenPartPenalty : 0f);
                if (cost >= bestCost) continue;

                bestCost = cost;
                spot = candidate;
            }
        }

        if (bestCost == float.MaxValue) return false;
        if (anyPart) spot.part = AnyPart;

        workers.Add(worker, spot);
        return true;
    }

    public void ReleaseSpot(CharacterBuilder worker) => workers.Remove(worker);

    public bool IsDone(WorkSpot spot) => IsPartDone(spot.part);

    private bool IsPartDone(int part) => part != AnyPart && part < frameParts.Count && !frameParts[part].activeSelf;

    private bool IsFree(WorkSpot candidate, out bool partTaken)
    {
        partTaken = false;
        foreach (WorkSpot taken in workers.Values)
        {
            if ((taken.standPoint - candidate.standPoint).magnitude < SpaceBetweenWorkers) return false;
            if (taken.part == candidate.part) partTaken = true;
        }
        return true;
    }

    private bool TryGetSpot(WorkArea area, float side, out WorkSpot spot)
    {
        Bounds bounds = area.bounds;
        bool insideIsForward = area.space.InverseTransformPoint(baseManager.GetCenter()).z > bounds.center.z;
        float inward = insideIsForward ? 1f : -1f;

        var wall = new Vector3(Mathf.Lerp(bounds.min.x, bounds.max.x, side), 0f, bounds.center.z + inward * bounds.extents.z);
        spot = new WorkSpot
        {
            part = area.part,
            wallPoint = area.space.TransformPoint(wall),
            standPoint = area.space.TransformPoint(wall + Vector3.forward * (inward * StandDistance)),
        };

        return TrySnapToGround(ref spot);
    }

    private static bool TryGetRoomSpot(WorkArea area, Vector3 side, RoomArea room, out WorkSpot spot)
    {
        Vector3 wall = area.bounds.center + Vector3.Scale(area.bounds.extents, side);
        wall.y = 0f;
        spot = new WorkSpot
        {
            part = area.part,
            wallPoint = area.space.TransformPoint(wall),
            standPoint = area.space.TransformPoint(wall + side * StandDistance),
        };

        return room.Contains(spot.standPoint + Vector3.up) && TrySnapToGround(ref spot);
    }

    private static bool TryGetMarkedSpot(WorkArea area, Vector3 standPoint, out WorkSpot spot)
    {
        spot = new WorkSpot
        {
            part = area.part,
            wallPoint = area.space.TransformPoint(area.bounds.ClosestPoint(standPoint)),
            standPoint = area.space.TransformPoint(standPoint),
        };

        return TrySnapToGround(ref spot);
    }

    private static bool TrySnapToGround(ref WorkSpot spot)
    {
        if (!NavMesh.SamplePosition(spot.standPoint, out NavMeshHit hit, 1f, NavMesh.AllAreas)) return false;

        Vector3 moved = hit.position - spot.standPoint;
        moved.y = 0f;
        spot.standPoint = hit.position;
        return moved.magnitude < 0.3f;
    }

    /// <summary>Jedno uderzenie. Zwraca true, gdy to ono skonczylo budowe.</summary>
    public bool Work(int points, Vector3 workerPosition)
    {
        if (!IsOpen) return false;

        bool finished = baseManager.AddBuildPoints(slot, points);
        if (!finished) ShowProgress(workerPosition);
        return finished;
    }

    private void ShowProgress(Vector3 workerPosition)
    {
        if (RequiredPoints <= 0) return;

        int target = finishedParts.Count * BuildPoints / RequiredPoints;
        while (partsDone < target)
        {
            FinishNearestPart(workerPosition);
            partsDone++;
        }
    }

    private void FinishNearestPart(Vector3 workerPosition)
    {
        int best = -1;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < frameParts.Count; i++)
        {
            if (!frameParts[i].activeSelf) continue;

            float distance = (frameParts[i].transform.position - workerPosition).sqrMagnitude;
            if (distance >= bestDistance) continue;

            bestDistance = distance;
            best = i;
        }
        if (best >= 0) FinishPart(best);
    }

    private void FinishPart(int index)
    {
        frameParts[index].SetActive(false);
        Instantiate(finishedParts[index], transform);
    }

    public List<int> CaptureFinishedParts()
    {
        var finished = new List<int>();
        for (int i = 0; i < frameParts.Count; i++)
            if (!frameParts[i].activeSelf) finished.Add(i);
        return finished;
    }

    public void RestoreFinishedParts(List<int> finished)
    {
        foreach (int index in finished)
        {
            if (index >= frameParts.Count || !frameParts[index].activeSelf) continue;

            FinishPart(index);
            partsDone++;
        }
    }

    // ===== IInteractable: samo budowanie prowadzi sterowanie (klawisz wlacza i wylacza) =====

    public bool CanInteract(Interactor interactor) => IsOpen;
    public string GetInteractPrompt(Interactor interactor) => $"{Interactable.InteractKeyLabel} - Build";
    public InteractResult Interact(Interactor interactor) => InteractResult.None;
    public Transform GetUIAnchor() => promptAnchor;

    // samo miejsce pracy, bez zapasu, z ktorego mozna je siegnac
    public void CollectLookAreas(List<LookArea> areas)
    {
        foreach (WorkArea area in workAreas)
            if (!IsPartDone(area.part)) areas.Add(new LookArea(area.space, area.bounds));
        if (areas.Count > 0) return;

        foreach (WorkArea area in workAreas) areas.Add(new LookArea(area.space, area.bounds));
    }

    public IReadOnlyList<IInteractableAction> GetActions(Interactor interactor) => noActions;
}
