using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Wlasny nastroj sceny wyboru postaci. Gdy menu jest otwarte, wlacza chate i jej swiatla,
/// a slonce, ksiezyc, mgle i swiatlo otoczenia z mapy zastepuje swoimi. Po wyjsciu wszystko wraca.
/// </summary>
[DefaultExecutionOrder(1000)] // po DayNightManager, ktory co klatke ustawia swiatlo
public class StageAtmosphere : MonoBehaviour
{
    [SerializeField] private SelectCharacterStage stage;
    [Tooltip("Obiekty widoczne tylko w menu postaci: chata, swiatla, dym.")]
    [SerializeField] private GameObject[] stageObjects;
    [SerializeField] private Color ambientColor = new Color(0.10f, 0.115f, 0.15f);
    [SerializeField, Range(0f, 1f)] private float reflectionIntensity = 0.15f;

    private readonly List<Light> hiddenLights = new();
    private bool active;

    private AmbientMode savedAmbientMode;
    private Color savedAmbientColor;
    private float savedReflections;
    private bool savedFog;

    private void Awake() => SetStageObjects(false);

    private void LateUpdate()
    {
        if (stage.IsActive != active)
        {
            if (stage.IsActive) Enter();
            else Leave();
        }

        if (!active) return;

        RenderSettings.ambientLight = ambientColor;
        RenderSettings.reflectionIntensity = reflectionIntensity;
    }

    private void OnDisable()
    {
        if (active) Leave();
    }

    private void Enter()
    {
        active = true;

        savedAmbientMode = RenderSettings.ambientMode;
        savedAmbientColor = RenderSettings.ambientLight;
        savedReflections = RenderSettings.reflectionIntensity;
        savedFog = RenderSettings.fog;

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.fog = false;

        foreach (Light mapLight in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (mapLight.type != LightType.Directional || !mapLight.enabled) continue;

            mapLight.enabled = false;
            hiddenLights.Add(mapLight);
        }

        SetStageObjects(true);
    }

    private void Leave()
    {
        active = false;

        RenderSettings.ambientMode = savedAmbientMode;
        RenderSettings.ambientLight = savedAmbientColor;
        RenderSettings.reflectionIntensity = savedReflections;
        RenderSettings.fog = savedFog;

        foreach (Light mapLight in hiddenLights)
        {
            if (mapLight != null) mapLight.enabled = true;
        }
        hiddenLights.Clear();

        SetStageObjects(false);
    }

    private void SetStageObjects(bool visible)
    {
        foreach (GameObject stageObject in stageObjects)
        {
            if (stageObject != null) stageObject.SetActive(visible);
        }
    }
}
