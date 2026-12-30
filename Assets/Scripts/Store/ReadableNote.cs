using UnityEngine;

/// <summary>Rzecz do obejrzenia z bliska: kartka z tekstem, obrazek albo kalendarz.</summary>
public class ReadableNote : MonoBehaviour, IInteractableAction
{
    [SerializeField] private int priority = 0;
    [SerializeField] private string executePrompt = "Read note";
    [SerializeField] private ReadableUI readableUI;
    [Tooltip("Wisi na scianie przodem w strone osi Z. Z drugiej strony sciany nie da sie jej czytac.")]
    [SerializeField] private bool isOnWall = false;

    [Header("What it shows (only one)")]
    [SerializeField, TextArea(3, 12)] private string text;
    [SerializeField] private Sprite picture;
    [Tooltip("Podpis pod obrazkiem. Moze byc pusty.")]
    [SerializeField] private string caption;
    [Tooltip("Kalendarz z zakreslonymi datami tego sejfu.")]
    [SerializeField] private SafeCode calendar;

    public string Text => text;
    public Sprite Picture => picture;
    public string Caption => caption;
    public SafeCode Calendar => calendar;

    public int Priority => priority;
    public bool IsDepleted => false;

    public bool CanExecute(Interactor interactor)
    {
        if (interactor == null || readableUI == null) return false;

        return !isOnWall || Vector3.Dot(interactor.transform.position - transform.position, transform.forward) > 0f;
    }

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor)) return false;

        readableUI.Show(this, interactor);
        return true;
    }

    public string GetExecutePrompt(Interactor interactor) => executePrompt;
}
