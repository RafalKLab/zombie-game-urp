using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Zasady eksploracji: jak dlugo trwa, co sie na niej dzieje i co mozna znalezc. Jeden plik w Resources.</summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Exploration Settings")]
public class ExplorationSettingsSO : ScriptableObject
{
    private const string ResourceName = "ExplorationSettings";

    [Serializable]
    public class TripLength
    {
        [Tooltip("Od ktorego poziomu Exploration.")]
        [Min(1)] public int level = 1;
        [Tooltip("Najdluzsza wyprawa w godzinach gry.")]
        [Min(1f)] public float hours = 8f;
    }

    [Serializable]
    public class Loot
    {
        public ResourceTypeSO resource;
        [Tooltip("Jak czesto trafia sie ten surowiec w porownaniu z innymi.")]
        [Min(0f)] public float weight = 10f;
        [Tooltip("O ile czesciej na kazdy poziom Exploration, 0.1 = o 10%.")]
        [Min(0f)] public float perLevel;
        [Min(1)] public int min = 1;
        [Min(1)] public int max = 3;
    }

    [Header("Time (game hours)")]
    [Tooltip("Od najnizszego poziomu.")]
    public TripLength[] lengths = { new() { level = 1, hours = 8f }, new() { level = 4, hours = 16f }, new() { level = 7, hours = 24f } };
    [Tooltip("Najpozniejszy powrot wieczorem. Kto nie zdazy, zostaje na noc, jesli umie.")]
    [Range(18f, 24f)] public float homeBy = 23f;
    [Tooltip("Do tej godziny trwa noc w terenie.")]
    [Range(0f, 12f)] public float nightTo = 6f;
    [Tooltip("Kto nie umie nocowac, wyrusza najpozniej o tej godzinie.")]
    [Range(6f, 23f)] public float lastStart = 17f;
    [Min(0.1f)] public float walkHome = 1f;
    public Vector2 hoursBetweenEvents = new(0.7f, 1.3f);

    [Header("Who can go")]
    [Tooltip("Ponizej tej czesci pelnego zdrowia nikt nie idzie.")]
    [Range(0f, 1f)] public float minHealth = 0.5f;
    [Tooltip("Ponizej tej czesci pelnego zdrowia osoba sama zawraca.")]
    [Range(0f, 1f)] public float turnBackHealth = 0.35f;
    [Tooltip("Mniej zdrowia na eksploracji nigdy nie zostaje, bo tu nikt nie ginie.")]
    [Range(0.01f, 1f)] public float lowestHealth = 0.1f;

    [Header("Events (chance compared to the others)")]
    [Min(0f)] public float find = 50f;
    [Min(0f)] public float findPerLevel = 5f;
    [Min(0f)] public float emptyHouse = 18f;
    [Min(0f)] public float zombies = 18f;
    [Tooltip("Dodatkowo po zmroku.")]
    [Min(0f)] public float zombiesInTheDark = 8f;
    [Min(0f)] public float shortcut = 6f;
    [Min(0f)] public float badWeather = 8f;
    [Tooltip("Szansa na zombie przy obozie, na kazda godzine nocy.")]
    [Range(0f, 1f)] public float zombiesAtCamp = 0.08f;

    [Header("Loot")]
    public Loot[] loots = Array.Empty<Loot>();
    [Tooltip("O ile wiecej sztuk jest w kazdym znalezisku na poziom Exploration, 0.1 = o 10%.")]
    [Min(0f)] public float amountPerLevel = 0.1f;
    [Tooltip("Ile sztuk surowcow razem miesci plecak.")]
    [Min(1)] public int packSize = 26;
    [Min(0)] public int packSizePerLevel = 4;
    [Tooltip("Szansa, ze przy znalezisku jest tez bron.")]
    [Range(0f, 1f)] public float weaponChance = 0.01f;
    [Range(0f, 1f)] public float weaponChancePerLevel = 0.002f;
    public ItemDefinitionSO[] weapons = Array.Empty<ItemDefinitionSO>();
    [Tooltip("Czym je sie w terenie.")]
    public ResourceTypeSO food;

    [Header("Fights")]
    [Range(0f, 1f)] public float shootingChance = 0.6f;
    [Range(0f, 1f)] public float meleeChance = 0.55f;
    [Range(0f, 1f)] public float bareHandsChance = 0.3f;
    [Range(0f, 1f)] public float escapeChance = 0.45f;
    [Range(0f, 0.2f)] public float chancePerLevel = 0.045f;
    [Tooltip("Rany po przegranej walce, czesc pelnego zdrowia (najmniej, najwiecej).")]
    public Vector2 heavyWound = new(0.15f, 0.3f);
    [Tooltip("Zadrapania, gdy ucieczka sie udala.")]
    public Vector2 lightWound = new(0.03f, 0.08f);
    [Tooltip("Szansa, ze przy przegranej przepada czesc lupu.")]
    [Range(0f, 1f)] public float loseLootChance = 0.35f;

    [Header("Radio")]
    [Range(0f, 1f)] public float contactChance = 0.75f;
    [Tooltip("Ile godzin gry trzeba czekac po nieudanej probie.")]
    [Min(0f)] public float contactRetry = 0.5f;

    [Header("Experience")]
    [Min(0)] public int perHour = 4;
    [Min(0)] public int perFind = 3;
    [Min(0)] public int perKill = 8;
    [Min(0)] public int perEscape = 5;

    [Header("Look")]
    public Sprite icon;

    private static ExplorationSettingsSO instance;

    public static ExplorationSettingsSO Instance => instance != null ? instance : instance = Resources.Load<ExplorationSettingsSO>(ResourceName);

    public float MaxHours(int level)
    {
        float hours = lengths[0].hours;
        foreach (TripLength length in lengths)
            if (level >= length.level) hours = length.hours;
        return hours;
    }

    /// <summary>Czy na tym poziomie zostaje sie w terenie na noc.</summary>
    public bool StaysOvernight(int level) => MaxHours(level) > lengths[0].hours;

    /// <summary>Czy to pora, o ktorej w terenie spi sie w obozie.</summary>
    public bool IsCampTime(float totalHours)
    {
        float hour = Mathf.Repeat(totalHours, 24f);
        return hour >= homeBy || hour < nightTo;
    }

    /// <summary>Najpozniejszy powrot. Nikt nie wraca w srodku nocy: albo wieczorem, albo po swicie.</summary>
    public float LatestReturn(float start, int level)
    {
        float end = start + MaxHours(level);
        if (!IsCampTime(end)) return end;

        float evening = end - Mathf.Repeat(end - homeBy, 24f);
        return evening > start + walkHome ? evening : end;
    }

    public int PackSize(int level) => packSize + packSizePerLevel * (level - 1);
}
