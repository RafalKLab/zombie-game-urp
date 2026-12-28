using System;
using UnityEngine;

/// <summary>Halas w grze: strzal, bieg, walka. Kto slucha (zombie), sam sprawdza, czy jest dosc blisko.</summary>
public static class Noise
{
    /// <summary>Od tego promienia halas jest glosny (strzal) i zombie do niego biegnie, a nie idzie.</summary>
    public const float LoudRadius = 25f;

    /// <summary>Miejsce, promien slyszalnosci w metrach i sprawca.</summary>
    public static event Action<Vector3, float, Transform> OnNoise;

    public static void Make(Vector3 position, float radius, Transform source)
    {
        if (radius > 0f) OnNoise?.Invoke(position, radius, source);
    }
}
