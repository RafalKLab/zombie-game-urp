using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ZombieAnimatorFacade : MonoBehaviour
{
    public event Action AttackHit;
    public event Action AttackEnd;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    [Header("Animator Params")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string attackParam = "Attack";
    [SerializeField] private string deathParam = "Death";
    [SerializeField] private float speedDampTime = 0.15f;

    private int speedHash;
    private int attackHash;
    private int deathHash;

    private const string MoveState = "Idle Walk Run Blend";
    private const string HitState = "Hit Reaction";
    private const string DeathBackState = "Death Back";
    // wycinek klipu Hit_reaction: od odchylenia do odzyskania rownowagi
    private const float HitClipStart = 0.27f;
    private const float HitClipPart = 0.9f;
    private const float DeathBackStart = 1.3f;
    private const string DeathFrontState = "Death Front";
    private static readonly int hitSpeedHash = Animator.StringToHash("HitSpeed");
    private static readonly int attackSpeedHash = Animator.StringToHash("AttackSpeed");
    private static readonly int moveRateHash = Animator.StringToHash("MoveRate");
    private const float WalkClipSpeed = 0.8f;
    private const float RunClipSpeed = 4.7f;
    private Coroutine freezeRoutine;

    // trzy sposoby wstawania: stan "Sleep N" to pierwsza klatka, "Stand Up N" caly ruch
    private const string SleepState = "Sleep ";
    private const string StandUpState = "Stand Up ";
    // dlugosc klipu i chwila, od ktorej juz stoi na nogach, w sekundach
    private static readonly float[] standUpLength = { 3.1f, 5.8f, 6f };
    private static readonly float[] standUpDown = { 1.9f, 2.4f, 2.4f };
    private const float StandUpSpeed = 1.3f;

    private void Awake()
    {
        if (!animator) animator = GetComponent<Animator>();
        if (!agent) agent = GetComponent<NavMeshAgent>();

        speedHash = Animator.StringToHash(speedParam);
        attackHash = Animator.StringToHash(attackParam);
        deathHash = Animator.StringToHash(deathParam);
    }

    private void Update()
    {
        if (!animator || !agent) return;

        float worldSpeed = agent.velocity.magnitude;
        animator.SetFloat(speedHash, worldSpeed, speedDampTime, Time.deltaTime);
        // klip biegu pasuje do pogoni; w wolniejszym biegu nogi tez musza zwolnic, inaczej sie slizgaja
        float moveRate = worldSpeed > WalkClipSpeed ? Mathf.Clamp(worldSpeed / RunClipSpeed, 0.5f, 1.15f) : 1f;
        animator.SetFloat(moveRateHash, moveRate, speedDampTime, Time.deltaTime);
    }

    public void PlayAttack()
    {
        if (!animator) return;

        animator.SetTrigger(attackHash);
    }
    public void AnimEvent_AttackHit()
    {
        AttackHit?.Invoke();
    }

    public void AnimEvent_AttackEnd()
    {
        AttackEnd?.Invoke();
    }
    /// <summary>Zatoczenie po ciosie, od momentu, w ktorym cialo juz sie odchyla.</summary>
    public void PlayHit(float seconds)
    {
        if (!animator) return;

        animator.ResetTrigger(attackHash);
        animator.SetFloat(hitSpeedHash, HitClipPart / Mathf.Max(0.1f, seconds));
        animator.CrossFadeInFixedTime(HitState, 0.06f, 0, HitClipStart);
    }

    public void PlayAttackState(ZombieAttack attack)
    {
        if (!animator) return;

        animator.SetFloat(attackSpeedHash, attack.speed);
        animator.CrossFadeInFixedTime(attack.animatorState, 0.1f, 0, attack.startTime);
    }

    public void EndHit()
    {
        if (animator) animator.CrossFadeInFixedTime(MoveState, 0.2f, 0);
    }

    /// <summary>Upadek na plecy po mocnym ciosie, bez dlugiego zataczania sie.</summary>
    public void PlayDeathBackwards()
    {
        if (animator) animator.CrossFadeInFixedTime(DeathBackState, 0.12f, 0, DeathBackStart);
    }

    /// <summary>Upadek na twarz: ciche zabojstwo albo strzal w plecy.</summary>
    public void PlayDeathForward(float startTime)
    {
        if (animator) animator.CrossFadeInFixedTime(DeathFrontState, 0.12f, 0, startTime);
    }

    /// <summary>Krotkie zatrzymanie animacji przy trafieniu.</summary>
    public void Freeze(float seconds)
    {
        if (!animator || seconds <= 0f) return;

        if (freezeRoutine != null) StopCoroutine(freezeRoutine);
        freezeRoutine = StartCoroutine(FreezeRoutine(seconds));
    }

    private IEnumerator FreezeRoutine(float seconds)
    {
        animator.speed = 0.02f;
        yield return new WaitForSeconds(seconds);
        animator.speed = 1f;
        freezeRoutine = null;
    }

    public float GetStandUpTime(int pose) => (standUpLength[pose] - 0.25f) / StandUpSpeed;
    public float GetDownTime(int pose) => standUpDown[pose] / StandUpSpeed;

    /// <summary>Lezy nieruchomo. Takze gdy zginal, zanim wstal.</summary>
    public void PlaySleep(int pose, float blend)
    {
        if (animator) animator.CrossFadeInFixedTime(SleepState + (pose + 1), blend, 0, 0f);
    }

    public void PlayStandUp(int pose)
    {
        if (animator) animator.CrossFadeInFixedTime(StandUpState + (pose + 1), 0.05f, 0, 0f);
    }

    public void PlayDeath()
    {
        if (!animator) return;

        animator.SetTrigger(deathHash);
    }
}
