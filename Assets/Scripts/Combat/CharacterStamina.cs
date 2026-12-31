using UnityEngine;

/// <summary>Kondycja postaci. Ciosy ja zuzywaja, a chwile po ostatnim zaczyna wracac.</summary>
public class CharacterStamina : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxStamina = 100f;
    [Tooltip("Ile wraca na sekunde.")]
    [SerializeField, Min(0f)] private float recoveryPerSecond = 25f;
    [Tooltip("Ile sekund po ostatnim ciosie zaczyna wracac.")]
    [SerializeField, Min(0f)] private float recoveryDelay = 0.8f;

    [Header("Sprint")]
    [Tooltip("Ile kondycji na sekunde zabiera sprint.")]
    [SerializeField, Min(0f)] private float sprintCostPerSecond = 12f;
    [Tooltip("Ile kondycji trzeba miec, zeby zaczac sprint.")]
    [SerializeField, Min(0f)] private float minToStartSprint = 15f;

    [Header("Cios bez kondycji")]
    [Tooltip("Tempo ciosu, 1 = normalne.")]
    [SerializeField, Range(0.1f, 1f)] private float tiredSpeed = 0.7f;
    [Tooltip("Obrazenia, ogluszenie i odepchniecie, 1 = normalne.")]
    [SerializeField, Range(0f, 1f)] private float tiredStrength = 0.5f;

    private float current;
    private float hungerPart = 1f;
    private float fatiguePart = 1f;
    private float fatigueRecovery = 1f;
    private bool tooTiredToSprint;
    private float recoverAt;

    public float Current => current;
    /// <summary>Ile kondycji zostalo z pelnej, u glodnego nigdy nie dojdzie do 1.</summary>
    public float Normalized => current / maxStamina;
    /// <summary>Jaka czesc pelnej kondycji postac moze teraz miec (zmniejszaja to glod i zmeczenie, liczy sie wieksza kara).</summary>
    public float MaxPart => Mathf.Min(hungerPart, fatiguePart);
    /// <summary>Czy bardziej ogranicza zmeczenie niz glod.</summary>
    public bool IsLimitedByFatigue => fatiguePart < hungerPart;
    public float TiredSpeed => tiredSpeed;
    public float TiredStrength => tiredStrength;

    public bool CanStartSprint => !tooTiredToSprint && current >= minToStartSprint;

    private void Awake() => current = maxStamina;

    private void Update()
    {
        if (Time.time >= recoverAt) current = Mathf.MoveTowards(current, maxStamina * MaxPart, recoveryPerSecond * fatigueRecovery * Time.deltaTime);
    }

    /// <summary>Glod zmienia maksimum kondycji: 1 = pelna, 0.3 = o 70% mniejsza.</summary>
    public void SetMaxPart(float part)
    {
        hungerPart = Mathf.Clamp01(part);
        current = Mathf.Min(current, maxStamina * MaxPart);
    }

    /// <summary>Zmeczenie: maksimum kondycji, tempo powrotu i czy mozna sprintowac.</summary>
    public void SetFatigue(float part, float recovery, bool blocksSprint)
    {
        fatiguePart = Mathf.Clamp01(part);
        fatigueRecovery = recovery;
        tooTiredToSprint = blocksSprint;
        current = Mathf.Min(current, maxStamina * MaxPart);
    }

    /// <summary>Kondycja z zapisu gry.</summary>
    public void Restore(float stamina) => current = Mathf.Clamp(stamina, 0f, maxStamina * MaxPart);

    /// <summary>Powolne zuzycie, np. trzymanie bloku.</summary>
    public void Drain(float amount)
    {
        current = Mathf.Max(0f, current - amount);
        recoverAt = Time.time + recoveryDelay;
    }

    /// <summary>Jedna klatka sprintu. Zwraca false, gdy kondycja sie skonczyla.</summary>
    public bool DrainSprint()
    {
        Drain(sprintCostPerSecond * SkillEffects.SprintCost(this) * Time.deltaTime);
        if (TryGetComponent(out CharacterExperience experience)) experience.AddSprint(Time.deltaTime);
        return current > 0f && !tooTiredToSprint;
    }

    /// <summary>Zabiera kondycje. Zwraca false, gdy jej nie starczylo i cios bedzie slaby.</summary>
    public bool Spend(float amount)
    {
        bool enough = current >= amount;
        current = Mathf.Max(0f, current - amount);
        recoverAt = Time.time + recoveryDelay;
        return enough;
    }
}
