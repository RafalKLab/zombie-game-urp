using UnityEngine;

/// <summary>
/// Przewrocony ciosem albo kopniakiem: pada na plecy, chwile lezy i wstaje tak samo jak spiacy.
/// Lezacego zabija jeden cios wrecz.
/// </summary>
public partial class ZombieAi
{
    // z tej pozy (na plecach, glowa do tylu) wstaje po upadku
    private const int KnockdownPose = 0;
    private const float FallTime = 0.85f;
    // w pierwszej chwili upadku cios jeszcze nie dobija
    private const float StillFalling = 0.45f;
    private const float LieTimeMin = 1.8f;
    private const float LieTimeMax = 3f;

    // nad lezacym mozna stanac
    private const float LyingRadius = 0.15f;

    private float standingRadius;
    private float knockdownClock;
    private float knockdownTime;

    private bool IsKnockedDown => activeState == State.KnockedDown;

    /// <summary>Wolac po TakeMeleeHit. Martwego i lezacego nie rusza.</summary>
    public void KnockDown(Transform attacker)
    {
        if (health.IsDead || IsDown || heldForStealth) return;

        CancelAttack();
        staggerTimer = 0f;
        parried = false;
        wokenBy = attacker;
        if (attacker != null)
        {
            heardPosition = attacker.position;
            // upadek jest na plecy, wiec musi stac twarza do bijacego
            Vector3 toAttacker = attacker.position - transform.position;
            toAttacker.y = 0f;
            if (toAttacker.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(toAttacker);
        }
        heardLoud = true;
        sleepPose = KnockdownPose;
        knockdownClock = 0f;
        knockdownTime = FallTime + Random.Range(LieTimeMin, LieTimeMax);
        activeState = State.KnockedDown;
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = true;
        }
        standingRadius = agent.radius;
        agent.radius = LyingRadius;
        zombieAnimatorFacade.PlayKnockdown();
    }

    /// <summary>Zabity mocnym kopniakiem w glowe: zatacza sie i pada na twarz.</summary>
    public void FallKnockedOut()
    {
        if (health.IsDead && !diedLying) knockedOut = true;
    }

    private bool knockedOut;

    private void HandleKnockedDownState()
    {
        float before = knockdownClock;
        knockdownClock += Time.deltaTime;
        agent.velocity = Vector3.zero;
        if (before < FallTime && knockdownClock >= FallTime) zombieAnimatorFacade.PlaySleep(KnockdownPose, 0.35f);
        if (knockdownClock < knockdownTime) return;

        agent.radius = standingRadius;
        StartWakingUp();
    }
}
