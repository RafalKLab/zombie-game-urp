using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Drabina na wieze. Wchodzi po niej gracz. Gdy przelaczy sie na kogos innego, postac z wiezy sama schodzi,
/// bo stamtad nie doszlaby do lozka ani do budowy. Wartownik (CharacterGuard) zostaje.
/// </summary>
public class TowerLadder : MonoBehaviour
{
    [Tooltip("Stopy na podlodze pokoju, przodem do drabiny.")]
    [SerializeField] private Transform bottom;
    [Tooltip("Stopy na pokladzie, juz za drabina.")]
    [SerializeField] private Transform top;
    [Tooltip("Srodek drabiny na wysokosci podlogi.")]
    [SerializeField] private Transform rungs;
    [SerializeField] private float ladderHeight = 5.25f;
    [Tooltip("Po tylu sekundach postac bez gracza schodzi.")]
    [SerializeField] private float leaveAfter = 3f;

    private readonly List<CharacterCore> above = new();
    private readonly List<Renderer> hidden = new();
    private float aloneSince;

    public event Action<CharacterCore> OnEntered;
    public event Action<CharacterCore> OnLeft;
    public IReadOnlyList<CharacterCore> Above => above;

    public Vector3 Bottom => bottom.position;
    public Vector3 Top => top.position;
    public Quaternion Facing => bottom.rotation;
    public Vector3 Rungs => rungs.position;
    public Transform RungsSpace => rungs;
    public float LadderHeight => ladderHeight;
    public CharacterClimber User { get; set; }

    /// <summary>W czasie budowy jeszcze nie ma balustrady, wiec nikt nie wchodzi.</summary>
    public bool IsUsable => User == null && GetComponentInParent<ConstructionSite>() == null;

    public bool IsAbove(CharacterCore person) => above.Contains(person);

    public void Entered(CharacterCore person)
    {
        above.Add(person);
        OnEntered?.Invoke(person);
    }

    public void Left(CharacterCore person)
    {
        if (above.Remove(person)) OnLeft?.Invoke(person);
    }

    /// <summary>W widoku pokoi z gory nie ma dachu, wiec ludzie z wiezy wisieliby w powietrzu.</summary>
    public void SetPeopleVisible(bool visible)
    {
        foreach (Renderer part in hidden)
            if (part != null) part.forceRenderingOff = false;
        hidden.Clear();
        if (visible) return;

        foreach (CharacterCore person in above)
        {
            if (person == null) continue;
            foreach (Renderer part in person.GetComponentsInChildren<Renderer>())
            {
                part.forceRenderingOff = true;
                hidden.Add(part);
            }
        }
    }

    public bool TryClimb(CharacterCore person, bool up)
    {
        if (!IsUsable || person.IsDead || person.IsOccupied) return false;

        if (!person.TryGetComponent(out CharacterClimber climber)) climber = person.gameObject.AddComponent<CharacterClimber>();
        climber.Climb(this, up);
        return true;
    }

    private void Update()
    {
        above.RemoveAll(person => person == null || person.IsDead);
        CharacterCore alone = above.Find(person => !person.IsDirectControl && !person.IsOccupied && !person.IsOnWatch);
        if (alone == null) aloneSince = Time.time;
        else if (Time.time - aloneSince > leaveAfter) TryClimb(alone, false);
    }

    // rozbiorka albo przebudowa: kto jest na gorze, ten laduje w pokoju
    private void OnDisable()
    {
        SetPeopleVisible(true);
        if (User != null) User.Drop();
        foreach (CharacterCore person in above.ToArray())
        {
            if (person != null && !person.IsDead) person.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(Bottom);
            Left(person);
        }
        above.Clear();
    }
}
