using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Zblizenie rzeczy do czytania (ReadableNote).</summary>
public class ReadableUI : CloseUpUI
{
    private const int Months = 12;

    [Header("Paper")]
    [SerializeField] private GameObject paperView;
    [SerializeField] private TextMeshProUGUI paperText;

    [Header("Picture")]
    [SerializeField] private GameObject pictureView;
    [SerializeField] private Image picture;
    [SerializeField] private AspectRatioFitter pictureAspect;
    [SerializeField] private TextMeshProUGUI captionText;

    [Header("Calendar")]
    [SerializeField] private GameObject calendarView;
    [SerializeField] private CalendarMonthUI monthTemplate;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;

    private readonly List<CalendarMonthUI> months = new();

    protected override void Awake()
    {
        base.Awake();
        for (int i = 0; i < Months; i++) months.Add(Instantiate(monthTemplate, monthTemplate.transform.parent));
        monthTemplate.gameObject.SetActive(false);
    }

    public void Show(ReadableNote note, Interactor interactor)
    {
        // najpierw otwarcie, bo dopiero ono budzi ten obiekt (Awake)
        Open(interactor);

        bool isPicture = note.Picture != null;
        bool isCalendar = note.Calendar != null;
        pictureView.SetActive(isPicture);
        calendarView.SetActive(isCalendar);
        paperView.SetActive(!isPicture && !isCalendar);

        if (isPicture) ShowPicture(note);
        else if (isCalendar) ShowCalendar(note.Calendar);
        else paperText.text = note.Text;

        audioSource.PlayOneShot(openSound);
    }

    private void ShowPicture(ReadableNote note)
    {
        picture.sprite = note.Picture;
        pictureAspect.aspectRatio = note.Picture.rect.width / note.Picture.rect.height;
        captionText.text = note.Caption;
        captionText.gameObject.SetActive(!string.IsNullOrEmpty(note.Caption));
    }

    private void ShowCalendar(SafeCode code)
    {
        for (int i = 0; i < months.Count; i++)
        {
            int month = i + 1;
            SafeCode.MarkedDate[] marked = code.Dates.Where(date => date.month == month).ToArray();
            months[i].Show(month, marked.Length > 0 ? marked[0] : null);
        }
    }
}
