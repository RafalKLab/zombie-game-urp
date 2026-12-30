using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Auto-przyneta. Kamien na kierownicy i podlaczony akumulator w bagazniku = klakson trabi i sciaga zombie.
/// Kolejnosc dowolna. Po wszystkim kamien przepada, a akumulator zostaje podlaczony.
/// </summary>
[RequireComponent(typeof(SoundLure))]
public class HornCar : MonoBehaviour, ISceneState
{
    public enum Part { Door, Trunk }

    [Serializable]
    private class OpenablePart
    {
        public Transform hinge;
        public Vector3 openAngles;
        public CinemachineCamera closeUpCamera;
        [NonSerialized] public bool isOpen;

        public void Turn(float speed)
        {
            Quaternion target = isOpen ? Quaternion.Euler(openAngles) : Quaternion.identity;
            hinge.localRotation = Quaternion.RotateTowards(hinge.localRotation, target, speed);
        }
    }

    [SerializeField] private OpenablePart door;
    [SerializeField] private OpenablePart trunk;
    [SerializeField, Min(1f)] private float openSpeed = 150f;

    [Header("Stone")]
    [SerializeField] private ItemDefinitionSO stoneItem;
    [SerializeField] private Transform stoneOnWheel;
    [Tooltip("Tu spada kamien, gdy klakson milknie. Potem znika.")]
    [SerializeField] private Transform stoneFallPoint;

    [Header("Battery")]
    [SerializeField] private GameObject looseCable;
    [SerializeField] private GameObject connectedCable;

    [Header("Horn")]
    [SerializeField, Min(1f)] private float hornTime = 40f;
    [Tooltip("Z ilu metrow zombie slysza klakson.")]
    [SerializeField, Min(0f)] private float hornRadius = 120f;
    [SerializeField, Min(0.1f)] private float noiseInterval = 1.5f;
    [SerializeField] private AudioSource hornSource;

    [Header("Sound")]
    [SerializeField] private AudioSource effectSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip stoneSound;
    [SerializeField] private AudioClip connectSound;

    private const int ActiveCameraPriority = 100;
    private const float StoneFallTime = 0.35f;
    // na koncu akumulator slabnie
    private const float WeakTime = 2.5f;
    private const float WeakPitch = 0.72f;

    private SoundLure lure;
    private Vector3 stoneRest;
    private bool isConnected;
    private bool hasStone;
    private float hornLeft;
    private float noiseIn;

    [Serializable]
    private struct SavedState
    {
        public bool doorOpen;
        public bool trunkOpen;
        public bool isConnected;
        public bool hasStone;
        public float hornLeft;
    }

    bool ISceneState.IsGone => false;

    public bool IsHornOn => hornLeft > 0f;
    public bool IsConnected => isConnected;
    public bool HasStone => hasStone;
    public bool IsOpen(Part part) => Get(part).isOpen;

    private void Awake()
    {
        lure = GetComponent<SoundLure>();
        stoneRest = stoneOnWheel.localPosition;
        ShowState();
    }

    private void Update()
    {
        door.Turn(openSpeed * Time.deltaTime);
        trunk.Turn(openSpeed * Time.deltaTime);
        if (IsHornOn) UpdateHorn();
    }

    public void Open(Part part)
    {
        OpenablePart opened = Get(part);
        if (opened.isOpen) return;

        opened.isOpen = true;
        effectSource.PlayOneShot(openSound);
    }

    public void SetCloseUp(Part part, bool active) => Get(part).closeUpCamera.Priority = active ? ActiveCameraPriority : 0;

    /// <summary>Czy ta postac moze teraz polozyc kamien na klaksonie.</summary>
    public bool CanPlaceStone(Inventory inventory) => !hasStone && inventory != null && inventory.GetTotalAmount(stoneItem) > 0;

    public bool TryPlaceStone(Inventory inventory)
    {
        if (!CanPlaceStone(inventory) || inventory.TryRemove(stoneItem, 1) <= 0) return false;

        hasStone = true;
        effectSource.PlayOneShot(stoneSound);
        ShowState();
        TryStartHorn();
        return true;
    }

    public bool TryConnectBattery()
    {
        if (isConnected) return false;

        isConnected = true;
        effectSource.PlayOneShot(connectSound);
        ShowState();
        TryStartHorn();
        return true;
    }

    public string SaveState() => JsonUtility.ToJson(new SavedState
    {
        doorOpen = door.isOpen,
        trunkOpen = trunk.isOpen,
        isConnected = isConnected,
        hasStone = hasStone,
        hornLeft = hornLeft,
    });

    public void LoadState(string state)
    {
        SavedState saved = JsonUtility.FromJson<SavedState>(state);
        door.isOpen = saved.doorOpen;
        trunk.isOpen = saved.trunkOpen;
        door.Turn(360f);
        trunk.Turn(360f);
        isConnected = saved.isConnected;
        hasStone = saved.hasStone;
        ShowState();
        if (saved.hornLeft > 0f) StartHorn(saved.hornLeft);
    }

    private OpenablePart Get(Part part) => part == Part.Door ? door : trunk;

    private void ShowState()
    {
        stoneOnWheel.gameObject.SetActive(hasStone);
        looseCable.SetActive(!isConnected);
        connectedCable.SetActive(isConnected);
    }

    private void TryStartHorn()
    {
        if (hasStone && isConnected && !IsHornOn) StartHorn(hornTime);
    }

    private void StartHorn(float seconds)
    {
        hornLeft = seconds;
        noiseIn = 0f;
        lure.IsActive = true;
        hornSource.pitch = 1f;
        hornSource.Play();
    }

    private void UpdateHorn()
    {
        hornLeft -= Time.deltaTime;
        if (hornLeft <= 0f)
        {
            StopHorn();
            return;
        }

        if (hornLeft < WeakTime) hornSource.pitch = Mathf.Lerp(WeakPitch, 1f, hornLeft / WeakTime);

        noiseIn -= Time.deltaTime;
        if (noiseIn > 0f) return;

        noiseIn = noiseInterval;
        Noise.Make(transform.position, hornRadius, transform);
    }

    private void StopHorn()
    {
        hornLeft = 0f;
        lure.IsActive = false;
        hornSource.Stop();
        hasStone = false;
        StartCoroutine(DropStone());
    }

    private IEnumerator DropStone()
    {
        for (float time = 0f; time < StoneFallTime; time += Time.deltaTime)
        {
            float part = time / StoneFallTime;
            stoneOnWheel.localPosition = Vector3.Lerp(stoneRest, stoneFallPoint.localPosition, part * part);
            yield return null;
        }

        effectSource.PlayOneShot(stoneSound);
        stoneOnWheel.localPosition = stoneRest;
        ShowState();
    }
}
