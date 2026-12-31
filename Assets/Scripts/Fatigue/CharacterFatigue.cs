using UnityEngine;

/// <summary>
/// Zmeczenie jednej osoby: ile godzin gry jest na nogach. Zmniejsza kondycje, ale nie zabija.
/// Ludzie w bazie spia sami, a postac gracza nigdy, wiec glownie ona sie meczy.
/// </summary>
public class CharacterFatigue : MonoBehaviour
{
    public enum RestType
    {
        None,
        WithoutBed,
        InBed,
    }

    // noc tych, ktorzy zostali w scenie bez gracza
    private const float NightFrom = 23.5f;
    private const float NightTo = 6.5f;
    private const float SimulationStep = 0.25f;
    private const float LastPersonCheck = 1f;
    private const float JustBelow = 0.01f;

    private float lastHours = -1f;
    private float nextCheck;
    private bool isLastPerson;

    public float HoursAwake { get; private set; }
    public FatigueLevel Level { get; private set; }
    public FatigueSettingsSO.Stage Stage => Settings.Get(Level);
    /// <summary>1 = wypoczety, 0 = bardziej zmeczyc sie nie da.</summary>
    public float Energy => 1f - Mathf.Clamp01(HoursAwake / Settings.MaxHours);
    /// <summary>Ustawia to CommunitySleep.</summary>
    public RestType Resting { get; set; }

    private static FatigueSettingsSO Settings => FatigueSettingsSO.Instance;

    private void Update()
    {
        if (DayNightManager.Instance == null || GetComponent<Health>().IsDead) return;

        float now = DayNightManager.Instance.TotalHours;
        float passed = lastHours < 0f ? 0f : Mathf.Max(0f, now - lastHours);
        lastHours = now;

        if (Time.time >= nextCheck)
        {
            nextCheck = Time.time + LastPersonCheck;
            isLastPerson = TryGetComponent(out PlayableCharacter person) && !GameSave.HasOtherPeople(person);
        }

        SetHours(Resting switch
        {
            RestType.InBed => HoursAwake - passed * Settings.RestPerHour,
            RestType.WithoutBed => HoursAwake - passed * Settings.RestPerHourWithoutBed,
            _ => HoursAwake + passed,
        }, true);
    }

    /// <summary>Zmeczenie z zapisu gry. HoursAlone: ile godzin ta osoba byla w scenie bez gracza i sama dbala o sen.</summary>
    public void Restore(float hoursAwake, float hoursAlone, float hourWhenLeft)
    {
        for (float passed = 0f; passed < hoursAlone; passed += SimulationStep)
        {
            float hour = Mathf.Repeat(hourWhenLeft + passed, 24f);
            bool night = hour >= NightFrom || hour < NightTo;
            // zmeczony kladzie sie od razu i wstaje dopiero wypoczety
            if (night || Settings.LevelAt(hoursAwake) != FatigueLevel.Rested) Resting = RestType.InBed;
            else if (hoursAwake <= 0f) Resting = RestType.None;

            float step = Mathf.Min(SimulationStep, hoursAlone - passed);
            hoursAwake = Mathf.Max(0f, Resting == RestType.InBed ? hoursAwake - step * Settings.RestPerHour : hoursAwake + step);
        }
        Resting = RestType.None;
        SetHours(hoursAwake, false);
    }

    private void SetHours(float hours, bool notify)
    {
        // ostatni zywy nie ma sie z kim zmienic, wiec bardziej sie nie meczy
        float max = isLastPerson ? Settings.Get(FatigueLevel.VeryTired).fromHours - JustBelow : Settings.MaxHours;
        HoursAwake = Mathf.Clamp(hours, 0f, max);

        FatigueLevel newLevel = Settings.LevelAt(HoursAwake);
        if (newLevel == Level) return;

        bool worse = newLevel > Level;
        Level = newLevel;
        if (TryGetComponent(out CharacterStamina stamina)) stamina.SetFatigue(Stage.maxStamina, Stage.recovery, Stage.blocksSprint);
        if (worse && notify && IsPlayer) NotifyPlayer();
    }

    private bool IsPlayer => ActiveCharacterManager.Instance != null
        && ActiveCharacterManager.Instance.GetActivePlayableCharacter() is PlayableCharacter player && player != null && player.gameObject == gameObject;

    private void NotifyPlayer()
    {
        string personName = GetComponent<CharacterCore>().GetCharacterSO().characterName;
        ItemNotifications.Notify(new CommunityMessage
        {
            icon = Settings.icon,
            title = $"{personName}: {Stage.label.ToLowerInvariant()}",
            detail = isLastPerson ? "Nobody can take over"
                : gameObject.scene.name == GameSave.FirstScene ? "Needs sleep - switch person" : "Needs sleep - go home",
            amount = $"-{Mathf.RoundToInt((1f - Stage.maxStamina) * 100f)}%",
            isBad = true,
        });
    }
}
