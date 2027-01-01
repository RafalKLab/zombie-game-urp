using System;
using UnityEngine;
using UnityEngine.AI;

/// <summary>Czesc CharacterCore dla ludzi, ktorzy walcza sami (CharacterFighter).</summary>
public partial class CharacterCore
{
    private const float FleeAcceleration = 30f;
    private bool slipsThroughCrowd;
    private ObstacleAvoidanceType normalAvoidance;
    private float normalAcceleration;

    private const float FriendRadius = 0.35f;
    private static readonly RaycastHit[] friendHits = new RaycastHit[32];

    /// <summary>Cialem kieruje CharacterFighter, wiec stara automatyczna walka stoi.</summary>
    public bool IsFighting { get; private set; }

    public void SetFighting(bool fighting)
    {
        if (IsFighting == fighting) return;

        IsFighting = fighting;
        if (!fighting) SlipThroughCrowd(false);
        // znika razem ze scena
        if (isDead || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        ClearAttackTarget();
        ResetPath();
        // gracz mogl wlasnie przejac cialo
        agent.updateRotation = !fighting && !IsDirectControl;
        characterMoveHandler.ApplyMoveMode();
    }

    /// <summary>Biegnie po trasie z wlasna predkoscia.</summary>
    public void FightRun(Vector3 point, float speed)
    {
        if (isDead || !agent.isOnNavMesh) return;

        agent.isStopped = false;
        agent.speed = speed;
        agent.SetDestination(point);
    }

    /// <summary>Uciekajacy przeciska sie miedzy zombie, zamiast stanac, gdy zastapia mu droge.</summary>
    public void SlipThroughCrowd(bool slips)
    {
        if (slipsThroughCrowd == slips) return;

        if (slips)
        {
            normalAvoidance = agent.obstacleAvoidanceType;
            normalAcceleration = agent.acceleration;
        }
        slipsThroughCrowd = slips;
        if (!agent.isActiveAndEnabled) return;
        agent.obstacleAvoidanceType = slips ? ObstacleAvoidanceType.NoObstacleAvoidance : normalAvoidance;
        agent.acceleration = slips ? FleeAcceleration : normalAcceleration;
    }

    public Vector3 Velocity => agent.velocity;

    /// <summary>Zalozona bron znika (scena testowa rozdaje inna).</summary>
    public void RemoveEquipped(bool melee) => TakeEquipped(melee);

    /// <summary>Czy ma z czego strzelac: naboje w magazynku albo w plecaku.</summary>
    public bool HasAmmo
    {
        get
        {
            if (!HasWeapon()) return false;
            CharacterWeaponHandler.AmmoInfo ammo = characterWeaponHandler.GetAmmoInfo();
            return ammo.CurrentAmmo > 0 || ammo.TotalAmmo > 0;
        }
    }

    public bool CanSee(AiTarget enemy) => HasLineOfSightToTarget(enemy);

    /// <summary>Czy na linii strzalu stoi ktos swoj.</summary>
    public bool IsFriendInLine(AiTarget enemy)
    {
        Vector3 from = eyesPoint.position;
        Vector3 to = enemy.GetAimPoint().position - from;
        // kula leci dalej niz do celu
        int count = Physics.SphereCastNonAlloc(from, FriendRadius, to.normalized, friendHits, to.magnitude + 6f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            CharacterCore person = friendHits[i].collider.GetComponentInParent<CharacterCore>();
            if (person != null && person != this && !person.isDead) return true;
        }
        return false;
    }

    /// <summary>Strzal bez czekania, az tlum przestanie popychac. Zwraca true, gdy padl.</summary>
    public bool FightShoot(AiTarget enemy)
    {
        if (isDead || !characterWeaponHandler.WeaponIsReadyToShoot()) return false;
        if (characterWeaponHandler.GetMagazineAmmo() <= 0)
        {
            characterWeaponHandler.TryStartReload();
            return false;
        }

        ShootToTarget(enemy.GetAimPoint().position);
        characterWeaponHandler.UpdateAfterShot();
        return true;
    }
}
