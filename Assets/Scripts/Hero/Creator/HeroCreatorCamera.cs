using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>Kamera kreatora: przeciaganie obraca, kolko przybliza od calej postaci do twarzy.</summary>
public class HeroCreatorCamera : MonoBehaviour
{
    [Header("Whole body")]
    [SerializeField] private float bodyHeight = 0.95f;
    [SerializeField] private float bodyDistance = 4.2f;

    [Header("Face")]
    [SerializeField] private float faceHeight = 1.62f;
    [SerializeField] private float faceDistance = 1.35f;
    [Tooltip("Kat z gory; 0 = na wysokosci oczu.")]
    [SerializeField] private float facePitch = 0f;

    [Header("Crowd")]
    [SerializeField] private float crowdHeight = 1f;
    [SerializeField] private float crowdDistance = 10.5f;

    [Header("Control")]
    [SerializeField] private float turnSpeed = 0.35f;
    [SerializeField] private float zoomStep = 0.15f;
    [SerializeField] private float smoothing = 10f;
    [Tooltip("Przesuniecie w bok (czesc odleglosci), zeby panel nie zaslanial postaci.")]
    [SerializeField] private float sideShift = 0.17f;

    private const float HeadCenter = 0.06f;

    private float yaw = 200f;
    private float pitch = 6f;
    private float zoom;
    private float shownYaw = 200f;
    private float shownPitch = 6f;
    private float shownZoom;
    private float crowdBlend;
    private bool isDragging;

    public bool IsCrowd { get; set; }

    /// <summary>Zombie sie garbia: zblizenie idzie za glowa. Pusto = stala wysokosc twarzy.</summary>
    public Transform Head { get; set; }

    public void ShowBody() => zoom = 0f;

    public void ShowFace()
    {
        zoom = 1f;
        yaw = 190f;
        pitch = facePitch;
    }

    private void LateUpdate()
    {
        ReadMouse();

        float t = 1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime);
        shownYaw = Mathf.Lerp(shownYaw, yaw, t);
        shownPitch = Mathf.Lerp(shownPitch, pitch, t);
        shownZoom = Mathf.Lerp(shownZoom, zoom, t);
        crowdBlend = Mathf.Lerp(crowdBlend, IsCrowd ? 1f : 0f, t);

        float height = Mathf.Lerp(Mathf.Lerp(bodyHeight, faceHeight, shownZoom), crowdHeight, crowdBlend);
        float distance = Mathf.Lerp(Mathf.Lerp(bodyDistance, faceDistance, shownZoom), crowdDistance, crowdBlend);

        Quaternion rotation = Quaternion.Euler(shownPitch, shownYaw, 0f);
        Vector3 center = Vector3.up * height;
        if (Head != null) center = Vector3.Lerp(center, Head.position + Head.up * HeadCenter, shownZoom * (1f - crowdBlend));
        Vector3 pivot = center + rotation * Vector3.left * (sideShift * distance);
        transform.SetPositionAndRotation(pivot - rotation * Vector3.forward * distance, rotation);
    }

    private void ReadMouse()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        bool isOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        bool isPressed = mouse.leftButton.isPressed || mouse.rightButton.isPressed;
        if (!isPressed) isDragging = false;
        else if (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame) isDragging = !isOverUi;

        if (isDragging)
        {
            Vector2 delta = mouse.delta.ReadValue() * turnSpeed;
            yaw += delta.x;
            pitch = Mathf.Clamp(pitch - delta.y, -8f, 60f);
        }

        float scroll = mouse.scroll.ReadValue().y;
        if (!isOverUi && scroll != 0f) zoom = Mathf.Clamp01(zoom + Mathf.Sign(scroll) * zoomStep);
    }
}
