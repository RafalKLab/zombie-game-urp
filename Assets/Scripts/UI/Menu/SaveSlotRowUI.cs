using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jeden slot na liscie zapisow.</summary>
public class SaveSlotRowUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI detailText;
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private Button deleteButton;
    [Tooltip("Pasek przy slocie, w ktorym toczy sie ta gra.")]
    [SerializeField] private GameObject currentMark;

    public void Init(int slot, Action<int> onChosen, Action<int> onDelete)
    {
        button.onClick.AddListener(() => onChosen(slot));
        deleteButton.onClick.AddListener(() => onDelete(slot));
    }

    public void Show(int slot, SaveData data, bool isBroken, bool canChoose)
    {
        string name = slot == SaveFiles.AutoSlot ? "Autosave" : $"Slot {slot + 1}";
        titleText.text = data == null
            ? $"{name}  -  {(isBroken ? "Damaged save" : "Empty")}"
            : $"{name}  -  Day {data.day}, {FormatHour(data.timeOfDay)}";
        detailText.text = data == null ? "" : $"{data.placeName}  -  {FormatPeople(data.people.Count)}  -  played {FormatPlayed(data.playSeconds)}";
        dateText.text = data == null ? "" : SaveFiles.TimeOf(data).ToString("dd.MM.yyyy  HH:mm");

        button.interactable = canChoose;
        group.alpha = canChoose ? 1f : 0.45f;
        deleteButton.gameObject.SetActive(data != null || isBroken);
        currentMark.SetActive(slot == GameSave.CurrentSlot);
    }

    private static string FormatHour(float timeOfDay)
    {
        int minutes = Mathf.FloorToInt(DayNightManager.HourOf(timeOfDay) * 60f);
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }

    private static string FormatPeople(int count) => count == 1 ? "1 person" : $"{count} people";

    private static string FormatPlayed(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        return minutes < 60 ? $"{minutes} min" : $"{minutes / 60} h {minutes % 60} min";
    }
}
