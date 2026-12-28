using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Budynek z kilkoma pokojami, np. dom. Na mapie bazy jest jedna etykieta, a po kliknieciu kamera
/// podjezdza i pokazuje liste pokoi. Pokoje to zwykle miejsca (BaseSlotPoint) z listy BaseManager.
/// </summary>
public class BaseBuildingGroup : MonoBehaviour
{
    [SerializeField] private string displayName = "Main building";
    [SerializeField] private List<BaseSlotPoint> rooms = new();
    [SerializeField] private CinemachineCamera viewCamera;
    [Tooltip("Chowane na czas ogladania pokoi, np. dach, zeby bylo widac wnetrze.")]
    [SerializeField] private List<Renderer> hiddenInView = new();

    public string DisplayName => displayName;
    public IReadOnlyList<BaseSlotPoint> Rooms => rooms;
    public CinemachineCamera ViewCamera => viewCamera;

    public bool Contains(string slotId) => rooms.Exists(room => room.GetSlotId() == slotId);

    public void ShowInside(bool inside)
    {
        foreach (Renderer part in hiddenInView)
        {
            if (part != null) part.enabled = !inside;
        }

        foreach (BaseSlotPoint room in rooms)
        {
            foreach (HiddenInRoomView part in room.GetComponentsInChildren<HiddenInRoomView>(true)) part.SetVisible(!inside);
            foreach (TowerLadder tower in room.GetComponentsInChildren<TowerLadder>(true)) tower.SetPeopleVisible(!inside);
        }
    }

    public int CountBuilt(BaseManager baseManager)
    {
        int built = 0;
        foreach (BaseSlotPoint room in rooms)
        {
            if (baseManager.TryGetSlotById(room.GetSlotId(), out BaseSlotRef slot) && slot.Data.SlotState == BaseSlotState.Active) built++;
        }
        return built;
    }
}
