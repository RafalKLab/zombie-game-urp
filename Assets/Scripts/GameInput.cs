using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler OnMouseRightClick;
    public event EventHandler OnMouseLeftClick;
    public event EventHandler OnInteractClick;
    public event EventHandler<OnInteractActionSlotEventArgs> OnInteractActionSlot;

    public event Action OnToggleSelectCharacterStage;
    public event Action OnCycleNextCharacter;
    public event Action OnCyclePreviousCharacter;
    public event Action OnClickPreviewCharacter;
    public event Action OnSelectCharacter;

    public event Action OnToggleBaseViewUI;

    public class OnInteractActionSlotEventArgs : EventArgs
    {
        public int index;
    }

    public event Action OnInventoryOpen;
    public event Action OnInventoryClose;

    private InputActions inputActions;

    /// <summary>Sterowanie postacia z trzeciej osoby (mapa Character w InputActions).</summary>
    public InputActions.CharacterActions Character => inputActions.Character;

    // do podpisow klawiszy w HUD
    public InputAction BaseViewAction => inputActions.OverviewUI.ToggleBaseView;
    public InputAction CharactersAction => inputActions.OverviewUI.ToggleSelectCharacterStage;
    public InputAction InventoryAction => inputActions.Player.InventoryOpen;

    public bool CloseBaseViewPressed => inputActions.OverviewUI.CloseBaseView.WasPressedThisFrame();

    private void Awake()
    {
        Instance = this;

        inputActions = new InputActions();
        inputActions.Player.Enable();
        inputActions.OverviewUI.Enable();
        inputActions.Character.Enable();

        inputActions.Player.RightClick.performed += RightClick_performed;
        inputActions.Player.LeftClick.performed += LeftClick_performed;
        inputActions.Player.Interact.performed += Interact_performed;
        inputActions.Player.InteractActionSlot.performed += InteractActionSlot_performed;

        inputActions.Player.InventoryOpen.performed += InventoryOpen_performed;
        inputActions.Player.InventoryClose.performed += InventoryClose_performed;

        inputActions.OverviewUI.ToggleSelectCharacterStage.performed += ToggleSelectCharacterStage_performed;
        inputActions.OverviewUI.CycleNextCharacter.performed += CycleNextCharacter_performed;
        inputActions.OverviewUI.CyclePreviousCharacter.performed += CyclePreviousCharacter_performed;
        inputActions.OverviewUI.ClickPreviewCharacter.performed += ClickPreviewCharacter_performed;
        inputActions.OverviewUI.SelectCharacter.performed += SelectCharacter_performed;

        inputActions.OverviewUI.ToggleBaseView.performed += ToggleBaseView_performed;
    }

    private void OnDestroy()
    {
        // inaczej stare klawisze dzialalyby dalej po zmianie sceny
        inputActions.Disable();
        inputActions.Dispose();
    }

    /// <summary>Wylaczone w pauzie: wtedy klawisze gry nic nie robia.</summary>
    public void SetEnabled(bool enabled)
    {
        foreach (InputActionMap map in new[] { inputActions.Player.Get(), inputActions.OverviewUI.Get(), inputActions.Character.Get() })
        {
            if (enabled) map.Enable();
            else map.Disable();
        }
    }

    private void ToggleBaseView_performed(InputAction.CallbackContext obj)
    {
        OnToggleBaseViewUI?.Invoke();
    }

    private void SelectCharacter_performed(InputAction.CallbackContext obj)
    {
        OnSelectCharacter?.Invoke();
    }

    private void ClickPreviewCharacter_performed(InputAction.CallbackContext obj)
    {
        OnClickPreviewCharacter?.Invoke();
    }

    private void CyclePreviousCharacter_performed(InputAction.CallbackContext obj)
    {
        OnCyclePreviousCharacter?.Invoke();
    }

    private void CycleNextCharacter_performed(InputAction.CallbackContext obj)
    {
        OnCycleNextCharacter?.Invoke();
    }

    private void ToggleSelectCharacterStage_performed(InputAction.CallbackContext obj)
    {
        OnToggleSelectCharacterStage?.Invoke();
    }

    private void InventoryOpen_performed(InputAction.CallbackContext obj)
    {
        OnInventoryOpen?.Invoke();
    }

    private void InventoryClose_performed(InputAction.CallbackContext obj)
    {
        OnInventoryClose?.Invoke();
    }

    private void InteractActionSlot_performed(InputAction.CallbackContext obj)
    {
        if (obj.control is not KeyControl keyControl)
            return;

        var key = keyControl.keyCode;

        int index = -1;

        if (key >= Key.Digit1 && key <= Key.Digit9)
            index = key - Key.Digit1;

        else if (key >= Key.Numpad1 && key <= Key.Numpad9)
            index = key - Key.Numpad1;

        if (index >= 0 && index <= 8)
        {
            OnInteractActionSlot?.Invoke(this, new OnInteractActionSlotEventArgs { index = index });
        }
    }

    private void Interact_performed(InputAction.CallbackContext obj)
    {
        OnInteractClick?.Invoke(this, EventArgs.Empty);
    }

    private void LeftClick_performed(InputAction.CallbackContext obj)
    {
        OnMouseLeftClick?.Invoke(this, EventArgs.Empty);
    }

    private void RightClick_performed(InputAction.CallbackContext obj)
    {
        OnMouseRightClick?.Invoke(this, EventArgs.Empty);
    }
}
