using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class BaseViewUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BaseDetailSlotViewUI baseDetailSlotViewUI;
    [SerializeField] private BaseViewUiCameraController baseViewUiCameraController;
    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private BaseManager baseManager;
    [SerializeField] private List<BaseViewSlotUI> baseViewSlotUIList = new();
    [Tooltip("Lista pokoi budynku. Moze byc pusta, gdy scena nie ma budynkow z pokojami.")]
    [SerializeField] private BuildingGroupPanelUI buildingGroupPanelUI;

    public bool IsActive => isActive;

    private bool isActive;
    private bool isInitialized;
    private Coroutine showLabelsCoroutine;
    // otwarty budynek; null = cala mapa
    private BaseBuildingGroup openGroup;
    private bool isDetailOpen;
    private IReadOnlyList<BaseBuildingType> shownAllowedBuildings;

    private void Update()
    {
        // misja skonczyla sie przy otwartej mapie, wiec dochodza nowe ikonki
        if (isActive && !isDetailOpen && shownAllowedBuildings != baseManager.AllowedBuildings) ShowLabels();
    }

    #region Initialization

    private void Initialize()
    {
        if (isInitialized) return;

        foreach (BaseViewSlotUI baseViewSlotUI in baseViewSlotUIList)
        {
            baseViewSlotUI.SetBaseManager(baseManager);
            if (baseViewSlotUI.Group != null) baseViewSlotUI.InitGroupButton(OpenGroup);
            else baseViewSlotUI.InitButton(PreviewBaseSlotAction);
        }

        isInitialized = true;
    }

    #endregion

    #region Public API

    public void Show()
    {
        Initialize();

        isActive = true;
        gameObject.SetActive(true);

        ShowLabels();
    }

    public void Hide()
    {
        isActive = false;

        StopShowLabelsRoutine();
        HideBaseDetailSlotViewUIInternal();
        LeaveGroup();
        HideLabels();

        baseViewUiCameraController.DisableAllCameras();

        gameObject.SetActive(false);
    }

    /// <summary>Jeden krok wstecz: pokoj, budynek, mapa. False, gdy to juz mapa.</summary>
    public bool TryGoBack()
    {
        if (!isActive) return false;

        if (isDetailOpen)
        {
            HideBaseDetailSlotViewUI();
            return true;
        }
        if (openGroup != null)
        {
            CloseGroup();
            return true;
        }
        return false;
    }

    #endregion

    #region Building with rooms

    private void OpenGroup(BaseBuildingGroup group)
    {
        openGroup = group;
        ShowGroup();
    }

    private void ShowGroup()
    {
        HideLabels();
        openGroup.ShowInside(true);
        baseViewUiCameraController.ShowGroupCamera(openGroup);
        if (buildingGroupPanelUI != null) buildingGroupPanelUI.Show(openGroup, baseManager, PreviewBaseSlotAction, CloseGroup);
        ShowLabels();
    }

    private void CloseGroup()
    {
        LeaveGroup();
        HideLabels();
        baseViewUiCameraController.ShowDefaultCamera();
        ShowLabels();
    }

    private void LeaveGroup()
    {
        if (buildingGroupPanelUI != null) buildingGroupPanelUI.Hide();
        if (openGroup == null) return;

        openGroup.ShowInside(false);
        openGroup = null;
    }

    /// <summary>Na mapie sa ploty i budynki, a w budynku tylko jego pokoje.</summary>
    private bool IsLabelVisible(BaseViewSlotUI label)
    {
        if (openGroup != null) return label.Group == null && openGroup.Contains(label.SlotId);
        if (label.Group != null) return !baseManager.IsHiddenByMission(label.Group);
        if (baseManager.TryGetSlotById(label.SlotId, out BaseSlotRef slot) && baseManager.IsHiddenByMission(slot)) return false;

        foreach (BaseViewSlotUI other in baseViewSlotUIList)
        {
            if (other.Group != null && other.Group.Contains(label.SlotId)) return false;
        }
        return true;
    }

    #endregion

    #region Labels

    private void ShowLabels()
    {
        StopShowLabelsRoutine();
        shownAllowedBuildings = baseManager.AllowedBuildings;

        foreach (BaseViewSlotUI baseViewSlotUI in baseViewSlotUIList)
        {
            baseViewSlotUI.UpdateVisual();
        }

        if (!isActive) return;

        showLabelsCoroutine = StartCoroutine(ShowLabelsRoutine());
    }

    private void HideLabels()
    {
        StopShowLabelsRoutine();

        foreach (BaseViewSlotUI baseViewSlotUI in baseViewSlotUIList)
        {
            baseViewSlotUI.gameObject.SetActive(false);
        }
    }

    private IEnumerator ShowLabelsRoutine()
    {
        yield return null;

        while (cinemachineBrain != null && cinemachineBrain.ActiveBlend != null)
        {
            yield return null;
        }

        if (!isActive)
        {
            showLabelsCoroutine = null;
            yield break;
        }

        foreach (BaseViewSlotUI baseViewSlotUI in baseViewSlotUIList)
        {
            baseViewSlotUI.gameObject.SetActive(IsLabelVisible(baseViewSlotUI));
        }

        showLabelsCoroutine = null;
    }

    private void StopShowLabelsRoutine()
    {
        if (showLabelsCoroutine == null) return;

        StopCoroutine(showLabelsCoroutine);
        showLabelsCoroutine = null;
    }

    #endregion

    #region Slot Preview

    private void PreviewBaseSlotAction(BaseSlotRef baseSlotRef)
    {
        HideLabels();
        if (buildingGroupPanelUI != null) buildingGroupPanelUI.Hide();
        isDetailOpen = true;
        // caly dom oglada sie z zewnatrz, z dachem
        if (openGroup != null) openGroup.ShowInside(baseSlotRef.Point.GetRoom() != null);
        baseViewUiCameraController.ShowSlotCamera(baseSlotRef.Point);
        ShowBaseDetailSlotViewUI(baseSlotRef);
    }

    #endregion

    #region Base Detail Slot View

    private void ShowBaseDetailSlotViewUI(BaseSlotRef baseSlotRef)
    {
        if (baseDetailSlotViewUI == null) return;

        baseDetailSlotViewUI.Show(baseSlotRef, HideBaseDetailSlotViewUI, baseManager);
    }

    private void HideBaseDetailSlotViewUI()
    {
        if (!isActive) return;

        HideBaseDetailSlotViewUIInternal();
        if (openGroup != null)
        {
            ShowGroup();
            return;
        }

        baseViewUiCameraController.ShowDefaultCamera();
        ShowLabels();
    }

    private void HideBaseDetailSlotViewUIInternal()
    {
        isDetailOpen = false;
        if (baseDetailSlotViewUI == null) return;

        baseDetailSlotViewUI.Hide();
    }

    #endregion
}