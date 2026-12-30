using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Pytanie "czy na pewno" z dwoma przyciskami.</summary>
public class ConfirmWindowUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private Button yesButton;
    [SerializeField] private TextMeshProUGUI yesButtonText;
    [SerializeField] private Button noButton;

    private Action onYes;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        yesButton.onClick.AddListener(Confirm);
        noButton.onClick.AddListener(Hide);
    }

    public void Show(string question, string yesLabel, Action confirmed)
    {
        questionText.text = question;
        yesButtonText.text = yesLabel;
        onYes = confirmed;
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);

    private void Confirm()
    {
        Hide();
        onYes?.Invoke();
    }
}
