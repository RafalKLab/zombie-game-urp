using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Nowe umiejetnosci dopisuj na koncu listy.</summary>
public enum SkillType
{
    Building,
    Exploration,
    Fighting,
    Shooting,
    Agility,
}

/// <summary>Poziomy umiejetnosci jednej postaci. Tak samo dla gracza i dla ludzi w bazie.</summary>
public class CharacterSkills : MonoBehaviour
{
    [Serializable]
    private class Skill
    {
        public SkillType type;
        [Min(1)] public int level = 1;
        [Min(0)] public int experience;
    }

    public event Action<SkillType, int> OnLevelUp;

    [SerializeField] private int maxLevel = 10;
    [Tooltip("Ile doswiadczenia trzeba na 2. poziom. Na kazdy nastepny o tyle samo wiecej.")]
    [SerializeField] private int experiencePerLevel = 25;
    [Tooltip("Poziom na start. Czego tu nie ma, zaczyna od 1.")]
    [SerializeField] private List<Skill> skills = new();

    public int GetLevel(SkillType type) => Get(type).level;

    public void AddExperience(SkillType type, int amount)
    {
        Skill skill = Get(type);
        skill.experience += amount;

        while (skill.level < maxLevel && skill.experience >= skill.level * experiencePerLevel)
        {
            skill.experience -= skill.level * experiencePerLevel;
            skill.level++;
            OnLevelUp?.Invoke(type, skill.level);
        }
    }

    /// <summary>Podnosi poziom na start, np. ktos budowal domy. Nigdy nie obniza.</summary>
    public void RaiseTo(SkillType type, int level)
    {
        Skill skill = Get(type);
        skill.level = Mathf.Clamp(level, skill.level, maxLevel);
    }

    public List<SkillData> Capture() =>
        skills.ConvertAll(skill => new SkillData { type = skill.type.ToString(), level = skill.level, experience = skill.experience });

    /// <summary>Poziomy z zapisu gry, bez wiadomosci o awansie.</summary>
    public void Restore(List<SkillData> saved)
    {
        foreach (SkillData data in saved)
        {
            if (!Enum.TryParse(data.type, out SkillType type)) continue;

            Skill skill = Get(type);
            skill.level = data.level;
            skill.experience = data.experience;
        }
    }

    private Skill Get(SkillType type)
    {
        Skill skill = skills.Find(s => s.type == type);
        if (skill == null)
        {
            skill = new Skill { type = type };
            skills.Add(skill);
        }
        return skill;
    }
}
