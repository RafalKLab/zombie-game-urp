using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Jedna misja na ekranie: tytul, wskazowka i punkty z licznikami.</summary>
public class MissionPanelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private MissionObjectiveRowUI rowTemplate;
    [Tooltip("Tlo, ktore robi sie wyzsze z kazdym punktem misji.")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private float headerHeight = 104f;
    [SerializeField] private float rowHeight = 36f;
    [SerializeField] private float bottomMargin = 14f;

    private readonly List<MissionObjectiveRowUI> rows = new();

    public float Height => panel.sizeDelta.y;

    // kopia kartki dostaje tez wiersze, ktore wzor zdazyl juz dolozyc
    private void Awake()
    {
        foreach (Transform row in rowTemplate.transform.parent) row.gameObject.SetActive(false);
    }

    public void Show(MissionStep step) => Show(step.Mission, step.Hint, step.Objectives);

    public void ShowCompleted(string mission) => Show(mission, "Mission complete", null);

    /// <summary>O ile nizej od gornego brzegu zaczyna sie ta kartka.</summary>
    public void SetOffset(float offset) => ((RectTransform)transform).anchoredPosition = new Vector2(0f, -offset);

    private void Show(string title, string hint, IReadOnlyList<MissionObjective> objectives)
    {
        gameObject.SetActive(true);
        titleText.text = title;
        hintText.text = hint;

        int count = objectives != null ? objectives.Count : 0;
        while (rows.Count < count) rows.Add(Instantiate(rowTemplate, rowTemplate.transform.parent));
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].gameObject.SetActive(i < count);
            if (i < count) rows[i].Show(objectives[i]);
        }
        panel.sizeDelta = new Vector2(panel.sizeDelta.x, headerHeight + (count > 0 ? count * rowHeight + bottomMargin : 0f));
    }
}
