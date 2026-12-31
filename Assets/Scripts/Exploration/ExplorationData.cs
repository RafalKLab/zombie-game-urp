using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Kto szuka surowcow i co ostatnio przyniesiono. Zwykle dane, trafiaja do zapisu gry.</summary>
[Serializable]
public class ExplorationData
{
    [Tooltip("Czy ktos juz kiedys wyruszyl. Konczy misje.")]
    public bool wasEverSent;
    public List<TripData> trips = new();
    [Tooltip("Ostatnie powroty, najnowszy pierwszy.")]
    public List<TripReport> reports = new();

    public bool IsAnyoneOut => trips.Exists(trip => trip.IsOut);
}

public enum TripPhase
{
    /// <summary>Jeszcze idzie przez baze do drogi, stoi w scenie jak zwykle.</summary>
    WalkingOut,
    Exploring,
    GoingHome,
    /// <summary>Wrocila, zostalo oddac lup.</summary>
    Home,
}

public enum TurnBackReason
{
    TimeUp,
    Hurt,
    FullPack,
    Called,
}

/// <summary>Jedna wyprawa. Wszystkie czasy to godziny gry od jej poczatku (DayNightManager.TotalHours).</summary>
[Serializable]
public class TripData
{
    public string personId;
    public TripPhase phase;
    [Tooltip("Stan osoby. Pusty, dopoki nie wyszla z bazy.")]
    public PersonData person;
    [Tooltip("Osoba stoi juz w bazie (gracz ja przejal), zostalo tylko oddac lup.")]
    public bool personIsHome;

    public float startedAt;
    [Tooltip("Do kiedy policzono te wyprawe.")]
    public float clock;
    public float nextEvent;
    public float latestReturn;
    public float returnAt;
    public TurnBackReason turnBackReason;
    public float nextContact;

    [Tooltip("Co robi teraz, zdanie do rozmowy.")]
    public string doing = "";
    [Tooltip("Najwazniejsze zdarzenia po kolei.")]
    public List<string> log = new();
    public List<ResourceData> loot = new();
    [Tooltip("Znaleziona bron, id z GameCatalogSO.")]
    public List<string> weapons = new();
    [Tooltip("Doswiadczenie zdobyte na wyprawie, dopisuje sie po powrocie.")]
    public List<SkillData> experience = new();

    public bool IsOut => phase is TripPhase.Exploring or TripPhase.GoingHome;

    public int LevelOf(SkillType type)
    {
        SkillData skill = person.skills.Find(entry => entry.type == type.ToString());
        return skill != null ? skill.level : 1;
    }

    public void AddExperience(SkillType type, int amount)
    {
        SkillData skill = experience.Find(entry => entry.type == type.ToString());
        if (skill == null) experience.Add(skill = new SkillData { type = type.ToString() });
        skill.experience += amount;
    }
}

[Serializable]
public class TripReport
{
    public string title;
    public string text;
}
