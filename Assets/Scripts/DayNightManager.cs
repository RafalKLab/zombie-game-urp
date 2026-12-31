using System;
using UnityEngine;
using UnityEngine.Rendering;

public class DayNightManager : MonoBehaviour
{
    public static DayNightManager Instance { get; private set; }

    /// <summary>O polnocy, z numerem nowego dnia.</summary>
    public event Action<int> OnDayChanged;

    private const float SunriseHour = 6f;
    private const float MidnightTime = 0.75f; // timeOfDay o 24:00

    [Header("Presets")]
    [SerializeField] private LightingPreset dawnPreset;
    [SerializeField] private LightingPreset dayPreset;
    [SerializeField] private LightingPreset duskPreset;
    [SerializeField] private LightingPreset nightPreset;

    [Header("Sun")]
    [SerializeField] private Light sunLight;
    [SerializeField] private float sunYawY = 45f;

    [Tooltip("O ktorej godzinie zaczyna sie gra.")]
    [SerializeField, Range(0f, 24f)] private float startHour = SunriseHour;

    [Header("Moon")]
    [SerializeField] private Light moonLight;

    [Header("Sky and fog")]
    [Tooltip("Czy pora dnia zmienia tez niebo, mgle i odbicia. W starych scenach wylaczone.")]
    [SerializeField] private bool controlSky = false;
    [SerializeField] private float nightSkyExposure = 0.12f;
    [Tooltip("Jasnosc nocy: ksiezyc i cienie. 1 = normalnie, mniej = ciemniej.")]
    [SerializeField, Range(0f, 4f)] private float nightBrightness = 1f;
    [Tooltip("Efekty kamery tylko na noc, np. blade kolory.")]
    [SerializeField] private Volume nightVolume;
    [Tooltip("Swiatlo otoczenia noca w menu i w widoku bazy, zeby dalo sie cos zobaczyc.")]
    [SerializeField] private Color menuNightAmbient = new Color(0.17f, 0.21f, 0.34f);

    [Header("Debug")]
    [SerializeField] private bool freezeCycle = false;
    [SerializeField] private bool useDebugSunAngle = false;
    [SerializeField, Range(0f, 360f)] private float debugSunAngle = 0f;

    private static readonly int ExposureId = Shader.PropertyToID("_Exposure");
    // noca niebo rysuje sie wedlug ksiezyca; w tych katach slonce jest juz gleboko pod ziemia
    private const float MoonSkyStart = 200f;
    private const float MoonSkyEnd = 345f;
    private const float SkyFade = 15f;

    private Material sky;
    private float daySkyExposure;
    private float timeOfDay; // 0..1, od wschodu slonca

    /// <summary>Ktory to dzien gry, od 1. Rosnie o polnocy.</summary>
    public int CurrentDay { get; private set; } = 1;
    /// <summary>Godzina 0-24.</summary>
    public float Hour => HourOf(timeOfDay);
    /// <summary>0-1, liczone od wschodu slonca.</summary>
    public float TimeOfDay => timeOfDay;
    /// <summary>Godziny gry od polnocy pierwszego dnia, bez zerowania.</summary>
    public float TotalHours => TotalHoursOf(CurrentDay, timeOfDay);
    public static float TotalHoursOf(int day, float dayTime) => (day - 1) * 24f + HourOf(dayTime);
    public bool IsNight => timeOfDay >= 0.5f;

    private void Awake()
    {
        Instance = this;
        timeOfDay = Mathf.Repeat((startHour - SunriseHour) / 24f, 1f);

        if (controlSky && RenderSettings.skybox != null)
        {
            // kopia, zeby gra nie zmieniala materialu w projekcie
            sky = new Material(RenderSettings.skybox);
            daySkyExposure = sky.GetFloat(ExposureId);
            RenderSettings.skybox = sky;
        }

        RenderSettings.ambientMode = AmbientMode.Flat;

        if (moonLight != null && nightPreset != null)
        {
            moonLight.color = nightPreset.sunColor;
            moonLight.intensity = 0f;
        }
    }

    private void Update()
    {
        if (sunLight == null) return;

        if (useDebugSunAngle)
        {
            timeOfDay = Mathf.Repeat(debugSunAngle / 360f, 1f);
        }
        else if (!freezeCycle)
        {
            float halfMinutes = IsNight ? DayNightSettingsSO.Instance.NightMinutes : DayNightSettingsSO.Instance.DayMinutes;
            AdvanceTime(0.5f * Time.deltaTime / (halfMinutes * 60f));
        }

        UpdateSunRotation();
        ApplyPreset();
        if (sky != null) UpdateSky();
        if (nightVolume != null) nightVolume.weight = IsMenuOpen() ? 0f : GetNightAmount();
    }

    public static float HourOf(float dayTime) => Mathf.Repeat(dayTime * 24f + SunriseHour, 24f);

    /// <summary>Dzien i pora po tylu godzinach. Dzien rosnie o polnocy, tak jak w grze.</summary>
    public static (int day, float time) AddHours(int day, float time, float hours)
    {
        float sinceMidnight = Mathf.Repeat(time - MidnightTime, 1f) + hours / 24f;
        return (day + Mathf.FloorToInt(sinceMidnight), Mathf.Repeat(sinceMidnight + MidnightTime, 1f));
    }

    /// <summary>Czas z zapisu gry. Polnoc sie przy tym nie liczy, wiec nikt nie zjada posilku drugi raz.</summary>
    public void Restore(int day, float savedTimeOfDay)
    {
        CurrentDay = day;
        timeOfDay = Mathf.Repeat(savedTimeOfDay, 1f);
    }

    private void OnDestroy()
    {
        if (sky != null) Destroy(sky);
    }

    private void UpdateSky()
    {
        float angle = GetSunAngle();
        bool moonSky = moonLight != null && angle > MoonSkyStart && angle < MoonSkyEnd;

        RenderSettings.sun = moonSky ? moonLight : sunLight;

        float fade = Mathf.Clamp01(Mathf.Min(angle - MoonSkyStart, MoonSkyEnd - angle) / SkyFade);
        sky.SetFloat(ExposureId, moonSky ? nightSkyExposure * fade : daySkyExposure);
    }

    private void AdvanceTime(float delta)
    {
        float before = timeOfDay;
        timeOfDay = Mathf.Repeat(before + delta, 1f);

        if (before >= MidnightTime || before + delta < MidnightTime) return;

        CurrentDay++;
        OnDayChanged?.Invoke(CurrentDay);
    }

    private void UpdateSunRotation()
    {
        float sunAngleX = timeOfDay * 360f;
        sunLight.transform.rotation = Quaternion.Euler(sunAngleX, sunYawY, 0f);
    }

    private void ApplyPreset()
    {
        float sunAngle = GetSunAngle();

        if (sunAngle < 45f) // Dawn
        {
            float t = Mathf.InverseLerp(0f, 45f, sunAngle);
            ApplyLerp(dawnPreset, dayPreset, t);
        }
        else if (sunAngle < 180f) // Day
        {
            float t = Mathf.InverseLerp(45f, 180f, sunAngle);
            ApplyLerp(dayPreset, duskPreset, t);
        }
        else if (sunAngle < 225f) // Dusk
        {
            // ziemia ciemnieje razem z niebem
            float t = Mathf.InverseLerp(180f, controlSky ? MoonSkyStart : 225f, sunAngle);
            ApplyLerp(duskPreset, nightPreset, t);
        }
        else // Night
        {
            // ciemno jest do samego switu
            float t = Mathf.InverseLerp(controlSky ? MoonSkyEnd : 225f, 360f, sunAngle);
            ApplyLerp(nightPreset, dawnPreset, t);
        }
    }

    private void ApplyLerp(LightingPreset a, LightingPreset b, float t)
    {
        if (a == null || b == null) return;

        sunLight.color = Color.Lerp(a.sunColor, b.sunColor, t);

        float baseIntensity = Mathf.Lerp(a.sunIntensity, b.sunIntensity, t);

        // 
        float sunHeightFactor = Mathf.Clamp01(
            Vector3.Dot(sunLight.transform.forward, Vector3.down)
        );

        sunLight.intensity = baseIntensity * sunHeightFactor;

        RenderSettings.ambientLight = Color.Lerp(a.ambientColor, b.ambientColor, t)
            * Mathf.Lerp(1f, nightBrightness, GetNightAmount());

        RenderSettings.ambientIntensity = Mathf.Lerp(a.ambientIntensity, b.ambientIntensity, t);

        if (controlSky)
        {
            RenderSettings.fogColor = Color.Lerp(a.fogColor, b.fogColor, t);
            RenderSettings.reflectionIntensity = Mathf.Lerp(a.reflectionIntensity, b.reflectionIntensity, t);
            RenderSettings.fogStartDistance = Mathf.Lerp(a.fogStart, b.fogStart, t);
            RenderSettings.fogEndDistance = Mathf.Lerp(a.fogEnd, b.fogEnd, t);

            if (IsMenuOpen()) BrightenForMenu();
        }

        // MOON (fixed)
        if (moonLight != null && nightPreset != null)
        {
            float nightFactor = 1f - sunHeightFactor;
            moonLight.intensity = nightPreset.sunIntensity * nightFactor * nightBrightness;
        }
    }

    /// <summary>0 w dzien, 1 w srodku nocy.</summary>
    private float GetNightAmount()
    {
        float angle = GetSunAngle();
        return Mathf.InverseLerp(180f, MoonSkyStart, angle) * Mathf.InverseLerp(360f, MoonSkyEnd, angle);
    }

    private static bool IsMenuOpen()
    {
        return UiEventsManager.Instance != null && !UiEventsManager.Instance.IsGameplayUi();
    }

    private void BrightenForMenu()
    {
        RenderSettings.fogStartDistance = dayPreset.fogStart;
        RenderSettings.fogEndDistance = dayPreset.fogEnd;
        RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, menuNightAmbient, GetNightAmount());
    }

    [Serializable]
    private class LightingPreset
    {
        public float sunIntensity = 1f;
        public Color sunColor = Color.white;

        public Color ambientColor = new Color(0.2f, 0.2f, 0.2f, 1f);

        public float ambientIntensity = 1f;

        public Color fogColor = Color.gray;
        [Range(0f, 1f)] public float reflectionIntensity = 1f;
        [Tooltip("Od ilu metrow swiat zaczyna znikac we mgle i gdzie znika calkiem.")]
        public float fogStart = 45f;
        public float fogEnd = 210f;
    }

    private float GetSunAngle()
    {
        return timeOfDay * 360f;
    }
}