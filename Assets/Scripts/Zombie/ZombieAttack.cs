using System;
using UnityEngine;

/// <summary>Jeden atak zombie. Czasy sa w sekundach klipu, Speed przyspiesza calosc razem z nimi.</summary>
[Serializable]
public class ZombieAttack
{
    [Tooltip("Nazwa stanu w Zombie Animator Controller.")]
    public string animatorState;
    [Min(0.1f)] public float speed = 1.4f;
    [Min(0f)] public float startTime;
    [Tooltip("Momenty trafienia. Dwa wpisy = dwa ciosy jeden po drugim.")]
    public float[] hitTimes = { 1f };
    [Min(0f)] public float endTime = 1.7f;

    [Header("When")]
    [Min(0f)] public float minDistance;
    [Min(0f)] public float maxDistance = 1.5f;
    [Tooltip("Jak czesto wybiera ten atak w porownaniu z innymi.")]
    [Min(0f)] public float weight = 1f;

    [Header("Hit")]
    [Min(0f)] public float damage = 25f;
    [Min(0f)] public float reach = 1.6f;
    [Range(10f, 360f)] public float arc = 110f;
    [Tooltip("O ile metrow odpycha.")]
    [Min(0f)] public float push = 0.5f;
    [Min(0f)] public float stun = 0.4f;
    [Tooltip("Ile kondycji kosztuje gracza zablokowanie.")]
    [Min(0f)] public float blockCost = 18f;
    [Tooltip("Predkosc rzucenia sie do przodu przed trafieniem, 0 = stoi.")]
    [Min(0f)] public float lungeSpeed = 1f;
}
