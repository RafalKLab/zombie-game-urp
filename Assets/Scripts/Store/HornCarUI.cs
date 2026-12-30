using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Napisy przy zblizeniu na kierownice albo akumulator (HornCar). Gdy jest co zrobic, robi to E, a zamyka F albo Esc.
/// </summary>
public class HornCarUI : CloseUpUI
{
    private const float CloseDelay = 1.2f;

    [Header("Car")]
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private Button actionButton;
    [SerializeField] private TextMeshProUGUI actionText;
    [SerializeField] private TextMeshProUGUI closeText;

    [Header("Texts")]
    [SerializeField] private string wheelInfo = "The horn is right here on the wheel";
    [SerializeField] private string silentInfo = "Not a sound. The car has no power";
    [SerializeField] private string stoneAction = "E  -  PUT THE STONE ON THE HORN";
    [SerializeField] private string batteryInfo = "The cable is off the battery";
    [SerializeField] private string connectedInfo = "The battery is connected";
    [SerializeField] private string batteryAction = "E  -  CONNECT THE BATTERY";
    [SerializeField] private string closeLabel = "E  -  CLOSE";
    [SerializeField] private string closeLabelWithAction = "F  -  CLOSE";

    private HornCar car;
    private HornCar.Part part;
    private Inventory inventory;
    private float closeIn;

    private bool HasAction => closeIn <= 0f
        && (part == HornCar.Part.Door ? car.CanPlaceStone(inventory) : !car.IsConnected);

    // przy akcji E ja wykonuje, wiec nie moze jednoczesnie zamykac
    protected override bool ClosePressed => base.ClosePressed && !(HasAction && ActionKeyPressed);

    private static bool ActionKeyPressed => Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;

    protected override void Awake()
    {
        base.Awake();
        actionButton.onClick.AddListener(Act);
    }

    public void Show(HornCar car, HornCar.Part part, Interactor interactor)
    {
        this.car = car;
        this.part = part;
        inventory = interactor.Inventory;
        closeIn = 0f;
        Open(interactor);
        car.SetCloseUp(part, true);
        Refresh();
    }

    private void OnDisable()
    {
        if (car != null) car.SetCloseUp(part, false);
    }

    protected override void Update()
    {
        bool act = !JustOpened && HasAction && ActionKeyPressed && !PauseMenuUI.IsOpen;
        base.Update();
        if (!IsActive) return;

        if (act) Act();
        if (closeIn <= 0f) return;

        closeIn -= Time.deltaTime;
        if (closeIn <= 0f) Close();
    }

    private void Act()
    {
        if (!HasAction) return;

        bool done = part == HornCar.Part.Door ? car.TryPlaceStone(inventory) : car.TryConnectBattery();
        if (!done) return;

        // trabi: jeszcze chwila na zobaczenie, a potem trzeba uciekac
        if (car.IsHornOn) closeIn = CloseDelay;
        Refresh();
    }

    private void Refresh()
    {
        bool hasAction = HasAction;
        actionButton.gameObject.SetActive(hasAction);
        actionText.text = part == HornCar.Part.Door ? stoneAction : batteryAction;
        closeText.text = hasAction ? closeLabelWithAction : closeLabel;

        if (part == HornCar.Part.Trunk) infoText.text = car.IsConnected ? connectedInfo : batteryInfo;
        else infoText.text = car.IsHornOn ? "" : car.HasStone ? silentInfo : wheelInfo;
    }
}
