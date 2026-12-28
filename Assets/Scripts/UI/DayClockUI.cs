using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Numer dnia, godzina i slonce albo ksiezyc. Widac je tylko w menu (postacie i widok bazy), nie w czasie gry.</summary>
public class DayClockUI : MonoBehaviour
{
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [SerializeField] private GameObject content;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI dayText;

    [Header("Icon")]
    [SerializeField] private Image icon;
    [SerializeField] private Sprite daySprite;
    [SerializeField] private Sprite nightSprite;
    [SerializeField] private Color dayColor = new Color(0.89f, 0.69f, 0.29f);
    [SerializeField] private Color nightColor = new Color(0.62f, 0.74f, 0.90f);

    private int shownDay = -1;
    private int shownMinutes = -1;

    private void Update()
    {
        DayNightManager dayNight = DayNightManager.Instance;

        bool visible = dayNight != null && !mainOverviewUI.IsGameplayUi;
        if (content.activeSelf != visible) content.SetActive(visible);
        if (!visible) return;

        // co 10 minut gry, zeby cyfry nie migaly
        int minutes = Mathf.FloorToInt(dayNight.Hour * 6f) * 10;
        if (minutes == shownMinutes && dayNight.CurrentDay == shownDay) return;

        shownMinutes = minutes;
        shownDay = dayNight.CurrentDay;
        timeText.text = $"{minutes / 60 % 24:00}:{minutes % 60:00}";
        dayText.text = $"Day {shownDay}";
        icon.sprite = dayNight.IsNight ? nightSprite : daySprite;
        icon.color = dayNight.IsNight ? nightColor : dayColor;
    }
}
