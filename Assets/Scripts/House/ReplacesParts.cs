using System;
using UnityEngine;

/// <summary>Na czesci ulepszenia: ktore stare czesci budynku znikaja, gdy ona stoi.</summary>
public class ReplacesParts : MonoBehaviour
{
    [Tooltip("Nazwy obiektow w modelu budynku, np. House_Window_01.")]
    [SerializeField] private string[] partNames = Array.Empty<string>();

    private BuildingParts building;

    private void OnEnable()
    {
        building = GetComponentInParent<BuildingParts>();
        if (building == null) return;
        foreach (string partName in partNames) building.Hide(partName);
    }

    private void OnDisable()
    {
        if (building == null) return;
        foreach (string partName in partNames) building.Restore(partName);
        building = null;
    }
}
