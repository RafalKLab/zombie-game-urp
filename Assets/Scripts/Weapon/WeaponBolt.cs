using UnityEngine;

/// <summary>Ruchomy zamek broni: przy strzale szybko cofa sie i wraca.</summary>
public class WeaponBolt : MonoBehaviour
{
    [Tooltip("Czesc modelu, ktora sie rusza, np. Tiro w AK47.")]
    [SerializeField] private Transform bolt;
    [Tooltip("Jak daleko sie cofa (metry).")]
    [SerializeField, Min(0f)] private float distance = 0.07f;
    [Tooltip("Czas cofania (sekundy). Razem z powrotem powinien byc krotszy niz przerwa miedzy strzalami.")]
    [SerializeField, Min(0.001f)] private float backTime = 0.025f;
    [Tooltip("Czas powrotu (sekundy).")]
    [SerializeField, Min(0.001f)] private float returnTime = 0.06f;

    private Vector3 restPosition;
    private Vector3 backOffset;
    private float timer;
    private bool moving;

    private void Awake()
    {
        if (bolt == null) return;

        restPosition = bolt.localPosition;
        // do tylu wzgledem broni, niezaleznie od obrotu i skali czesci w modelu
        backOffset = bolt.parent.InverseTransformVector(transform.TransformVector(Vector3.back * distance));
    }

    public void Play()
    {
        if (bolt == null) return;

        timer = 0f;
        moving = true;
    }

    private void Update()
    {
        if (!moving) return;

        timer += Time.deltaTime;
        float back = timer < backTime ? timer / backTime : 1f - (timer - backTime) / returnTime;
        if (timer >= backTime + returnTime)
        {
            back = 0f;
            moving = false;
        }

        bolt.localPosition = restPosition + backOffset * back;
    }

    private void OnDisable()
    {
        if (!moving) return;

        moving = false;
        bolt.localPosition = restPosition;
    }
}
