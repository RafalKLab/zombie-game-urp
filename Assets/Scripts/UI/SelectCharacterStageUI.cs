using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Panel w menu postaci. Pokazuje tylko to, co naprawde dziala w grze, dla osoby, na ktora patrzy kamera.</summary>
public class SelectCharacterStageUI : MonoBehaviour
{
    [SerializeField] private SelectCharacterStage stage;
    [Tooltip("Panel po prawej, znika, gdy nie ma kogo pokazac.")]
    [SerializeField] private GameObject details;

    [Header("Main")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private RectTransform energyFill;
    [SerializeField] private TextMeshProUGUI conditionText;
    [SerializeField] private Color goodColor = new(0.6f, 0.78f, 0.45f);
    [SerializeField] private Color badColor = new(0.9f, 0.55f, 0.25f);

    [Header("Story")]
    [SerializeField] private TextMeshProUGUI storyText;
    [SerializeField] private ScrollRect storyScroll;

    [Header("Skills")]
    [Tooltip("Wzor wiersza. Kazda umiejetnosc z SkillType dostaje wlasna kopie.")]
    [SerializeField] private SkillRowUI skillRow;

    [Header("Community")]
    [SerializeField] private TextMeshProUGUI awakeText;
    [SerializeField] private TextMeshProUGUI daysText;

    private readonly List<SkillRowUI> skillRows = new();
    private static readonly SkillType[] SkillTypes = (SkillType[])Enum.GetValues(typeof(SkillType));
    private PlayableCharacter shown;

    private void Awake()
    {
        // stare sceny testowe maja panel bez podpietych pol
        if (stage == null)
        {
            enabled = false;
            return;
        }

        skillRows.Add(skillRow);
        while (skillRows.Count < SkillTypes.Length) skillRows.Add(Instantiate(skillRow, skillRow.transform.parent));
    }

    private void OnEnable() => shown = null;

    private void LateUpdate()
    {
        PlayableCharacter person = stage.FocusedCharacter;
        if (details.activeSelf != (person != null)) details.SetActive(person != null);
        if (person == null) return;

        if (person != shown)
        {
            shown = person;
            ShowIdentity(person);
        }
        ShowState(person);
    }

    private void ShowIdentity(PlayableCharacter person)
    {
        nameText.text = person.GetCharacterCore().GetCharacterSO().characterName;
        storyText.text = person.TryGetComponent(out CharacterStory story) ? story.Text : "";
        storyScroll.verticalNormalizedPosition = 1f;
    }

    private void ShowState(PlayableCharacter person)
    {
        Health health = person.GetComponent<Health>();
        healthText.text = $"HEALTH  <size=75%>{Mathf.CeilToInt(health.CurrentHealth)} / {Mathf.CeilToInt(health.FullMaxHealth)}</size>";
        SetFill(healthFill, health.CurrentHealth / health.FullMaxHealth);

        if (person.TryGetComponent(out CharacterFatigue fatigue))
        {
            SetFill(energyFill, fatigue.Energy);
            awakeText.text = $"{Mathf.FloorToInt(fatigue.HoursAwake)} h";
        }

        List<string> condition = PersonCondition.Describe(person);
        bool asleep = person.GetCharacterAi().IsAsleep;
        conditionText.color = condition.Count > 0 ? badColor : goodColor;
        if (condition.Count == 0) condition.Add("Rested");
        if (asleep) condition.Add("Asleep");
        conditionText.text = string.Join(", ", condition);

        if (person.TryGetComponent(out CharacterSkills skills))
            for (int i = 0; i < SkillTypes.Length; i++) skillRows[i].Show(SkillTypes[i].ToString(), skills.GetLevel(SkillTypes[i]));

        int days = person.TryGetComponent(out CharacterStory story) ? story.DaysInGroup : 1;
        daysText.text = days == 1 ? "1 day" : $"{days} days";
    }

    private static void SetFill(RectTransform fill, float part) => fill.anchorMax = new Vector2(Mathf.Clamp01(part), 1f);
}
