using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Dol albo gora drabiny: podpowiedz i klawisz.</summary>
public class LadderEnd : MonoBehaviour, IInteractable, ILookAreas
{
    [SerializeField] private TowerLadder ladder;
    [SerializeField] private bool isTop;
    [SerializeField] private Transform promptAnchor;

    public int Priority => 0;

    public bool CanInteract(Interactor interactor)
    {
        return ladder.IsUsable && !interactor.Character.IsOccupied && ladder.IsAbove(interactor.Character) == isTop;
    }

    public string GetInteractPrompt(Interactor interactor) => $"{Interactable.InteractKeyLabel} - {(isTop ? "Climb down" : "Climb up")}";
    public Transform GetUIAnchor() => promptAnchor;

    public void CollectLookAreas(List<LookArea> areas)
    {
        // z dolu cala dolna czesc drabiny, z gory jej koniec w otworze
        float from = isTop ? ladder.LadderHeight - 1.3f : 0f;
        float to = isTop ? ladder.LadderHeight : 2.4f;
        var center = new Vector3(0f, (from + to) * 0.5f, 0f);
        areas.Add(new LookArea(ladder.RungsSpace, new Bounds(center, new Vector3(0.6f, to - from, 0.2f))));
    }

    public IReadOnlyList<IInteractableAction> GetActions(Interactor interactor) => Array.Empty<IInteractableAction>();

    public InteractResult Interact(Interactor interactor)
    {
        return ladder.TryClimb(interactor.Character, !isTop) ? InteractResult.Executed : InteractResult.None;
    }
}
