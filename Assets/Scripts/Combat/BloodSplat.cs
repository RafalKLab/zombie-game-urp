using System.Collections.Generic;
using UnityEngine;

/// <summary>Plama krwi na ziemi: szybko sie rozlewa, a po czasie znika.</summary>
public class BloodSplat : MonoBehaviour
{
    [SerializeField] private float lifetime = 30f;
    [SerializeField] private float growTime = 0.25f;
    [SerializeField] private float fadeTime = 2f;
    [SerializeField] private Vector2 size = new Vector2(0.4f, 0.7f);

    private const int MaxSplats = 40;
    private static readonly Queue<BloodSplat> splats = new();

    private float age;
    private float fullSize;

    public static void Spawn(BloodSplat prefab, Vector3 point, Vector3 normal, float strength)
    {
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        // rozne wysokosci, zeby nakladajace sie plamy nie migaly
        BloodSplat splat = Instantiate(prefab, point + normal * Random.Range(0.012f, 0.022f), rotation);
        splat.fullSize = Random.Range(prefab.size.x, prefab.size.y) * strength;
        splat.transform.localScale = Vector3.zero;

        splats.Enqueue(splat);
        while (splats.Count > MaxSplats)
        {
            BloodSplat oldest = splats.Dequeue();
            if (oldest != null) Destroy(oldest.gameObject);
        }
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        float grow = 1f - Mathf.Pow(1f - Mathf.Clamp01(age / growTime), 3f);
        float fade = Mathf.Clamp01((lifetime - age) / fadeTime);
        transform.localScale = Vector3.one * (fullSize * grow * fade);
    }
}
