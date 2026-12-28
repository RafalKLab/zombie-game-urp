using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Budynek, ktorego czesci zaslania ulepszenie (stare okna, dach). Nic nie jest usuwane:
/// po rozbiorce ulepszenia stare czesci wracaja.
/// </summary>
public class BuildingParts : MonoBehaviour
{
    [SerializeField] private Transform building;

    // przy przebudowie nowa czesc pojawia sie, zanim zniknie stara, wiec liczy sie, ile czesci cos zaslania
    private readonly Dictionary<string, int> hidden = new();

    public void Hide(string partName) => Change(partName, 1);
    public void Restore(string partName) => Change(partName, -1);

    private void Change(string partName, int change)
    {
        hidden.TryGetValue(partName, out int count);
        hidden[partName] = count += change;
        if (building == null) return;

        foreach (Transform part in building.GetComponentsInChildren<Transform>(true))
        {
            if (part.name != partName) continue;
            // nie "enabled", bo tym steruje podglad pokoi (BaseBuildingGroup)
            if (part.TryGetComponent(out Renderer partRenderer)) partRenderer.forceRenderingOff = count > 0;
            if (part.TryGetComponent(out Collider partCollider)) partCollider.enabled = count == 0;
        }
    }
}
