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

    [Header("Performance")]
    [Tooltip("Swiatlo, ktorego kamera nie widzi (np. za sciana), nie jest liczone. Cienie jednej swiecy to ok. 0,5 ms na klatke.")]
    [SerializeField] private bool skipWhenUnseen = true;

    // ile losowych miejsc oswietlonych przez swiece sprawdza w kazdej klatce
    private const int ProbesPerFrame = 16;
    private const int RememberedSpots = 6;
    // po tylu sekundach bez widocznego miejsca gasnie, a zapala sie szybko
    private const float KeepSeconds = 3f;
    private const float ShowSeconds = 0.12f;
    private const float OffSurface = 0.03f;
    // ciecie kamery, np. zmiana postaci: wszystkie swiece pala sie od razu, a niewidoczne zgasna po chwili
    private const float CameraCut = 2f;
    private const float CameraTurn = 40f;

    private readonly Vector3[] seenSpots = new Vector3[RememberedSpots];
    private int spotCount;
    private int nextSpot;
    private float lastSeen = float.NegativeInfinity;
    private float seen; // 0 kamera nie widzi tego swiatla, 1 widzi
    private static readonly Plane[] viewPlanes = new Plane[6];
    private static int viewFrame = -1;
    private static Vector3 viewPosition;
    private static Vector3 viewForward;
    private static bool viewCut;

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
        UpdateSeen();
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
        lightSource.enabled = burning && seen > 0f;
        foreach (Transform flame in flames) flame.gameObject.SetActive(burning);
        if (!burning) return;

        float noise = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
        float power = strength * (1f - flicker * noise);

        lightSource.intensity = fullIntensity * power * seen;
        Vector3 flameScale = new Vector3(1f, 0.75f + 0.5f * noise, 1f) * strength;
        foreach (Transform flame in flames) flame.localScale = flameScale;
    }

    /// <summary>Losowe promienie ze swiecy pokazuja, co ona oswietla. Gdy kamera widzi choc jedno takie miejsce, swiatlo jest potrzebne.</summary>
    private void UpdateSeen()
    {
        Camera view = Camera.main;
        if (!skipWhenUnseen || view == null)
        {
            seen = 1f;
            return;
        }

        UpdateView(view);
        if (viewCut) seen = 1f;
        if (viewCut || CanBeSeen(view)) lastSeen = Time.time;
        bool needed = Time.time - lastSeen < KeepSeconds;
        seen = Mathf.MoveTowards(seen, needed ? 1f : 0f, Time.deltaTime / ShowSeconds);
    }

    /// <summary>Raz na klatke, wspolnie dla wszystkich swiec.</summary>
    private static void UpdateView(Camera view)
    {
        if (viewFrame == Time.frameCount) return;

        Transform eye = view.transform;
        viewCut = viewFrame < 0 || Vector3.Distance(eye.position, viewPosition) > CameraCut || Vector3.Angle(eye.forward, viewForward) > CameraTurn;
        viewFrame = Time.frameCount;
        viewPosition = eye.position;
        viewForward = eye.forward;
        GeometryUtility.CalculateFrustumPlanes(view, viewPlanes);
    }

    private bool CanBeSeen(Camera view)
    {
        Vector3 center = lightSource.transform.position;
        float range = lightSource.range;
        if (!GeometryUtility.TestPlanesAABB(viewPlanes, new Bounds(center, Vector3.one * (range * 2f)))) return false;

        Vector3 eye = view.transform.position;
        if (IsSpotSeen(center, eye)) return true;
        for (int i = 0; i < spotCount; i++)
            if (IsSpotSeen(seenSpots[i], eye)) return true;

        for (int i = 0; i < ProbesPerFrame; i++)
        {
            if (!Physics.Raycast(center, Random.onUnitSphere, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;

            Vector3 spot = hit.point + hit.normal * OffSurface;
            if (!IsSpotSeen(spot, eye)) continue;

            seenSpots[nextSpot] = spot;
            nextSpot = (nextSpot + 1) % RememberedSpots;
            spotCount = Mathf.Min(spotCount + 1, RememberedSpots);
            return true;
        }
        return false;
    }

    private static bool IsSpotSeen(Vector3 spot, Vector3 eye)
    {
        foreach (Plane plane in viewPlanes)
            if (!plane.GetSide(spot)) return false;
        return !Physics.Linecast(eye, spot, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}
