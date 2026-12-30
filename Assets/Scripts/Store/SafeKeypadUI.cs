using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Klawiatura sejfu: myszka albo klawisze 0-9, Backspace i Enter.</summary>
public class SafeKeypadUI : CloseUpUI
{
    private const int CodeLength = 4;
    private const float MessageTime = 1.1f;
    private const char EmptyDigit = '_';

    [Header("Keypad")]
    [Tooltip("Pola cyfr na wyswietlaczu, od lewej.")]
    [SerializeField] private TextMeshProUGUI[] digitTexts;
    [Tooltip("Przyciski cyfr, po kolei od 0 do 9.")]
    [SerializeField] private Button[] digitButtons;
    [SerializeField] private Button eraseButton;
    [SerializeField] private Button enterButton;
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color goodColor = Color.green;
    [SerializeField] private Color badColor = Color.red;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip keySound;
    [SerializeField] private AudioClip wrongSound;

    private readonly List<Key> numberRow = new() { Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
    private readonly List<Key> numpad = new() { Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9 };

    private Safe safe;
    private string typed = "";
    private float messageLeft;
    private bool closeAfterMessage;

    private bool CanType => messageLeft <= 0f && !safe.IsAlarmOn;

    protected override void Awake()
    {
        base.Awake();
        for (int i = 0; i < digitButtons.Length; i++)
        {
            int digit = i;
            digitButtons[i].onClick.AddListener(() => Type(digit));
        }
        eraseButton.onClick.AddListener(Erase);
        enterButton.onClick.AddListener(Enter);
    }

    public void Show(Safe safe, Interactor interactor)
    {
        this.safe = safe;
        typed = "";
        messageLeft = 0f;
        closeAfterMessage = false;
        Open(interactor);
        Refresh();
    }

    protected override void Update()
    {
        base.Update();
        if (!IsActive) return;

        if (messageLeft > 0f)
        {
            messageLeft -= Time.deltaTime;
            if (messageLeft > 0f) return;
            if (closeAfterMessage)
            {
                Close();
                return;
            }
            typed = "";
        }

        ReadKeyboard();
        if (messageLeft <= 0f) Refresh();
    }

    private void ReadKeyboard()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || PauseMenuUI.IsOpen) return;

        for (int i = 0; i < numberRow.Count; i++)
            if (keyboard[numberRow[i]].wasPressedThisFrame || keyboard[numpad[i]].wasPressedThisFrame) Type(i);
        if (keyboard.backspaceKey.wasPressedThisFrame) Erase();
        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame) Enter();
    }

    private void Type(int digit)
    {
        if (!CanType || typed.Length >= CodeLength) return;

        typed += digit;
        audioSource.PlayOneShot(keySound);
        Refresh();
    }

    private void Erase()
    {
        if (!CanType || typed.Length == 0) return;

        typed = typed.Substring(0, typed.Length - 1);
        audioSource.PlayOneShot(keySound);
        Refresh();
    }

    private void Enter()
    {
        // niepelny kod nie liczy sie jako proba
        if (!CanType || typed.Length < CodeLength) return;

        switch (safe.TryCode(typed))
        {
            case Safe.TryResult.Opened:
                ShowMessage("OPEN", goodColor, true);
                break;

            case Safe.TryResult.Wrong:
                audioSource.PlayOneShot(wrongSound);
                ShowMessage("WRONG CODE", badColor, false);
                break;

            case Safe.TryResult.Alarm:
                ShowMessage("ALARM!", badColor, true);
                break;
        }
    }

    private void ShowMessage(string message, Color color, bool thenClose)
    {
        messageLeft = MessageTime;
        closeAfterMessage = thenClose;
        ShowDisplay(message, color);
    }

    private void Refresh()
    {
        if (safe.IsAlarmOn) ShowDisplay("LOCKED", badColor);
        else ShowDisplay(safe.TriesLeft == 1 ? "LAST TRY" : "ENTER CODE", normalColor);
    }

    private void ShowDisplay(string message, Color color)
    {
        messageText.text = message;
        messageText.color = color;
        for (int i = 0; i < digitTexts.Length; i++)
        {
            digitTexts[i].text = (i < typed.Length ? typed[i] : EmptyDigit).ToString();
            digitTexts[i].color = color;
        }
    }
}
