using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponTypeSO weaponTypeSO;
    [SerializeField] private Transform muzzle;
    [Tooltip("Ruchomy zamek. Moze byc pusty.")]
    [SerializeField] private WeaponBolt bolt;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
    }

    public Transform GetMuzzle()
    {
        return muzzle;
    }

    public void PlayShot(ShotResult shot)
    {
        PlayShotAudio();
        ShowTracer(shot);
        ShowMuzzleFlash(shot);
        if (bolt != null) bolt.Play();
        if (weaponTypeSO != null) Noise.Make(muzzle.position, weaponTypeSO.noiseRadius, transform.root);
    }

    public void PlayCooldown()
    {
        PlayCooldownAudio();
    }

    public void PlayReload()
    {
        PlayReloadAudio();
    }

    private void PlayShotAudio()
    {
        if (audioSource == null) return;
        if (weaponTypeSO == null) return;
        if (weaponTypeSO.shotClip == null) return;

        audioSource.PlayOneShot(weaponTypeSO.shotClip, weaponTypeSO.shotVolume);
    }
    
    private void PlayReloadAudio()
    {
        if (audioSource == null) return;
        if (weaponTypeSO == null) return;
        if (weaponTypeSO.reloadClip == null) return;

        audioSource.PlayOneShot(weaponTypeSO.reloadClip, weaponTypeSO.reloadVolume);
    }

    private void PlayCooldownAudio()
    {
        if (audioSource == null) return;
        if (weaponTypeSO == null) return;
        if (weaponTypeSO.shotCooldownClip == null) return;

        audioSource.PlayOneShot(weaponTypeSO.shotCooldownClip, weaponTypeSO.shotCooldownVolume);
    }

    private void ShowTracer(ShotResult shot)
    {
        if (weaponTypeSO == null) return;
        if (weaponTypeSO.tracerTypeSO == null) return;

        TracerProjectile tracerInstance = Instantiate(weaponTypeSO.tracerTypeSO.tracerProjectile);
        tracerInstance.Init(muzzle.position, shot.EndPoint, weaponTypeSO.tracerTypeSO);
    }

    private void ShowMuzzleFlash(ShotResult shot)
    {
        if (weaponTypeSO == null || weaponTypeSO.muzzleFlashPrefab == null) return;

        // plomien idzie za lufa, bo reka podskakuje
        Vector3 direction = shot.EndPoint - muzzle.position;
        Quaternion rotation = direction.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(direction) : muzzle.rotation;
        MuzzleFlash flash = Instantiate(weaponTypeSO.muzzleFlashPrefab, muzzle.position, rotation);
        flash.transform.SetParent(muzzle, true);
    }

    public void DestroySelf()
    {
        Destroy(this.gameObject);
    }
}
