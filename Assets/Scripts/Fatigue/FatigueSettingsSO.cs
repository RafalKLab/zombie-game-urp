using System;
using UnityEngine;

public enum FatigueLevel
{
    Rested,
    Tired,
    VeryTired,
    Exhausted,
}

/// <summary>
/// Zasady zmeczenia. Wszystkie czasy sa w godzinach gry, wiec dlugosc dnia i nocy mozna zmieniac bez poprawek tutaj.
/// Jeden plik w Resources, wspolny dla wszystkich scen.
/// </summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Fatigue Settings")]
public class FatigueSettingsSO : ScriptableObject
{
    private const string ResourceName = "FatigueSettings";

    [Serializable]
    public class Stage
    {
        [Tooltip("Napis w grze, np. Tired.")]
        public string label;
        [Tooltip("Od ilu godzin gry bez snu.")]
        [Min(0f)] public float fromHours;
        [Tooltip("Ile kondycji mozna miec najwyzej, 1 = pelna.")]
        [Range(0f, 1f)] public float maxStamina = 1f;
        [Tooltip("Tempo, w jakim kondycja wraca, 1 = normalne.")]
        [Range(0.1f, 1f)] public float recovery = 1f;
        public bool blocksSprint;
        [Tooltip("Przyciemnienie brzegow ekranu.")]
        [Range(0f, 1f)] public float darkEdges;
        public Color color = Color.white;
        [Tooltip("Po ilu godzinach gry idzie spac, gdy gracz nim nie gra (najmniej, najwiecej).")]
        public Vector2 goesToBedAfter = new(0.5f, 1.5f);
    }

    [SerializeField] private Stage rested = new() { label = "Rested" };
    [SerializeField] private Stage tired = new() { label = "Tired", fromHours = 18f, maxStamina = 0.75f };
    [SerializeField] private Stage veryTired = new() { label = "Very tired", fromHours = 30f, maxStamina = 0.5f, recovery = 0.6f };
    [SerializeField] private Stage exhausted = new() { label = "Exhausted", fromHours = 42f, maxStamina = 0.3f, recovery = 0.4f, blocksSprint = true };

    [Tooltip("Wiecej godzin sie nie nalicza. Troche ponad Exhausted, zeby krotka drzemka od razu go nie zdjela.")]
    [SerializeField, Min(1f)] private float maxHours = 45f;

    [Header("Rest")]
    [Tooltip("Ile godzin zmeczenia zabiera godzina snu. Przy 6 cale zmeczenie znika po 7-8 godzinach.")]
    [SerializeField, Min(0.1f)] private float restPerHour = 6f;
    [Tooltip("Tempo odpoczynku bez lozka, 1 = tak jak w lozku.")]
    [SerializeField, Range(0f, 1f)] private float withoutBed = 0.5f;

    [Header("Look")]
    public Sprite icon;

    private static FatigueSettingsSO instance;

    public static FatigueSettingsSO Instance => instance != null ? instance : instance = Resources.Load<FatigueSettingsSO>(ResourceName);

    public float RestPerHour => restPerHour;
    public float RestPerHourWithoutBed => restPerHour * withoutBed;
    public float MaxHours => maxHours;

    public Stage Get(FatigueLevel level) => level switch
    {
        FatigueLevel.Tired => tired,
        FatigueLevel.VeryTired => veryTired,
        FatigueLevel.Exhausted => exhausted,
        _ => rested,
    };

    public FatigueLevel LevelAt(float hoursAwake)
    {
        if (hoursAwake >= exhausted.fromHours) return FatigueLevel.Exhausted;
        if (hoursAwake >= veryTired.fromHours) return FatigueLevel.VeryTired;
        return hoursAwake >= tired.fromHours ? FatigueLevel.Tired : FatigueLevel.Rested;
    }
}
