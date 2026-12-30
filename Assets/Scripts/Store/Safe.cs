using System;
using UnityEngine;

/// <summary>Sejf na kod. Po kilku blednych probach wyje alarm i schodza sie zombie.</summary>
[RequireComponent(typeof(SafeCode))]
public class Safe : MonoBehaviour, IInteractableAction, ISceneState
{
    public enum TryResult { Opened, Wrong, Alarm }

    [SerializeField] private int priority = 0;
    [SerializeField] private string executePrompt = "Safe";
    [SerializeField] private SafeKeypadUI keypadUI;

    [Header("Door")]
    [SerializeField] private Transform door;
    [SerializeField] private float openAngle = 90f;
    [SerializeField, Min(1f)] private float openSpeed = 130f;
    [Tooltip("Rzeczy w srodku. Mozna je zabrac dopiero po otwarciu.")]
    [SerializeField] private Transform contents;

    [Header("Alarm")]
    [SerializeField, Min(1)] private int triesBeforeAlarm = 3;
    [SerializeField, Min(0f)] private float alarmTime = 12f;
    [Tooltip("Z ilu metrow zombie slysza alarm.")]
    [SerializeField, Min(0f)] private float alarmRadius = 40f;
    [SerializeField, Min(0.1f)] private float alarmNoiseInterval = 2f;

    [Header("Sound")]
    [SerializeField] private AudioSource alarmSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField, Range(0f, 1f)] private float openVolume = 0.8f;

    private SafeCode code;
    private Quaternion closedRotation;
    private bool isOpen;
    private int wrongTries;
    private float alarmLeft;
    private float noiseIn;

    public int Priority => priority;
    public bool IsDepleted => isOpen;
    public bool IsOpen => isOpen;
    public bool IsAlarmOn => alarmLeft > 0f;
    public int TriesLeft => triesBeforeAlarm - wrongTries;
    bool ISceneState.IsGone => false;

    [Serializable]
    private struct SavedState
    {
        public bool isOpen;
        public int wrongTries;
    }

    private void Awake()
    {
        code = GetComponent<SafeCode>();
        closedRotation = door.localRotation;
        SetContentsReachable(false);
    }

    private void Update()
    {
        if (isOpen) door.localRotation = Quaternion.RotateTowards(door.localRotation, OpenRotation, openSpeed * Time.deltaTime);
        if (IsAlarmOn) UpdateAlarm();
    }

    public bool CanExecute(Interactor interactor) => !isOpen && keypadUI != null;

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor)) return false;

        keypadUI.Show(this, interactor);
        return true;
    }

    public string GetExecutePrompt(Interactor interactor) => executePrompt;

    public TryResult TryCode(string digits)
    {
        if (digits == code.Code)
        {
            Open();
            return TryResult.Opened;
        }

        wrongTries++;
        if (wrongTries < triesBeforeAlarm) return TryResult.Wrong;

        wrongTries = 0;
        alarmLeft = alarmTime;
        noiseIn = 0f;
        alarmSource.Play();
        return TryResult.Alarm;
    }

    public string SaveState() => JsonUtility.ToJson(new SavedState { isOpen = isOpen, wrongTries = wrongTries });

    public void LoadState(string state)
    {
        SavedState saved = JsonUtility.FromJson<SavedState>(state);
        wrongTries = saved.wrongTries;
        if (!saved.isOpen) return;

        isOpen = true;
        door.localRotation = OpenRotation;
        SetContentsReachable(true);
    }

    private Quaternion OpenRotation => closedRotation * Quaternion.Euler(0f, openAngle, 0f);

    private void Open()
    {
        isOpen = true;
        SetContentsReachable(true);
        if (openSound != null) AudioSource.PlayClipAtPoint(openSound, door.position, openVolume);
    }

    private void SetContentsReachable(bool reachable)
    {
        foreach (Collider item in contents.GetComponentsInChildren<Collider>(true)) item.enabled = reachable;
    }

    private void UpdateAlarm()
    {
        alarmLeft -= Time.deltaTime;
        if (alarmLeft <= 0f)
        {
            alarmSource.Stop();
            return;
        }

        noiseIn -= Time.deltaTime;
        if (noiseIn > 0f) return;

        noiseIn = alarmNoiseInterval;
        Noise.Make(transform.position, alarmRadius, transform);
    }
}
