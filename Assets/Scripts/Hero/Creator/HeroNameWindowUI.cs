using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Okienko z imieniem nowej postaci. Enter tworzy, Escape zamyka.</summary>
public class HeroNameWindowUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TextMeshProUGUI errorText;
    [SerializeField] private Button createButton;
    [SerializeField] private Button cancelButton;

    private Func<string, string> create;

    /// <param name="createHero">Dostaje imie, zwraca tekst bledu albo null, gdy sie udalo.</param>
    public void Open(string heroName, Func<string, string> createHero)
    {
        create = createHero;
        gameObject.SetActive(true);

        nameInput.text = heroName;
        errorText.text = string.Empty;
        nameInput.ActivateInputField();
    }

    private void Awake()
    {
        // imie jest tez nazwa pliku
        nameInput.onValidateInput = (_, _, letter) => char.IsLetterOrDigit(letter) || letter is ' ' or '-' ? letter : '\0';
        nameInput.onValueChanged.AddListener(_ => errorText.text = string.Empty);
        nameInput.onSubmit.AddListener(_ => Submit());
        createButton.onClick.AddListener(Submit);
        cancelButton.onClick.AddListener(Close);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    private void Submit()
    {
        string heroName = nameInput.text.Trim();
        string error = heroName.Length == 0 ? "Type a name first" : create(heroName);
        if (error == null)
        {
            Close();
            return;
        }

        errorText.text = error;
        nameInput.ActivateInputField();
    }

    private void Close() => gameObject.SetActive(false);
}
