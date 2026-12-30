using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Kod sejfu = urodziny corki kierownika (dzien i miesiac). Losowany w kazdej nowej grze razem z innymi datami,
/// ktore sa zakreslone w kalendarzu obok, wiec trzeba sie domyslic, ktora z nich jest wazna.
/// </summary>
public class SafeCode : MonoBehaviour, ISceneState
{
    [Serializable]
    public struct MarkedDate
    {
        public int day;
        public int month;
        public string initial;

        public string Text => $"{day:00}.{month:00}";
    }

    private const int Months = 12;
    // kazdy miesiac ma tyle dni
    private const int LastDay = 28;

    [Tooltip("Czyja data jest kodem.")]
    [SerializeField] private string codeInitial = "E";
    [Tooltip("Pozostale zakreslone daty, dla zmylki.")]
    [SerializeField] private string[] otherInitials = { "T", "L", "M", "K", "D" };

    // pierwsza data jest kodem
    private List<MarkedDate> dates;

    public IReadOnlyList<MarkedDate> Dates => dates;
    public string Code => $"{dates[0].day:00}{dates[0].month:00}";
    bool ISceneState.IsGone => false;

    [Serializable]
    private class SavedState
    {
        public List<MarkedDate> dates;
    }

    private void Awake()
    {
        // w jednym miesiacu najwyzej jedna data, zeby kalendarz byl czytelny
        List<int> months = Enumerable.Range(1, Months).OrderBy(_ => Random.value).ToList();
        dates = otherInitials.Prepend(codeInitial).Take(Months)
            .Select((initial, i) => new MarkedDate { day = Random.Range(1, LastDay + 1), month = months[i], initial = initial })
            .ToList();
    }

    public string SaveState() => JsonUtility.ToJson(new SavedState { dates = dates });

    public void LoadState(string state)
    {
        SavedState saved = JsonUtility.FromJson<SavedState>(state);
        if (saved?.dates != null && saved.dates.Count > 0) dates = saved.dates;
    }
}
