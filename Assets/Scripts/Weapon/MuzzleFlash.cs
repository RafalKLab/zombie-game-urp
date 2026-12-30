using UnityEngine;

/// <summary>Blysk z lufy: przez ulamek sekundy, za kazdym razem troche inny. Dym leci chwile dluzej.</summary>
public class MuzzleFlash : MonoBehaviour
{
    [Tooltip("Plomien i swiatlo, gasna po Flash Time.")]
    [SerializeField] private Transform flame;
    [SerializeField] private Light flashLight;
    [SerializeField, Min(0.01f)] private float flashTime = 0.07f;
    [SerializeField] private Vector2 size = new(0.85f, 1.2f);
    [Tooltip("Po tylu sekundach znika takze dym.")]
    [SerializeField, Min(0.1f)] private float lifetime = 1.5f;

    private float age;
    private float fullSize;
    private float lightIntensity;

    private void Awake()
    {
        fullSize = Random.Range(size.x, size.y);
        flame.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        flame.localScale = Vector3.one * fullSize;
        lightIntensity = flashLight.intensity;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        age += Time.deltaTime;
        float left = 1f - Mathf.Clamp01(age / flashTime);
        flame.localScale = Vector3.one * (fullSize * Mathf.Sqrt(left));
        flashLight.intensity = lightIntensity * left;
        if (left > 0f) return;

        flame.gameObject.SetActive(false);
        flashLight.enabled = false;
    }
}
