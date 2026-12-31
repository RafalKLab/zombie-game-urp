using UnityEngine;

/// <summary>
/// Za co osoba z naszej grupy dostaje doswiadczenie: zabijanie, sprint i wyleczone rany.
/// Dodaje sie sama. Budowanie liczy CharacterBuilder, a wyprawy ExplorationManager.
/// </summary>
public class CharacterExperience : MonoBehaviour
{
    private const int PerKill = 8;
    private const int PerRecovery = 6;
    private const float SprintSecondsPerPoint = 2f;

    private const float HurtBelow = 0.5f;
    private const float HealedAbove = 0.9f;
    private const float HoursBetweenRecoveries = 24f;
    private const float HealthCheck = 1f;

    private CharacterSkills skills;
    private Health health;
    private float sprinted;
    private float nextCheck;

    /// <summary>Byla ciezko ranna i jeszcze sie nie wyleczyla.</summary>
    public bool WasHurt { get; private set; }
    /// <summary>Godzina gry, o ktorej ostatnio dostala doswiadczenie za wyleczenie. -1 = nigdy.</summary>
    public float LastRecovery { get; private set; } = -1f;

    private void Awake()
    {
        skills = GetComponent<CharacterSkills>();
        health = GetComponent<Health>();
        if (skills != null) skills.OnLevelUp += Skills_OnLevelUp;
    }

    private void OnDestroy()
    {
        if (skills != null) skills.OnLevelUp -= Skills_OnLevelUp;
    }

    public void Restore(bool wasHurt, float lastRecovery)
    {
        WasHurt = wasHurt;
        LastRecovery = lastRecovery;
    }

    /// <summary>Wolac po trafieniu. Nic nie robi, gdy ofiara jeszcze zyje albo atakujacy nie jest z naszej grupy.</summary>
    public static void CreditHit(Component attacker, Health victim, SkillType type)
    {
        if (victim != null && victim.IsDead) CreditKills(attacker, 1, type);
    }

    public static void CreditKills(Component attacker, int kills, SkillType type)
    {
        if (kills > 0 && attacker.TryGetComponent(out CharacterExperience experience)) experience.Add(type, kills * PerKill);
    }

    /// <summary>Jedna klatka sprintu.</summary>
    public void AddSprint(float seconds)
    {
        sprinted += seconds;
        if (sprinted < SprintSecondsPerPoint) return;

        sprinted -= SprintSecondsPerPoint;
        Add(SkillType.Agility, 1);
    }

    public void Add(SkillType type, int amount)
    {
        if (skills != null && amount > 0) skills.AddExperience(type, amount);
    }

    private void Update()
    {
        if (Time.time < nextCheck || DayNightManager.Instance == null || health.IsDead) return;
        nextCheck = Time.time + HealthCheck;

        float left = health.CurrentHealth / health.FullMaxHealth;
        if (left < HurtBelow) WasHurt = true;
        if (!WasHurt || left < HealedAbove) return;

        WasHurt = false;
        float now = DayNightManager.Instance.TotalHours;
        // raz na dobe, zeby nie oplacalo sie ranic specjalnie
        if (LastRecovery >= 0f && now - LastRecovery < HoursBetweenRecoveries) return;

        LastRecovery = now;
        Add(SkillType.Fighting, PerRecovery);
    }

    private void Skills_OnLevelUp(SkillType type, int level)
    {
        // budowanie ma wlasny pasek
        if (type == SkillType.Building) return;

        ItemNotifications.Notify(new CommunityMessage
        {
            title = $"{GetComponent<CharacterCore>().GetCharacterSO().characterName}: {type} level {level}",
            detail = type == SkillType.Fighting && UnarmedStyleSO.Current != null ? UnarmedStyleSO.Current.NewMoveAt(level) : "Skill improved",
        });
    }
}
