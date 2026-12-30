using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum SaveSlotsMode
{
    NewGame,
    Load,
    Save,
}

/// <summary>Lista slotow: nowa gra, wczytanie albo zapis. Ta sama w menu glownym i w pauzie.</summary>
public class SaveSlotsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private SaveSlotRowUI rowTemplate;
    [SerializeField] private Button backButton;
    [SerializeField] private ConfirmWindowUI confirmWindow;
    [Tooltip("Krotka wiadomosc pod lista, np. ze zapis sie udal.")]
    [SerializeField] private TextMeshProUGUI messageText;

    [Tooltip("Robi sie wyzsze, gdy na liscie jest tez zapis automatyczny.")]
    [SerializeField] private RectTransform window;
    [SerializeField] private float autoRowHeight = 114f;

    private readonly List<SaveSlotRowUI> rows = new();
    private SaveSlotsMode mode;
    private float windowHeight;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        windowHeight = window.sizeDelta.y;
        rowTemplate.gameObject.SetActive(false);
        backButton.onClick.AddListener(Hide);
    }

    public void Show(SaveSlotsMode newMode)
    {
        mode = newMode;
        gameObject.SetActive(true);
        titleText.text = mode switch
        {
            SaveSlotsMode.NewGame => "New journey - choose a slot",
            SaveSlotsMode.Load => "Load game",
            _ => "Save game",
        };
        messageText.text = "";
        Refresh();
    }

    public void Hide()
    {
        confirmWindow.Hide();
        gameObject.SetActive(false);
    }

    /// <summary>Escape: najpierw zamyka pytanie, potem liste.</summary>
    public void Back()
    {
        if (confirmWindow.IsOpen) confirmWindow.Hide();
        else Hide();
    }

    private void Refresh()
    {
        while (rows.Count <= SaveFiles.AutoSlot)
        {
            SaveSlotRowUI row = Instantiate(rowTemplate, rowTemplate.transform.parent);
            row.gameObject.SetActive(true);
            row.Init(rows.Count, Choose, AskToDelete);
            rows.Add(row);
        }

        for (int slot = 0; slot < rows.Count; slot++)
        {
            bool readable = SaveFiles.TryRead(slot, out SaveData data);
            rows[slot].Show(slot, data, !readable && SaveFiles.Exists(slot), readable || mode != SaveSlotsMode.Load);
        }

        // automatyczny mozna tylko wczytac; stoi nad slotami
        SaveSlotRowUI autoRow = rows[SaveFiles.AutoSlot];
        bool showAuto = mode == SaveSlotsMode.Load && SaveFiles.Exists(SaveFiles.AutoSlot);
        autoRow.transform.SetAsFirstSibling();
        autoRow.gameObject.SetActive(showAuto);
        window.sizeDelta = new Vector2(window.sizeDelta.x, windowHeight + (showAuto ? autoRowHeight : 0f));
    }

    private void Choose(int slot)
    {
        messageText.text = "";
        switch (mode)
        {
            case SaveSlotsMode.NewGame when SaveFiles.Exists(slot):
                confirmWindow.Show($"Start a new journey in slot {slot + 1}? The game saved there will be lost.", "Start", () => GameSave.NewGame(slot));
                break;
            case SaveSlotsMode.NewGame:
                GameSave.NewGame(slot);
                break;
            // w pauzie trwa gra, ktorej koniec moze nie byc zapisany
            case SaveSlotsMode.Load when CommunityManager.Instance != null:
                confirmWindow.Show($"Load {(slot == SaveFiles.AutoSlot ? "the autosave" : $"slot {slot + 1}")}? Everything since your last save will be lost.", "Load", () => Load(slot));
                break;
            case SaveSlotsMode.Load:
                Load(slot);
                break;
            case SaveSlotsMode.Save when SaveFiles.Exists(slot) && slot != GameSave.CurrentSlot:
                confirmWindow.Show($"Slot {slot + 1} holds another game. Save over it?", "Save", () => Save(slot));
                break;
            case SaveSlotsMode.Save:
                Save(slot);
                break;
        }
    }

    private void Load(int slot)
    {
        if (!GameSave.Load(slot)) messageText.text = "This save cannot be loaded";
    }

    private void Save(int slot)
    {
        messageText.text = GameSave.GetSaveObstacle() ?? (GameSave.Save(slot) ? "Game saved" : "Saving failed");
        Refresh();
    }

    private void AskToDelete(int slot) =>
        confirmWindow.Show($"Delete {(slot == SaveFiles.AutoSlot ? "the autosave" : $"the save in slot {slot + 1}")}? This cannot be undone.", "Delete", () =>
        {
            messageText.text = SaveFiles.TryDelete(slot) ? "" : "Deleting failed";
            Refresh();
        });
}
