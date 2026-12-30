using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AiTarget))]
[RequireComponent(typeof(CharacterCore))]
public class InteractableActionInviteToCommunity : MonoBehaviour, IInteractableAction, ISceneState
{
    [SerializeField] private int priority = 1;
    [SerializeField] private string promt = "F - Invite to community";

    private Faction faction;
    private bool destoryPending = false;

    private void Start()
    {
        faction = GetComponent<AiTarget>().GetFaction();
    }

    private bool isDepleted = false;

    public int Priority => priority;

    public bool IsDepleted => isDepleted;

    [System.Serializable]
    private struct SavedState
    {
        public Vector3 position;
        public float yaw;
        public float health;
    }

    bool ISceneState.IsGone => GetComponent<Health>().IsDead;

    public string SaveState() => JsonUtility.ToJson(new SavedState
    {
        position = GetComponent<CharacterCore>().StandingPosition,
        yaw = transform.eulerAngles.y,
        health = GetComponent<Health>().CurrentHealth,
    });

    public void LoadState(string state)
    {
        SavedState saved = JsonUtility.FromJson<SavedState>(state);
        GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(saved.position);
        transform.rotation = Quaternion.Euler(0f, saved.yaw, 0f);
        GetComponent<Health>().Restore(saved.health);
    }

    public bool CanExecute(Interactor interactor)
    {
        if (interactor == null) return false;
        if (destoryPending) return false;
        return faction == Faction.Neutral;
    }

    public bool Execute(Interactor interactor)
    {
        bool success = CommunityManager.Instance
            .TryAddToCommunity(GetComponent<CharacterCore>());

        if (success)
        {
            destoryPending = true;
            StartCoroutine(RemoveActionNextFrame());
        }

        return success;
    }

    public string GetExecutePrompt(Interactor interactor)
    {
        return promt;
    }

    private IEnumerator RemoveActionNextFrame()
    {
        yield return null;

        Destroy(this);
    }
}
