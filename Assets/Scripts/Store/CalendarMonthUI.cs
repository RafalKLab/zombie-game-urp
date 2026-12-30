using System;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>Jeden miesiac w kalendarzu na scianie, z najwyzej jedna zakreslona data.</summary>
public class CalendarMonthUI : MonoBehaviour
{
    // rok decyduje tylko o tym, w jakim dniu tygodnia zaczyna sie miesiac
    private const int Year = 2027;
    private const int WeekDays = 7;

    [SerializeField] private TextMeshProUGUI monthText;
    [SerializeField] private TextMeshProUGUI daysText;
    [Tooltip("Reczny dopisek obok nazwy miesiaca: data i inicjal.")]
    [SerializeField] private TextMeshProUGUI markText;
    [Tooltip("Kolko wokol dnia. Zaczepione w lewym gornym rogu tekstu z dniami.")]
    [SerializeField] private RectTransform ring;
    [SerializeField] private Vector2 daySize = new(40f, 27f);
    [Tooltip("Przesuniecie kolka, zeby srodek trafil w cyfre.")]
    [SerializeField] private Vector2 ringOffset;

    public void Show(int month, SafeCode.MarkedDate? marked)
    {
        // tydzien od poniedzialku
        int firstColumn = ((int)new DateTime(Year, month, 1).DayOfWeek + WeekDays - 1) % WeekDays;

        var days = new StringBuilder($"<line-height={Number(daySize.y)}>");
        for (int day = 1; day <= DateTime.DaysInMonth(Year, month); day++)
        {
            int cell = firstColumn + day - 1;
            if (day > 1 && cell % WeekDays == 0) days.Append('\n');
            days.Append($"<pos={Number(cell % WeekDays * daySize.x)}>{day}");
        }

        monthText.text = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month).ToUpperInvariant();
        daysText.text = days.ToString();

        ring.gameObject.SetActive(marked.HasValue);
        markText.text = marked.HasValue ? $"{marked.Value.Text}  {marked.Value.initial}" : "";
        if (!marked.HasValue) return;

        int markedCell = firstColumn + marked.Value.day - 1;
        ring.anchoredPosition = ringOffset + new Vector2(markedCell % WeekDays * daySize.x, -(markedCell / WeekDays) * daySize.y);
    }

    private static string Number(float value) => value.ToString(CultureInfo.InvariantCulture);
}
