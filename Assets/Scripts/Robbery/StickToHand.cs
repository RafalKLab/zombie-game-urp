using UnityEngine;

/// <summary>Rzecz wisi pod dlonia: idzie za nia, ale nie kreci sie razem z nadgarstkiem.</summary>
public class StickToHand : MonoBehaviour
{
    public Transform Hand { get; set; }
    /// <summary>Od dloni, w kierunkach postaci.</summary>
    public Vector3 Offset { get; set; }
    /// <summary>Ile sekund rzecz dojezdza do dloni.</summary>
    public float Blend { get; set; }

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float age;

    private void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    // po animacji
    private void LateUpdate()
    {
        if (Hand == null) return;

        age += Time.deltaTime;
        float part = Blend > 0f ? Mathf.SmoothStep(0f, 1f, age / Blend) : 1f;
        Quaternion facing = Quaternion.Euler(0f, Hand.root.eulerAngles.y, 0f);
        transform.SetPositionAndRotation(
            Vector3.Lerp(startPosition, Hand.position + facing * Offset, part),
            Quaternion.Slerp(startRotation, facing * Quaternion.Euler(0f, 90f, 0f), part));
    }
}
