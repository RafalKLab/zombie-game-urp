using UnityEngine;

/// <summary>Swieca albo lampa, ktora sama zapala sie na noc i gasnie rano.</summary>
public class NightLight : MonoBehaviour
{
    [SerializeField] private Light lightSource;
    [Tooltip("Widoczne plomienie. Ruszaja sie razem ze swiatlem.")]
    [SerializeField] private Transform[] flames;

    [Header("Hours")]
    [Tooltip("Pali sie zawsze, bez patrzenia na godzine.")]
    [SerializeField] private bool alwaysOn;
    [SerializeField, Range(0f, 24f)] private float lightAtHour = 18.3f;
    [SerializeField, Range(0f, 24f)] private float putOutAtHour = 6.3f;
    [Tooltip("Kazda swieca zapala sie troche pozniej, najwyzej o tyle godzin gry.")]
    [SerializeField] private float randomDelayHours = 0.5f;

    [Header("Flicker")]
    [Tooltip("0 = rowne swiatlo.")]
    [SerializeField, Range(0f, 1f)] private float flicker = 0.25f;
    [SerializeField] private float flickerSpeed = 3f;
    [SerializeField] private float fadeSeconds = 0.8f;

    private float fullIntensity;
    private float delay;
    private float seed;
    private float strength; // 0 zgaszona, 1 pali sie

    private void Awake()
    {
        fullIntensity = lightSource.intensity;
        delay = Random.value * randomDelayHours;
        seed = Random.value * 100f;
        Apply();
    }

    private void Update()
    {
        float target = ShouldBurn() ? 1f : 0f;
        if (strength == 0f && target == 0f) return;

        strength = Mathf.MoveTowards(strength, target, Time.deltaTime / fadeSeconds);
        Apply();
    }

    private bool ShouldBurn()
    {
        if (alwaysOn) return true;

        DayNightManager dayNight = DayNightManager.Instance;
        if (dayNight == null) return false;

        float hour = dayNight.Hour;
        return hour >= lightAtHour + delay || hour < putOutAtHour + delay;
    }

    private void Apply()
    {
        bool burning = strength > 0f;
        lightSource.enabled = burning;
        foreach (Transform flame in flames) flame.gameObject.SetActive(burning);
        if (!burning) return;

        float noise = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
        float power = strength * (1f - flicker * noise);

        lightSource.intensity = fullIntensity * power;
        Vector3 flameScale = new Vector3(1f, 0.75f + 0.5f * noise, 1f) * strength;
        foreach (Transform flame in flames) flame.localScale = flameScale;
    }
}
