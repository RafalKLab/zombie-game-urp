using UnityEngine;

/// <summary>Dlugosc dnia i nocy. Jeden plik w Resources, wspolny dla wszystkich scen.</summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Day Night Settings")]
public class DayNightSettingsSO : ScriptableObject
{
    private const string ResourceName = "DayNightSettings";

    [Tooltip("Ile prawdziwych minut trwa dzien (6:00-18:00).")]
    [SerializeField, Min(0.1f)] private float dayMinutes = 15f;
    [Tooltip("Ile prawdziwych minut trwa noc (18:00-6:00).")]
    [SerializeField, Min(0.1f)] private float nightMinutes = 7f;

    private static DayNightSettingsSO instance;

    public static DayNightSettingsSO Instance => instance != null ? instance : instance = Resources.Load<DayNightSettingsSO>(ResourceName);

    public float DayMinutes => dayMinutes;
    public float NightMinutes => nightMinutes;
}
