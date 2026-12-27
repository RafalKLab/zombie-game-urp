using TMPro;
using UnityEngine;

/// <summary>Numer dnia i godzina. Widac je tylko w menu (postacie i widok bazy), nie w czasie gry.</summary>
public class DayClockUI : MonoBehaviour
{
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [SerializeField] private TextMeshProUGUI text;

    private int shownDay = -1;
    private int shownMinutes = -1;

    private void Update()
    {
        DayNightManager dayNight = DayNightManager.Instance;

        text.enabled = dayNight != null && !mainOverviewUI.IsGameplayUi;
        if (!text.enabled) return;

        // co 10 minut gry, zeby cyfry nie migaly
        int minutes = Mathf.FloorToInt(dayNight.Hour * 6f) * 10;
        if (minutes == shownMinutes && dayNight.CurrentDay == shownDay) return;

        shownMinutes = minutes;
        shownDay = dayNight.CurrentDay;
        text.text = $"Day {shownDay}   {minutes / 60 % 24:00}:{minutes % 60:00}";
    }
}
