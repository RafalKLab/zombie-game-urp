using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Zblizenie jednej rzeczy na caly ekran (kartka, klawiatura sejfu). Gra toczy sie dalej, wiec zamyka sie
/// klawiszem E, F albo Esc, a takze sama, gdy ktos zrani postac.
/// </summary>
public abstract class CloseUpUI : MonoBehaviour
{
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [SerializeField] private Button closeButton;

    private int openedFrame;
    private Health viewer;
    private float viewerHealth;

    public bool IsActive => gameObject.activeSelf;

    /// <summary>To samo wcisniecie, ktore otworzylo, nie moze od razu zrobic nic wiecej.</summary>
    protected bool JustOpened => Time.frameCount == openedFrame;
    protected virtual bool ClosePressed => GameInput.Instance.CloseBaseViewPressed;

    protected virtual void Awake() => closeButton.onClick.AddListener(Close);

    protected void Open(Interactor interactor)
    {
        openedFrame = Time.frameCount;
        viewer = interactor.Character.GetComponent<Health>();
        viewerHealth = viewer.CurrentHealth;
        mainOverviewUI.ShowCloseUp(this);
    }

    protected void Close() => mainOverviewUI.HideAll();

    protected virtual void Update()
    {
        bool closePressed = !JustOpened && ClosePressed;
        if (closePressed || viewer == null || viewer.IsDead || viewer.CurrentHealth < viewerHealth)
        {
            Close();
            return;
        }

        viewerHealth = viewer.CurrentHealth;
    }
}
