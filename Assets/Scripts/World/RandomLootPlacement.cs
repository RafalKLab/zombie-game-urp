using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Na starcie gry rozklada przedmioty (dzieci "itemsRoot") w losowych punktach (dzieci "pointsRoot").
/// Przedmioty i punkty mozna dowolnie dodawac i przesuwac w scenie.
/// </summary>
public class RandomLootPlacement : MonoBehaviour
{
    [SerializeField] private Transform itemsRoot;
    [SerializeField] private Transform pointsRoot;

    private void Awake()
    {
        if (itemsRoot == null || pointsRoot == null) return;

        List<Transform> freePoints = new List<Transform>();
        foreach (Transform point in pointsRoot)
            freePoints.Add(point);

        foreach (Transform item in itemsRoot)
        {
            if (freePoints.Count == 0)
            {
                Debug.LogWarning("RandomLootPlacement: za malo punktow na przedmioty.", this);
                return;
            }

            int index = Random.Range(0, freePoints.Count);
            item.SetPositionAndRotation(
                freePoints[index].position,
                Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            freePoints.RemoveAt(index);
        }
    }
}
