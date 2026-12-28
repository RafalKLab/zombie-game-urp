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
    private float recoverAt;

    public float Current => current;
    public float Normalized => current / maxStamina;
    public float TiredSpeed => tiredSpeed;
    public float TiredStrength => tiredStrength;

    public bool CanStartSprint => current >= minToStartSprint;

    private void Awake() => current = maxStamina;

    private void Update()
    {
        if (Time.time >= recoverAt) current = Mathf.MoveTowards(current, maxStamina, recoveryPerSecond * Time.deltaTime);
    }

    /// <summary>Powolne zuzycie, np. trzymanie bloku.</summary>
    public void Drain(float amount)
    {
        current = Mathf.Max(0f, current - amount);
        recoverAt = Time.time + recoveryDelay;
    }

    /// <summary>Jedna klatka sprintu. Zwraca false, gdy kondycja sie skonczyla.</summary>
    public bool DrainSprint()
    {
        Drain(sprintCostPerSecond * Time.deltaTime);
        return current > 0f;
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
