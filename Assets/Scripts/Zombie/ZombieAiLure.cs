using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Zombie zwabiony ciaglym dzwiekiem (SoundLure, np. klakson auta): biegnie do niego, staje dookola i bije,
/// dopoki gra. Ludzi zauwaza wtedy dopiero z kilku metrow.
/// </summary>
public partial class ZombieAi
{
    private const float LuredSightRadius = 4f;
    private const float LuredRepathTime = 1f;
    private const float LuredArrive = 0.45f;

    private SoundLure lure;
    private Vector3 lureSpot;
    private bool isAtLure;
    private float lureTimer;
    private float leaveLureIn;
    private ZombieAttack lureAttack;
    private float lureAttackClock;
    private int lureNextHit;

    private void StartLure(SoundLure newLure)
    {
        lure = newLure;
        lureSpot = lure.TakeSpot(this, transform.position, agent.areaMask);
        isAtLure = false;
        lureAttack = null;
        // kazdy rusza i odchodzi w innym momencie
        lureTimer = Random.Range(0.1f, 0.9f);
        leaveLureIn = Random.Range(0.5f, 3f);
        isIdling = false;
        // dojscie na koniec starego spaceru to nie dojscie do auta
        agent.ResetPath();
        reactAt = -1f;
        activeState = State.Lured;
    }

    private void LeaveLure()
    {
        if (lure != null) lure.LeaveSpot(this);
        lure = null;
        lureAttack = null;
    }

    private void HandleLuredState()
    {
        if (TrySpotTarget(LuredSightRadius))
        {
            if (lureAttack != null) zombieAnimatorFacade.EndHit();
            return;
        }

        if (lureAttack != null)
        {
            UpdateLureAttack();
            return;
        }

        if (lure == null || !lure.IsActive)
        {
            leaveLureIn -= Time.deltaTime;
            if (leaveLureIn <= 0f) SetStateWander();
            return;
        }

        lureTimer -= Time.deltaTime;
        if (isAtLure) AttackLure();
        else WalkToLure();
    }

    private void WalkToLure()
    {
        if (lureTimer <= 0f)
        {
            lureTimer = LuredRepathTime;
            agent.isStopped = false;
            agent.speed = enemyTypeSO.investigateRunSpeed;
            agent.SetDestination(lureSpot);
            return;
        }

        // zamkniete drzwi: sciezka konczy sie przy nich i tam zaczyna walic
        if (agent.pathPending || !agent.hasPath || agent.remainingDistance > LuredArrive) return;

        isAtLure = true;
        lureTimer = Random.Range(0f, 0.6f);
        agent.ResetPath();
        agent.isStopped = true;
    }

    private void AttackLure()
    {
        Vector3 toLure = lure.GetNearestPoint(transform.position) - transform.position;
        toLure.y = 0f;
        if (toLure.sqrMagnitude > 0.01f)
        {
            Quaternion facing = Quaternion.LookRotation(toLure);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, AttackTurnSpeed * Time.deltaTime);
            if (Quaternion.Angle(transform.rotation, facing) > 15f) return;
        }

        if (lureTimer > 0f || !HasNewAttacks) return;

        lureAttack = enemyTypeSO.attacks[Random.Range(0, enemyTypeSO.attacks.Length)];
        lureAttackClock = lureAttack.startTime;
        lureNextHit = 0;
        zombieAnimatorFacade.PlayAttackState(lureAttack);
        if (zombieSoundManager != null) zombieSoundManager.PlayAttack();
    }

    private void UpdateLureAttack()
    {
        lureAttackClock += Time.deltaTime * lureAttack.speed;

        if (lureNextHit < lureAttack.hitTimes.Length && lureAttackClock >= lureAttack.hitTimes[lureNextHit])
        {
            lureNextHit++;
            if (lure != null) lure.TakeHit(transform.position);
        }

        if (lureAttackClock < lureAttack.endTime) return;

        lureAttack = null;
        lureTimer = Random.Range(0.2f, 1.2f);
        zombieAnimatorFacade.EndHit();
    }
}
