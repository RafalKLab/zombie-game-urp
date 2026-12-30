using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class CharacterAiStateIdleHelper
{
    [Header("Idle Timings")]
    [SerializeField] private float idleStandMin = 3f;
    [SerializeField] private float idleStandMax = 6f;

    [Header("Wander")]
    [SerializeField] private float arriveDistance = 0.5f;
    [SerializeField] private float navmeshSampleMaxDistance = 2f;

    [Header("Activities")]
    [Tooltip("Jak czesto po odpoczynku na stojaco idzie sie czyms zajac (siedzenie, warsztat, grzadki), a nie tylko przejsc.")]
    [SerializeField, Range(0f, 1f)] private float activityChance = 0.75f;
    [Tooltip("Jak czesto, stojac, rozglada sie albo zaciera rece.")]
    [SerializeField, Range(0f, 1f)] private float fidgetChance = 0.5f;

    private CharacterActivity activity;

    /// <summary>Siedzi albo kleczy przy swoim zajeciu. Rozkaz moze mu przerwac.</summary>
    public bool IsDown => activity != null && activity.IsDown;

    private BaseManager baseManager;
    public void SetBaseManager(BaseManager baseManager)
    {
        this.baseManager = baseManager;
    }

    private enum IdleSubState
    {
        Standing,
        Wandering,
        Busy,
    }

    [SerializeField] private IdleSubState idleSubState;

    private float idleStandingTimer;
    private Vector3 wanderDestination;

    public void Enter(CharacterCore characterCore, Transform ownerTransform)
    {
        FindActivity(ownerTransform);
        SetIdleSubState(IdleSubState.Standing, characterCore, ownerTransform);
    }

    /// <summary>Inny rozkaz albo przejecie przez gracza.</summary>
    public void Exit()
    {
        if (activity != null) activity.Stop();
    }

    // na starcie sceny postac od razu odpoczywa, bez Enter
    private void FindActivity(Transform ownerTransform)
    {
        if (activity == null && !ownerTransform.TryGetComponent(out activity)) activity = ownerTransform.gameObject.AddComponent<CharacterActivity>();
    }

    public void Tick(CharacterCore characterCore, Transform ownerTransform)
    {
        FindActivity(ownerTransform);
        switch (idleSubState)
        {
            case IdleSubState.Standing:
                HandleIdleStanding(characterCore, ownerTransform);
                break;

            case IdleSubState.Wandering:
                HandleIdleWandering(characterCore, ownerTransform);
                break;

            case IdleSubState.Busy:
                if (!activity.IsBusy && !characterCore.IsOccupied) SetIdleSubState(IdleSubState.Standing, characterCore, ownerTransform);
                break;
        }
    }

    private void SetIdleSubState(IdleSubState newState, CharacterCore characterCore, Transform ownerTransform)
    {
        idleSubState = newState;

        switch (idleSubState)
        {
            case IdleSubState.Standing:
                idleStandingTimer = UnityEngine.Random.Range(idleStandMin, idleStandMax);
                if (UnityEngine.Random.value < fidgetChance) activity.Fidget();
                break;

            case IdleSubState.Wandering:
                if (TryPickWanderPointInBase(ownerTransform.position, out wanderDestination))
                {
                    characterCore.MoveTo(wanderDestination);
                }
                else
                {
                    idleStandingTimer = 0.5f;
                    idleSubState = IdleSubState.Standing;
                }
                break;
        }
    }

    private void HandleIdleStanding(CharacterCore characterCore, Transform ownerTransform)
    {
        if (activity.IsBusy || characterCore.IsOccupied) return;

        idleStandingTimer -= Time.deltaTime;
        if (idleStandingTimer <= 0f)
        {
            if (UnityEngine.Random.value < activityChance && activity.TryBegin())
            {
                idleSubState = IdleSubState.Busy;
                return;
            }
            SetIdleSubState(IdleSubState.Wandering, characterCore, ownerTransform);
        }
    }

    private void HandleIdleWandering(CharacterCore characterCore, Transform ownerTransform)
    {
        if (Vector3.Distance(ownerTransform.position, wanderDestination) <= arriveDistance)
        {
            SetIdleSubState(IdleSubState.Standing, characterCore, ownerTransform);
        }
    }

    private bool TryPickWanderPointInBase(Vector3 currentPosition, out Vector3 result)
    {
        result = currentPosition;

        if (baseManager == null)
            return false;

        Vector3 center = baseManager.GetCenter();
        float radius = baseManager.GetRadius();

        return NavMeshPointPicker.TryGetRandomPoint(
            center,
            radius,
            navmeshSampleMaxDistance,
            12,
            UnityEngine.AI.NavMesh.AllAreas,
            out result);
    }
}
