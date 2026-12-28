using System;
using UnityEngine;

/// <summary>
/// Na gotowej czesci budynku: skad ja buduja ludzie. Dla rzeczy w scianie albo na dachu,
/// gdzie nie da sie tego policzyc z kolizji. Taka czesc nie blokuje tez drogi w czasie budowy.
/// </summary>
public class BuildWorkSpots : MonoBehaviour
{
    [Tooltip("Miejsce, w ktore uderza mlotek (wzgledem czesci).")]
    [SerializeField] private Bounds target = new(Vector3.up, Vector3.one);
    [Tooltip("Gdzie moze stanac pracownik (wzgledem czesci). Zajmuje najblizsze wolne.")]
    [SerializeField] private Vector3[] standPoints = Array.Empty<Vector3>();

    public Bounds Target => target;
    public Vector3[] StandPoints => standPoints;

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(target.center, target.size);
        Gizmos.color = Color.green;
        foreach (Vector3 point in standPoints) Gizmos.DrawWireSphere(point, 0.2f);
    }
}
