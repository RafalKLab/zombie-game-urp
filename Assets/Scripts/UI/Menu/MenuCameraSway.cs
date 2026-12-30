using UnityEngine;

/// <summary>Kamera w menu glownym lekko plywa, zeby obraz nie stal w miejscu.</summary>
public class MenuCameraSway : MonoBehaviour
{
    [SerializeField] private float moveAmount = 0.05f;
    [SerializeField] private float turnAmount = 0.6f;
    [SerializeField] private float speed = 0.12f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake() => transform.GetPositionAndRotation(out startPosition, out startRotation);

    private void Update()
    {
        float time = Time.unscaledTime * speed;
        Vector3 move = new Vector3(Wave(time, 0f), Wave(time, 10f), 0f) * moveAmount;
        Quaternion turn = Quaternion.Euler(Wave(time, 20f) * turnAmount, Wave(time, 30f) * turnAmount, 0f);
        transform.SetPositionAndRotation(startPosition + startRotation * move, startRotation * turn);
    }

    private static float Wave(float time, float row) => Mathf.PerlinNoise(time, row + 0.5f) * 2f - 1f;
}
