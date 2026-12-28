using UnityEngine;

/// <summary>Zar po ognisku: swiatlo i rozgrzane drewno powoli przygasaja i rozjasniaja sie.</summary>
public class EmberGlow : MonoBehaviour
{
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private Light glowLight;
    [SerializeField] private Renderer embers;
    [SerializeField, Range(0f, 1f)] private float strength = 0.45f;
    [SerializeField] private float speed = 0.7f;

    private float baseIntensity;
    private MaterialPropertyBlock block;
    private Color[] baseColors;

    private void Awake()
    {
        baseIntensity = glowLight.intensity;
        block = new MaterialPropertyBlock();

        Material[] materials = embers.sharedMaterials;
        baseColors = new Color[materials.Length];
        for (int i = 0; i < materials.Length; i++)
            baseColors[i] = materials[i].IsKeywordEnabled("_EMISSION") ? materials[i].GetColor(EmissionId) : Color.black;
    }

    private void Update()
    {
        float time = Time.unscaledTime * speed;
        float noise = Mathf.PerlinNoise(time, 0.3f) * 0.7f + Mathf.PerlinNoise(time * 3.1f, 7.7f) * 0.3f;
        float glow = 1f - strength + strength * 2f * noise;

        glowLight.intensity = baseIntensity * glow;

        for (int i = 0; i < baseColors.Length; i++)
        {
            if (baseColors[i] == Color.black) continue;

            block.SetColor(EmissionId, baseColors[i] * glow);
            embers.SetPropertyBlock(block, i);
        }
    }
}
