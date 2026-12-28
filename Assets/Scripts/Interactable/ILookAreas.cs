using System.Collections.Generic;
using UnityEngine;

/// <summary>Obszar, na ktory trzeba patrzec. Bounds sa w ukladzie Space.</summary>
public struct LookArea
{
    public Transform space;
    public Bounds bounds;

    public LookArea(Transform space, Bounds bounds)
    {
        this.space = space;
        this.bounds = bounds;
    }
}

/// <summary>Dla rzeczy, ktorych kolizja interakcji jest duzo wieksza od nich samych (drabina, drzwi, plac budowy).</summary>
public interface ILookAreas
{
    void CollectLookAreas(List<LookArea> areas);
}
