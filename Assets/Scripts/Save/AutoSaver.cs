using System.Collections;
using UnityEngine;

/// <summary>Sam zapisuje gre po powrocie z wyprawy i po polnocy. Zapis sprzed wyprawy robi ExpeditionTravel. Slotow gracza nie rusza.</summary>
[RequireComponent(typeof(SceneSaveState))]
public class AutoSaver : MonoBehaviour
{
    // najpierw posilki, misje i napisy, dopiero potem zapis
    private const float Delay = 1.5f;

    private static bool requested;

    private Coroutine saving;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => requested = false;

    /// <summary>Zapis zaraz po zakonczeniu drogi.</summary>
    public static void Request() => requested = true;

    private void Start()
    {
        // prosba z poprzedniej gry albo sceny juz sie nie liczy
        requested = false;
        if (DayNightManager.Instance != null) DayNightManager.Instance.OnDayChanged += DayNightManager_OnDayChanged;
    }

    private void OnDestroy()
    {
        if (DayNightManager.Instance != null) DayNightManager.Instance.OnDayChanged -= DayNightManager_OnDayChanged;
    }

    private void DayNightManager_OnDayChanged(int day) => Request();

    private void Update()
    {
        if (!requested || saving != null) return;

        requested = false;
        saving = StartCoroutine(SaveSoon());
    }

    private IEnumerator SaveSoon()
    {
        yield return new WaitForSeconds(Delay);
        // np. gracz jest na drabinie albo wlasnie zginal
        while (GameSave.CurrentSlot >= 0 && GameSave.GetSaveObstacle() != null) yield return new WaitForSeconds(1f);

        if (GameSave.AutoSave()) ItemNotifications.Notify(new CommunityMessage { title = "Game saved", detail = "Autosave" });
        saving = null;
    }
}
