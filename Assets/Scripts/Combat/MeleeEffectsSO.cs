using UnityEngine;

/// <summary>Krew i dzwieki walki wrecz. Jeden plik moze byc wspolny dla wielu broni.</summary>
[CreateAssetMenu(menuName = "ScriptableObjects/MeleeEffects")]
public class MeleeEffectsSO : ScriptableObject
{
    [Header("Blood")]
    [Tooltip("Wylacznik krwi.")]
    public bool showBlood = true;
    public ParticleSystem bloodPrefab;
    public BloodSplat splatPrefab;
    [Tooltip("Na czym moze zostac plama.")]
    public LayerMask groundMask = ~0;

    [Header("Sound")]
    public AudioClip swingSound;
    [Range(0f, 1f)] public float swingVolume = 0.5f;
    public AudioClip[] hitSounds;
    [Range(0f, 1f)] public float hitVolume = 0.9f;

    [Header("Defense")]
    public AudioClip blockSound;
    public AudioClip parrySound;
    public AudioClip hurtSound;
    [Range(0f, 1f)] public float defenseVolume = 0.9f;
    public ParticleSystem parrySparksPrefab;

    public void PlayBlock(Vector3 point) => PlayAt(blockSound, point);

    public void PlayParry(Vector3 point, Vector3 direction)
    {
        PlayAt(parrySound, point);
        if (parrySparksPrefab != null)
            Instantiate(parrySparksPrefab, point, direction.sqrMagnitude > 0.01f ? Quaternion.LookRotation(direction) : Quaternion.identity);
    }

    public void PlayHurt(Vector3 point, Vector3 direction)
    {
        PlayAt(hurtSound, point);
        PlayBlood(point, direction, 0.6f);
    }

    /// <summary>Pocisk: troche krwi pryska w strone strzelca, wiecej leci dalej za pociskiem.</summary>
    public void PlayBulletHit(Vector3 point, Vector3 direction, float strength)
    {
        PlayBlood(point, direction, 0.8f * strength);
        if (showBlood && bloodPrefab != null)
        {
            ParticleSystem back = Instantiate(bloodPrefab, point, Quaternion.LookRotation(-direction));
            back.transform.localScale = Vector3.one * (0.45f * strength);
        }

        if (hitSounds != null && hitSounds.Length > 0) PlayAt(hitSounds[Random.Range(0, hitSounds.Length)], point);
    }

    private void PlayAt(AudioClip clip, Vector3 point)
    {
        if (clip != null) AudioSource.PlayClipAtPoint(clip, point, defenseVolume);
    }

    /// <summary>Krople leca od ciosu, a pod wrogiem zostaje plama. Sila 1 = zwykly cios.</summary>
    public void PlayBlood(Vector3 point, Vector3 direction, float strength)
    {
        if (!showBlood) return;

        if (bloodPrefab != null)
        {
            ParticleSystem blood = Instantiate(bloodPrefab, point, Quaternion.LookRotation(direction + Vector3.up * 0.35f));
            blood.transform.localScale = Vector3.one * strength;
        }

        if (splatPrefab == null) return;

        Vector3 from = point + direction * Random.Range(0.15f, 0.5f);
        if (Physics.Raycast(from, Vector3.down, out RaycastHit ground, 3f, groundMask, QueryTriggerInteraction.Ignore))
            BloodSplat.Spawn(splatPrefab, ground.point, ground.normal, strength);
    }
}
