using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private int priority = 0;
    [SerializeField] private Transform uiAnchor;
    [SerializeField] private string defaultPromt = "F - interact";

    [Header("UI")]
    [SerializeField] private bool useShortcutWhenOnlyOneExecutableAction = true;

    [Header("Lifecycle")]
    [SerializeField] private bool destroyWhenAllActionsDepleted = false;
    [SerializeField] private float cleanupInterval = 1f;

    /// <summary>Klawisz pokazywany w podpowiedzi. Sterowanie WASD zmienia go na E.</summary>
    public static string InteractKeyLabel { get; set; } = "F";

    private float cleanupTimer;

    private readonly List<IInteractableAction> actions = new();

    public int Priority => priority;

    private void Awake()
    {
        actions.Clear();

        // Zbierz wszystkie komponenty na tym GO, ktore implementuja IInteractableAction
        var components = GetComponents<MonoBehaviour>();
        for (int i = 0; i < components.Length; i++)
        {
            if (components[i] is IInteractableAction a)
                actions.Add(a);
        }

        cleanupTimer = cleanupInterval;
    }

    private void Update()
    {
        if (!destroyWhenAllActionsDepleted) return;

        cleanupTimer -= Time.deltaTime;
        if (cleanupTimer > 0f) return;
        cleanupTimer = cleanupInterval;

        CleanupAndMaybeDestroy();
    }

    public Transform GetUIAnchor() => uiAnchor != null ? uiAnchor : transform;

    /// <summary>Akcja dodana w czasie gry, np. przeszukanie ciala.</summary>
    public void AddAction(IInteractableAction action) => actions.Add(action);

    public IReadOnlyList<IInteractableAction> GetActions(Interactor interactor)
    {
        RemoveMissingActionsFromCache();

        return actions;
    }

    public List<IInteractableAction> GetExecutableActions(Interactor interactor)
    {
        RemoveMissingActionsFromCache();

        var result = new List<IInteractableAction>(actions.Count);

        for (int i = 0; i < actions.Count; i++)
        {
            var a = actions[i];
            if (a == null) continue;
            if (a.IsDepleted) continue;
            if (!a.CanExecute(interactor)) continue;

            result.Add(a);
        }

        result.Sort((a, b) => b.Priority.CompareTo(a.Priority));
        return result;
    }

    public bool CanInteract(Interactor interactor)
    {
        return GetExecutableActions(interactor).Count > 0;
    }

    public string GetInteractPrompt(Interactor interactor)
    {
        var exec = GetExecutableActions(interactor);

        if (exec.Count == 0) return string.Empty;

        if (exec[0] is IInteractableActionListed listed)
            return InteractKeyLabel + " - " + listed.GetListPrompt(interactor);

        if (useShortcutWhenOnlyOneExecutableAction && exec.Count == 1)
            return InteractKeyLabel + " - " + exec[0].GetExecutePrompt(interactor);

        return defaultPromt.StartsWith("F - ") ? InteractKeyLabel + defaultPromt.Substring(1) : defaultPromt;
    }

    public InteractResult Interact(Interactor interactor)
    {
        var exec = GetExecutableActions(interactor);
        if (exec.Count == 0) return InteractResult.None;

        if (useShortcutWhenOnlyOneExecutableAction && exec.Count == 1 && exec[0] is not IInteractableActionListed)
        {
            if (!exec[0].Execute(interactor)) return InteractResult.None;

            RemoveIfDepleted();
            return InteractResult.Executed;
        }

        foreach (IInteractableAction action in exec)
            if (action is IInteractableActionListed listed) listed.OnListOpened(interactor);

        return InteractResult.NeedsChoice;
    }

    /// <summary>Znika od razu po zabraniu, bez czekania na cleanupInterval.</summary>
    public void RemoveIfDepleted()
    {
        if (destroyWhenAllActionsDepleted) CleanupAndMaybeDestroy();
    }

    private void CleanupAndMaybeDestroy()
    {
        for (int i = actions.Count - 1; i >= 0; i--)
        {
            if (actions[i] == null)
                actions.RemoveAt(i);
        }

        if (actions.Count == 0)
        {
            Destroy(gameObject);
            return;
        }

        for (int i = 0; i < actions.Count; i++)
        {
            var a = actions[i];
            if (a == null) continue;

            if (!a.IsDepleted)
                return;
        }

        Destroy(gameObject);
    }

    private void RemoveMissingActionsFromCache()
    {
        for (int i = actions.Count - 1; i >= 0; i--)
        {
            if (IsMissing(actions[i]))
                actions.RemoveAt(i);
        }
    }

    private static bool IsMissing(IInteractableAction action)
    {
        return (action as UnityEngine.Object) == null;
    }
}