using System.Collections.Generic;
using UnityEngine;

/// <summary>Aktywne misje w lewym gornym rogu, jedna pod druga. Widac je tylko w czasie gry, nie w menu.</summary>
public class MissionTrackerUI : MonoBehaviour
{
    [SerializeField] private MissionSource missionManager;
    [SerializeField] private MainOverviewUI mainOverviewUI;
    [SerializeField] private InventoryUI inventoryUI;

    [Tooltip("Wzor kartki. Kazda nastepna misja dostaje kopie.")]
    [SerializeField] private MissionPanelUI panelTemplate;
    [Tooltip("Odstep miedzy misjami.")]
    [SerializeField] private float spacing = 12f;
    [Tooltip("Jak dlugo widac napis o skonczonej misji.")]
    [SerializeField] private float completedSeconds = 8f;

    private readonly List<MissionPanelUI> panels = new();
    private readonly List<(string mission, float until)> completed = new();
    // nowa misja czeka, az zniknie napis o skonczonej
    private readonly HashSet<string> shownMissions = new();

    private void Awake()
    {
        panelTemplate.gameObject.SetActive(false);
        panels.Add(panelTemplate);
        missionManager.OnMissionCompleted += MissionManager_OnMissionCompleted;
    }

    private void OnDestroy()
    {
        if (missionManager != null) missionManager.OnMissionCompleted -= MissionManager_OnMissionCompleted;
    }

    private void MissionManager_OnMissionCompleted(string mission) => completed.Add((mission, Time.time + completedSeconds));

    private void LateUpdate()
    {
        completed.RemoveAll(entry => Time.time >= entry.until);

        int used = 0;
        float offset = 0f;
        if (mainOverviewUI.IsGameplayUi && !inventoryUI.IsOpen)
        {
            foreach ((string mission, float _) in completed) Place(NextPanel(ref used), mission, null, ref offset);
            foreach (MissionStep step in missionManager.CurrentSteps)
            {
                if (completed.Count > 0 && !shownMissions.Contains(step.Mission)) continue;

                shownMissions.Add(step.Mission);
                Place(NextPanel(ref used), step.Mission, step, ref offset);
            }
        }
        for (int i = used; i < panels.Count; i++)
            if (panels[i].gameObject.activeSelf) panels[i].gameObject.SetActive(false);
    }

    private MissionPanelUI NextPanel(ref int used)
    {
        if (used == panels.Count) panels.Add(Instantiate(panelTemplate, panelTemplate.transform.parent));
        return panels[used++];
    }

    // bez step = napis o skonczonej misji
    private void Place(MissionPanelUI panel, string mission, MissionStep step, ref float offset)
    {
        if (step != null) panel.Show(step);
        else panel.ShowCompleted(mission);
        panel.SetOffset(offset);
        offset += panel.Height + spacing;
    }
}
