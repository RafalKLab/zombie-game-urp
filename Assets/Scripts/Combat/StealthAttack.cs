using System;
using UnityEngine;

/// <summary>Ciche zabojstwo dana bronia: jaka animacja i kiedy trafia. Czasy w sekundach klipu.</summary>
[Serializable]
public class StealthAttack
{
    [Tooltip("Stan w Animatorze gracza.")]
    public string animatorState = "Stealth Axe";
    [Min(0.1f)] public float speed = 1f;
    [Min(0f)] public float startTime = 0.15f;
    [Min(0f)] public float hitTime = 0.82f;
    [Min(0f)] public float endTime = 1.5f;
    [Tooltip("Jak daleko za ofiara staje postac (metry).")]
    [Min(0.3f)] public float distance = 0.95f;
    [Tooltip("Od ktorej sekundy klipu upadku zaczyna ofiara. Mniej = dluzej stoi, np. na ostrzu noza.")]
    [Min(0f)] public float victimFallStart = 0.95f;
    public Vector2 cameraKick = new Vector2(0.3f, 1.2f);
}
