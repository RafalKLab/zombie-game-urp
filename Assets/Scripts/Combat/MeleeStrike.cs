using System;
using UnityEngine;

/// <summary>Cios wroga lecacy w postac.</summary>
public struct MeleeStrike
{
    public Transform attacker;
    public float damage;
    /// <summary>Kierunek i ile metrow odpycha.</summary>
    public Vector3 push;
    public float stun;
    /// <summary>Ile kondycji kosztuje zablokowanie.</summary>
    public float blockCost;
}

public enum MeleeStrikeResult { Hit, Blocked, Parried }

/// <summary>Blok bronia biala (prawy przycisk).</summary>
[Serializable]
public class MeleeBlock
{
    public bool canBlock = true;
    [Tooltip("Idealny blok: tyle sekund od wcisniecia przycisku cios wroga go oglusza.")]
    [Min(0f)] public float parryWindow = 0.28f;
    [Tooltip("Na ile sekund ogluszony jest wrog po idealnym bloku.")]
    [Min(0f)] public float parryStun = 2.2f;
    [Tooltip("Mnoznik obrazen gracza w ogluszonego idealnym blokiem.")]
    [Min(1f)] public float counterDamage = 2f;
    [Tooltip("Ile kondycji na sekunde kosztuje samo trzymanie bloku.")]
    [Min(0f)] public float holdCostPerSecond = 5f;
    [Tooltip("Jaka czesc obrazen przechodzi przez zwykly blok. 0 = nic.")]
    [Range(0f, 1f)] public float damageThrough = 0f;
    [Tooltip("Blok chroni z przodu, w takim kacie (stopnie).")]
    [Range(30f, 360f)] public float arc = 160f;
    [Tooltip("Gdy braknie kondycji, blok peka i ogluszenie trwa tyle sekund.")]
    [Min(0f)] public float breakStun = 1f;
}
