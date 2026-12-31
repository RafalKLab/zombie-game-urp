using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jedna osoba na liscie "kto idzie".</summary>
public class ExpeditionPersonUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image portrait;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image healthFill;
    [Tooltip("Widoczne tylko przy wybranej osobie.")]
    [SerializeField] private GameObject selectedMark;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new(0.89f, 0.69f, 0.29f);

    private PlayableCharacter person;

    public void Show(PlayableCharacter newPerson, bool selected, Action<PlayableCharacter> onClick)
    {
        person = newPerson;
        CharacterSO character = person.GetCharacterCore().GetCharacterSO();
        Health health = person.GetComponent<Health>();
        // rany widac po liczbach, wiec tu tylko zmeczenie i glod
        string condition = string.Join(", ", PersonCondition.Describe(person, withInjuries: false)).ToLowerInvariant();

        portrait.sprite = character.sprite;
        portrait.enabled = character.sprite != null;
        nameText.text = character.characterName;
        nameText.color = selected ? selectedColor : normalColor;
        healthText.text = $"{Mathf.CeilToInt(health.CurrentHealth)}/{Mathf.CeilToInt(health.FullMaxHealth)}" + (condition.Length > 0 ? $"  {condition}" : "");
        healthFill.fillAmount = health.CurrentHealth / health.FullMaxHealth;
        selectedMark.SetActive(selected);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick(person));
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);
}
