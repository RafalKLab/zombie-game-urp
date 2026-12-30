using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Rzecz, ktora halasem sciaga zombie i wokol ktorej staja (np. auto z klaksonem).
/// Halas robi wlasciciel przez Noise.Make z tym obiektem jako sprawca. Bok i przod obrysu: Half Size.
/// </summary>
public class SoundLure : MonoBehaviour
{
    [Tooltip("Pol szerokosci (X) i pol dlugosci (Y) obrysu, w metrach.")]
    [SerializeField] private Vector2 halfSize = new Vector2(0.9f, 2.2f);
    [Tooltip("Jak daleko od obrysu stoja zombie.")]
    [SerializeField, Min(0f)] private float standOff = 0.6f;
    [Tooltip("Odstep miedzy zombie.")]
    [SerializeField, Min(0.3f)] private float spacing = 1f;
    [Tooltip("Tam nikt nie staje, np. otwarte drzwi. Promien: Blocked Radius.")]
    [SerializeField] private Transform[] blockedPlaces;
    [SerializeField, Min(0f)] private float blockedRadius = 0.7f;

    [Header("Hits")]
    [SerializeField] private AudioSource hitSource;
    [SerializeField] private AudioClip[] hitSounds;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 0.6f;
    [Tooltip("To drga przy kazdym ciosie.")]
    [SerializeField] private Transform shakenModel;
    [SerializeField] private float shakeAngle = 1.2f;

    private const int Rings = 3;
    private const float ShakeTime = 0.25f;

    private readonly Dictionary<ZombieAi, Vector3> taken = new();
    private float shakeLeft;
    private float shakeSide = 1f;

    public bool IsActive { get; set; }

    /// <summary>Najblizsze wolne miejsce przy obrysie, a gdy brakuje, w dalszym rzedzie.</summary>
    public Vector3 TakeSpot(ZombieAi zombie, Vector3 from, int areaMask)
    {
        taken.Remove(zombie);
        for (int ring = 0; ring < Rings; ring++)
        {
            if (!TryFindSpot(standOff + ring * spacing, from, areaMask, out Vector3 spot)) continue;

            taken[zombie] = spot;
            return spot;
        }

        return NavMesh.SamplePosition(transform.position, out NavMeshHit near, 6f, areaMask) ? near.position : transform.position;
    }

    public void LeaveSpot(ZombieAi zombie) => taken.Remove(zombie);

    public Vector3 GetNearestPoint(Vector3 from)
    {
        Vector3 local = transform.InverseTransformPoint(from);
        local.x = Mathf.Clamp(local.x, -halfSize.x, halfSize.x);
        local.z = Mathf.Clamp(local.z, -halfSize.y, halfSize.y);
        return transform.TransformPoint(local);
    }

    public void TakeHit(Vector3 from)
    {
        Vector3 point = GetNearestPoint(from);
        // kto wali w zamkniete drzwi, jest za daleko
        if ((point - from).sqrMagnitude > 4f) return;

        shakeLeft = ShakeTime;
        shakeSide = Vector3.Dot(point - from, transform.right) > 0f ? -1f : 1f;
        if (hitSource == null || hitSounds.Length == 0) return;

        hitSource.pitch = Random.Range(0.85f, 1.15f);
        hitSource.PlayOneShot(hitSounds[Random.Range(0, hitSounds.Length)], hitVolume * Random.Range(0.7f, 1f));
    }

    private void Update()
    {
        if (shakeLeft <= 0f || shakenModel == null) return;

        shakeLeft = Mathf.Max(0f, shakeLeft - Time.deltaTime);
        float strength = shakeLeft / ShakeTime;
        shakenModel.localRotation = Quaternion.Euler(0f, 0f, shakeSide * shakeAngle * strength * Mathf.Cos((1f - strength) * 12f));
        if (shakeLeft <= 0f) shakenModel.localRotation = Quaternion.identity;
    }

    private bool TryFindSpot(float distance, Vector3 from, int areaMask, out Vector3 best)
    {
        best = default;
        float bestDistance = float.MaxValue;
        float x = halfSize.x + distance;
        float z = halfSize.y + distance;
        float length = 4f * (x + z);
        int count = Mathf.Max(4, Mathf.FloorToInt(length / spacing));

        for (int i = 0; i < count; i++)
        {
            Vector3 spot = transform.TransformPoint(PointOnOutline(x, z, length * i / count));
            float away = (spot - from).sqrMagnitude;
            if (away >= bestDistance || IsTaken(spot) || IsBlocked(spot)) continue;
            if (!NavMesh.SamplePosition(spot, out NavMeshHit hit, 0.5f, areaMask)) continue;

            bestDistance = away;
            best = hit.position;
        }

        return bestDistance < float.MaxValue;
    }

    private static Vector3 PointOnOutline(float x, float z, float along)
    {
        if (along < 2f * x) return new Vector3(along - x, 0f, -z);
        along -= 2f * x;
        if (along < 2f * z) return new Vector3(x, 0f, along - z);
        along -= 2f * z;
        if (along < 2f * x) return new Vector3(x - along, 0f, z);
        along -= 2f * x;
        return new Vector3(-x, 0f, z - along);
    }

    private bool IsTaken(Vector3 spot)
    {
        float tooClose = spacing * 0.8f;
        foreach (Vector3 other in taken.Values)
            if ((other - spot).sqrMagnitude < tooClose * tooClose) return true;
        return false;
    }

    private bool IsBlocked(Vector3 spot)
    {
        foreach (Transform place in blockedPlaces)
        {
            Vector3 to = place.position - spot;
            to.y = 0f;
            if (to.sqrMagnitude < blockedRadius * blockedRadius) return true;
        }
        return false;
    }
}
