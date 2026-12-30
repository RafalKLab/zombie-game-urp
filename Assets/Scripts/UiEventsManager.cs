using System;
using UnityEngine;

public class UiEventsManager : MonoBehaviour
{
    [SerializeField] MainOverviewUI mainOverviewUI;

    public static UiEventsManager Instance;

    public event EventHandler<OnOpenStorageRequestedEventArgs> OnOpenStorageRequested;
    public class OnOpenStorageRequestedEventArgs : EventArgs
    {
        public Inventory inventory;
        /// <summary>Null = zwykly magazyn bazy.</summary>
        public string title;
    }

    /// <summary>Okno z dwoma plecakami: gracza i tej osoby.</summary>
    public event Action<CharacterCore> OnTransferRequested;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameInput.Instance.OnToggleSelectCharacterStage += GameInput_OnToggleSelectCharacterStage;
        GameInput.Instance.OnToggleBaseViewUI += GameInput_OnToggleBaseViewUI;
    }

    private void GameInput_OnToggleBaseViewUI()
    {
        mainOverviewUI.ToggleUiOverview(UiOverviewType.BaseView);
    }

    public void GameInput_OnToggleSelectCharacterStage()
    {
        mainOverviewUI.ToggleUiOverview(UiOverviewType.Characters);
    }

    public void RequestOpenStorage(Inventory inventory, string title = null)
    {
        if (inventory == null) return;

        OnOpenStorageRequested?.Invoke(this, new OnOpenStorageRequestedEventArgs { inventory = inventory, title = title });
    }

    public void RequestTransfer(CharacterCore person)
    {
        if (person != null) OnTransferRequested?.Invoke(person);
    }

    public bool IsGameplayUi()
    {
        return mainOverviewUI.IsGameplayUi;
    }

    /// <summary>Menu na caly ekran, pod ktorym kamera zostaje za postacia, wiec po zamknieciu nie musi wracac.</summary>
    public bool KeepsPlayerCamera()
    {
        return mainOverviewUI.IsExpeditionMapOpen || mainOverviewUI.IsCloseUpOpen;
    }
}
