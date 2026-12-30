using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Pokoj w domu, ktory trzeba oczyscic przed budowa. Oczyszczony = wszystkie meble z listy Clutter sa rozbite.
/// Stoi na tym samym obiekcie co BaseSlotPoint pokoju.
/// </summary>
public class RoomArea : MonoBehaviour
{
    /// <summary>Po rozbiciu kolejnego grata w ktoryms pokoju.</summary>
    public static event Action<RoomArea> OnClutterBroken;

    [SerializeField] private string displayName = "Room";
    [Tooltip("Stare meble do rozbicia. Dopiero bez nich mozna budowac.")]
    [SerializeField] private List<InteractableActionDemolish> clutter = new();
    [Tooltip("Gruz, stary dywan itp. Ekipa sprzata to, gdy zaczyna budowe.")]
    [SerializeField] private List<GameObject> removedByCrew = new();
    [Tooltip("Wnetrze pokoju wzgledem tego obiektu. Ludzie z ekipy staja tylko w srodku.")]
    [SerializeField] private Bounds inside = new(new Vector3(0f, 1f, 0f), new Vector3(4.6f, 2.5f, 4.6f));

    private int clutterTotal;

    public string DisplayName => displayName;
    public int ClutterTotal => clutterTotal;
    public int ClutterLeft => clutter.Count(item => item != null && !item.IsBroken);
    public bool IsClear => ClutterLeft == 0;
    public bool IsRubbleRemoved { get; private set; }

    private void Awake()
    {
        clutter.RemoveAll(item => item == null);
        clutterTotal = clutter.Count;
        foreach (InteractableActionDemolish item in clutter) item.OnBroken += Clutter_OnBroken;
    }

    private void Clutter_OnBroken() => OnClutterBroken?.Invoke(this);

    public bool Contains(Vector3 worldPoint) => inside.Contains(transform.InverseTransformPoint(worldPoint));

    public void RemoveRubble()
    {
        IsRubbleRemoved = true;
        foreach (GameObject item in removedByCrew)
        {
            if (item != null) item.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(inside.center, inside.size);
    }
}
