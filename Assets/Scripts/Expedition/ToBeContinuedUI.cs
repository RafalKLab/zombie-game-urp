using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Ekran sciemnia sie i pokazuje napis. Zastepuje wyprawe, dopoki nie ma sceny do zaladowania.
/// Klikniecie albo E, F, Esc wraca do gry.
/// </summary>
public class ToBeContinuedUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private CanvasGroup texts;
    [SerializeField] private TextMeshProUGUI travelText;
    [SerializeField, Min(0.01f)] private float fadeTime = 1.2f;
    [SerializeField, Min(0.01f)] private float textFadeTime = 0.8f;

    private float time;
    private Action onClosed;

    private bool IsReady => time >= fadeTime + textFadeTime;

    public void Show(string travel, Action closed)
    {
        travelText.text = travel;
        onClosed = closed;
        time = 0f;
        gameObject.SetActive(true);
        Refresh();
    }

    public void OnPointerClick(PointerEventData eventData) => TryClose();

    private void Update()
    {
        if (IsReady && GameInput.Instance.CloseBaseViewPressed)
        {
            TryClose();
            return;
        }

        time += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        Refresh();
    }

    private void Refresh()
    {
        blackScreen.alpha = Mathf.Clamp01(time / fadeTime);
        texts.alpha = Mathf.Clamp01((time - fadeTime) / textFadeTime);
    }

    private void TryClose()
    {
        if (!IsReady) return;

        gameObject.SetActive(false);
        onClosed?.Invoke();
    }
}
