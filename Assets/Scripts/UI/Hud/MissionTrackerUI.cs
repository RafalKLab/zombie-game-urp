using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Aktywna misja w lewym gornym rogu. Widac ja tylko w czasie gry, nie w menu.</summary>
public class MissionTrackerUI : MonoBehaviour
{
    [SerializeField] private MissionSource missionManager;
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [SerializeField] private InventoryUI inventoryUI;

    [SerializeField] private GameObject content;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private MissionObjectiveRowUI rowTemplate;
    [Tooltip("Tlo, ktore robi sie wyzsze z kazdym punktem misji.")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private float headerHeight = 104f;
    [SerializeField] private float rowHeight = 36f;
    [SerializeField] private float bottomMargin = 14f;
    [Tooltip("Jak dlugo widac napis o skonczonej misji.")]
    [SerializeField] private float completedSeconds = 8f;

    private readonly List<MissionObjectiveRowUI> rows = new();
    private float completedUntil = -1f;

    private void Awake()
    {
        rowTemplate.gameObject.SetActive(false);
        content.SetActive(false);
        missionManager.OnMissionCompleted += MissionManager_OnMissionCompleted;
    }

    private void OnDestroy()
    {
        if (missionManager != null) missionManager.OnMissionCompleted -= MissionManager_OnMissionCompleted;
    }

    private void MissionManager_OnMissionCompleted(string mission)
    {
        completedUntil = Time.time + completedSeconds;
        titleText.text = mission;
        hintText.text = "Mission complete";
        ShowRows(null);
    }

    private void LateUpdate()
    {
        bool celebrating = Time.time < completedUntil;
        MissionStep step = missionManager.CurrentStep;
        bool visible = mainOverviewUI.IsGameplayUi && !inventoryUI.IsOpen && (celebrating || step != null);
        if (content.activeSelf != visible) content.SetActive(visible);
        if (!visible || celebrating) return;

        titleText.text = step.Mission;
        hintText.text = step.Hint;
        ShowRows(step);
    }

    private void ShowRows(MissionStep step)
    {
        int count = step != null ? step.Objectives.Count : 0;
        while (rows.Count < count) rows.Add(Instantiate(rowTemplate, rowTemplate.transform.parent));

        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].gameObject.SetActive(i < count);
            if (i < count) rows[i].Show(step.Objectives[i]);
        }
        panel.sizeDelta = new Vector2(panel.sizeDelta.x, headerHeight + (count > 0 ? count * rowHeight + bottomMargin : 0f));
    }
}
