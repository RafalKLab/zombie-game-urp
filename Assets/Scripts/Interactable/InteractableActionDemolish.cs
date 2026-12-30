using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class InteractableActionDemolish : MonoBehaviour, IInteractableActionTwoStep, ISceneState
{
    [SerializeField] private int priority = 0;
    [SerializeField] private string executePrompt = "Demolish";
    [SerializeField] private int interactionsToDemolish = 4;
    [SerializeField] private ItemDefinitionSO rewardItem;
    [SerializeField] private int rewardAmount = 1;

    [Header("Locked doors")]
    [Tooltip("Puste = wystarczy dowolna bron biala. Ustawione = tylko ta, a bez niej widac napis Locked Prompt.")]
    [SerializeField] private WeaponItemSO requiredWeapon;
    [SerializeField] private string lockedPrompt = "Locked - equip an axe";
    [Tooltip("Z ilu metrow zombie slysza kazdy cios. 0 = nie slysza.")]
    [SerializeField, Min(0f)] private float noiseRadius = 0f;

    [Header("Cooldown")]
    [SerializeField] private float interactionCooldown = 0.5f;

    [Header("Audio")]
    [SerializeField] private AudioClip interactionSound;
    [SerializeField] private AudioClip interactionSoundFinal;

    [Tooltip("Ile ciszy z poczatku pliku pominac, zeby dzwiek byl rowno z ciosem.")]
    [SerializeField] private float skipSoundStart = 0.1f;
    [SerializeField] private float skipFinalSoundStart = 0.15f;

    [Header("Hit effect")]
    [SerializeField] private int chipsPerHit = 5;
    [SerializeField] private float shakeTime = 0.2f;
    [SerializeField] private float shakeAngle = 5f;
    [Tooltip("O tyle stopni mebel przekrzywia sie po kazdym ciosie.")]
    [SerializeField] private float leanPerHit = 1.5f;

    [SerializeField] private float depletedDelay = 0.5f;
    private bool isDepleting = false;

    private AudioSource audioSource;
    private int currentDemolishProgress = 0;
    private bool isDepleted = false;

    // cooldown state
    private float nextAllowedTime = 0f;

    public int Priority => priority;
    public ItemDefinitionSO RewardItem => rewardItem;
    public int RewardAmount => rewardAmount;
    public bool IsDepleted => isDepleted;
    /// <summary>Od ostatniego ciosu, takze gdy dzwiek jeszcze gra.</summary>
    public bool IsBroken => isDepleted || isDepleting;
    bool ISceneState.IsGone => IsBroken;

    /// <summary>W chwili ostatniego ciosu.</summary>
    public event Action OnBroken;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public string SaveState() => currentDemolishProgress > 0 ? currentDemolishProgress.ToString() : null;

    public void LoadState(string state)
    {
        // co najmniej jeden cios musi zostac, takze gdy mebel zrobil sie slabszy
        if (int.TryParse(state, out int progress)) currentDemolishProgress = Mathf.Clamp(progress, 0, interactionsToDemolish - 1);
    }

    public bool CanExecute(Interactor interactor)
    {
        if (Time.time < nextAllowedTime) return false;
        // zamkniete drzwi pokazuja podpowiedz takze temu, kto nie ma czym ich rozbic
        if (requiredWeapon == null && !CanDemolish(interactor)) return false;

        if (isDepleted) return false;
        if (isDepleting) return false;

        return true;
    }

    /// <summary>Czy postac trzyma albo nosi zalozona bron, ktora to rozbije.</summary>
    public bool CanDemolish(Interactor interactor)
    {
        CharacterCore character = interactor.Character;
        return character.HasMeleeWeapon() && (requiredWeapon == null || character.GetMeleeWeaponItemSO() == requiredWeapon);
    }

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor) || !CanDemolish(interactor)) return false;

        // start cooldown immediately when execute begins
        nextAllowedTime = Time.time + interactionCooldown;

        FaceTargetInstant(interactor.transform, transform);

        interactor.SetPendingInteractableActionTwoStep(this);
        interactor.Character.PlayMeleeAttackAnimation();

        return true;
    }

    public bool FinalizeExecute(Interactor interactor)
    {
        if (isDepleted || isDepleting) return false;

        currentDemolishProgress++;
        Noise.Make(transform.position, noiseRadius, interactor.transform);

        if (currentDemolishProgress < interactionsToDemolish)
        {
            PlaySound(interactionSound, skipSoundStart);
            BreakIntoPieces.Chips(gameObject, interactor.transform.position, chipsPerHit);
            StartCoroutine(Shake());
            return true;
        }

        // FINAL HIT
        // mebel rozpada sie od razu, a obiekt zostaje niewidoczny tylko do konca dzwieku
        PlaySound(interactionSoundFinal, skipFinalSoundStart);
        isDepleting = true;
        StopAllCoroutines();
        BreakIntoPieces.Break(gameObject, interactor.transform.position);
        HideObject();
        interactor.ClearCurrentInteractable();
        OnBroken?.Invoke();

        if (rewardItem != null && rewardAmount > 0)
        {
            int remaining = interactor.Character.inventory.TryAddReturnRemaining(rewardItem, rewardAmount);

            ItemNotifications.Notify(interactor.Character, rewardItem, rewardAmount - remaining);

            // pelny ekwipunek: reszta lezy na ziemi, zamiast przepasc
            if (remaining > 0 && ItemDropHandler.Instance != null)
            {
                ItemDropHandler.Instance.SpawnStack(new ItemStack(rewardItem, remaining), interactor.transform.position);
                ItemNotifications.Notify(interactor.Character, rewardItem, remaining, ItemNotificationType.DroppedNoSpace);
            }
        }

        StartCoroutine(MarkDepletedAfterDelay());

        return true;
    }

    public string GetExecutePrompt(Interactor interactor)
    {
        return CanDemolish(interactor) ? executePrompt : lockedPrompt;
    }

    private void FaceTargetInstant(Transform actor, Transform target)
    {
        Vector3 dir = target.position - actor.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        actor.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }

    private void HideObject()
    {
        foreach (Renderer part in GetComponentsInChildren<Renderer>()) part.enabled = false;
        foreach (Collider part in GetComponentsInChildren<Collider>()) part.enabled = false;
        foreach (NavMeshObstacle part in GetComponentsInChildren<NavMeshObstacle>()) part.enabled = false;
    }

    private IEnumerator Shake()
    {
        // trzesie sie sam model, a kolizja stoi w miejscu
        var parts = new List<Transform>();
        foreach (Transform child in transform)
        {
            if (child.GetComponentInChildren<Renderer>() != null) parts.Add(child);
        }

        var rest = new List<Quaternion>();
        Quaternion lean = Quaternion.Euler(UnityEngine.Random.Range(-leanPerHit, leanPerHit), 0f, UnityEngine.Random.Range(-leanPerHit, leanPerHit));
        foreach (Transform part in parts) rest.Add(lean * part.localRotation);

        for (float time = 0f; time < shakeTime; time += Time.deltaTime)
        {
            float angle = Mathf.Sin(time * 60f) * shakeAngle * (1f - time / shakeTime);
            for (int i = 0; i < parts.Count; i++)
                parts[i].localRotation = Quaternion.Euler(angle, 0f, angle * 0.6f) * rest[i];
            yield return null;
        }

        for (int i = 0; i < parts.Count; i++) parts[i].localRotation = rest[i];
    }

    private void PlaySound(AudioClip audioClip, float skipStart)
    {
        if (audioSource == null) return;
        if (audioClip == null) return;

        audioSource.clip = audioClip;
        audioSource.time = Mathf.Clamp(skipStart, 0f, audioClip.length * 0.5f);
        audioSource.Play();
    }
    private System.Collections.IEnumerator MarkDepletedAfterDelay()
    {
        float delay = depletedDelay;

        if (interactionSoundFinal != null)
            delay = Mathf.Max(delay, interactionSoundFinal.length);

        yield return new WaitForSeconds(delay);

        isDepleting = false;
        isDepleted = true;
    }
}