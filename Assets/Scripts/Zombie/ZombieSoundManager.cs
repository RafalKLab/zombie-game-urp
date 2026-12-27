using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Odglosy zombie. Jak daleko je slychac: Audio Source na prefabie, Max Distance.</summary>
public class ZombieSoundManager : MonoBehaviour
{
    [SerializeField] private List<AudioClip> basicSounds;
    [SerializeField] private AudioSource audioSource;

    [Tooltip("Przerwa miedzy odglosami, gdy zombie sie wloczy (od, do), w sekundach.")]
    [SerializeField] private Vector2 calmPause = new Vector2(4f, 11f);
    [Tooltip("Przerwa, gdy zombie goni.")]
    [SerializeField] private Vector2 chasePause = new Vector2(0.5f, 2f);
    [SerializeField, Range(0f, 1f)] private float calmVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float chaseVolume = 0.8f;

    private bool soundsEnabled = true;
    private bool chasing;
    private float nextSoundTime;
    private Coroutine soundRoutine;

    public void EnableSounds()
    {
        soundsEnabled = true;
        // kazdy zaczyna w innym momencie, zeby nie jeczaly chorem
        nextSoundTime = Time.time + Random.Range(0f, calmPause.y);

        if (soundRoutine == null)
            soundRoutine = StartCoroutine(PlaySequenceLoop());
    }

    public void DisableSounds()
    {
        soundsEnabled = false;

        if (soundRoutine != null)
        {
            StopCoroutine(soundRoutine);
            soundRoutine = null;
        }

        audioSource.Stop();
    }

    /// <summary>Zobaczyl kogos: od razu warczy, a potem czesciej i glosniej.</summary>
    public void SetChasing(bool value)
    {
        if (chasing == value) return;

        chasing = value;
        if (chasing) nextSoundTime = Time.time + Random.Range(0f, 0.3f);
    }

    /// <summary>Warkniecie przy ataku, ostrzega gracza.</summary>
    public void PlayAttack()
    {
        if (soundsEnabled && !audioSource.isPlaying) Play(chaseVolume, Random.Range(1.1f, 1.3f));
    }

    private IEnumerator PlaySequenceLoop()
    {
        while (soundsEnabled)
        {
            if (!audioSource.isPlaying && Time.time >= nextSoundTime)
                Play(chasing ? chaseVolume : calmVolume, Random.Range(0.92f, 1.08f));

            yield return null;
        }
    }

    private void Play(float volume, float pitch)
    {
        if (basicSounds == null || basicSounds.Count == 0) return;

        AudioClip clip = basicSounds[Random.Range(0, basicSounds.Count)];
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.Play();

        Vector2 pause = chasing ? chasePause : calmPause;
        nextSoundTime = Time.time + clip.length / pitch + Random.Range(pause.x, pause.y);
    }
}
