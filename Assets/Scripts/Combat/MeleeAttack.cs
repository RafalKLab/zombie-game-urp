using System;
using UnityEngine;

/// <summary>
/// Jeden cios broni biala. Czasy sa w sekundach animacji (tak jak w podgladzie klipu),
/// a Speed przyspiesza calosc razem z nimi.
/// </summary>
[Serializable]
public class MeleeAttack
{
    [Header("Animation")]
    [Tooltip("Nazwa stanu w Character Animator Controller, warstwa Base Layer.")]
    public string animatorState;
    [Min(0.1f)] public float speed = 1f;
    [Tooltip("Od ktorego momentu klipu zaczyna sie cios.")]
    [Min(0f)] public float startTime;
    [Tooltip("Moment trafienia.")]
    [Min(0f)] public float hitTime = 0.4f;
    [Tooltip("Od tego momentu mozna wyprowadzic nastepny cios albo ruszyc.")]
    [Min(0f)] public float chainTime = 0.7f;
    [Tooltip("Koniec ciosu, jesli gracz nic nie robi.")]
    [Min(0f)] public float endTime = 1f;

    [Header("Hit")]
    [Min(0f)] public float damage = 35f;
    [Min(0f)] public float reach = 1.8f;
    [Tooltip("Szerokosc zamachu w stopniach.")]
    [Range(10f, 360f)] public float arc = 110f;
    [Min(1)] public int maxTargets = 1;
    [Tooltip("Ile kondycji kosztuje zamach, takze nietrafiony.")]
    [Min(0f)] public float staminaCost = 14f;

    [Header("Feel")]
    [Tooltip("Jak dlugo wrog jest ogluszony.")]
    [Min(0f)] public float stagger = 0.6f;
    [Tooltip("O ile metrow odpycha wroga.")]
    [Min(0f)] public float push = 0.5f;
    [Tooltip("Krok w strone wroga, w metrach.")]
    [Min(0f)] public float lunge = 0.6f;
    [Tooltip("Krotkie zatrzymanie animacji przy trafieniu, w sekundach.")]
    [Min(0f)] public float hitStop = 0.06f;
    [Tooltip("Szarpniecie kamery przy trafieniu: x = w bok, y = w gore, w stopniach.")]
    public Vector2 cameraKick = new Vector2(0.4f, 0.4f);
    public bool heavy;
}
