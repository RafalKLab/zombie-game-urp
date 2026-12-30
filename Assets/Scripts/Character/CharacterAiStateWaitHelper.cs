using UnityEngine;

/// <summary>Ktos go zaczepil: stoi w miejscu, odwraca sie do niego i patrzy mu w twarz.</summary>
public class CharacterAiStateWaitHelper
{
    private const float TurnSpeed = 300f;
    // drobnego kroku w bok wystarczy pilnowac glowa
    private const float TurnFrom = 30f;
    private const float TurnTo = 2f;
    private const float FaceHeight = 1.6f;
    private const float MaxPitch = 30f;
    private const float LookWeight = 0.85f;

    private const float ThreatDistance = 6f;
    private const float ThreatCheckInterval = 0.5f;

    private readonly CharacterCore core;
    private readonly CharacterAnimatorFacade animatorFacade;
    private readonly Health health;

    private CharacterCore partner;
    private Transform partnerHead;
    private bool turning;
    private float damageTaken;
    private float nextThreatCheck;
    private bool threatened;

    public CharacterAiStateWaitHelper(CharacterCore core)
    {
        this.core = core;
        animatorFacade = core.GetComponent<CharacterAnimatorFacade>();
        health = core.GetComponent<Health>();
    }

    public void Enter(CharacterCore newPartner)
    {
        partner = newPartner;
        partnerHead = partner.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
        damageTaken = health.DamageTaken;
        turning = true;
        core.ResetPath();
    }

    public void Exit()
    {
        partner = null;
        animatorFacade.SetHeadLook(Vector2.zero, 0f);
    }

    /// <summary>False, gdy nie moze dluzej czekac: dostal cios, zombie jest blisko albo nie ma juz na kogo.</summary>
    public bool Tick()
    {
        if (partner == null || health.DamageTaken > damageTaken || IsThreatened()) return false;
        // siedzial albo kleczal, wiec najpierw wstaje
        if (core.IsOccupied) return true;
        if (core.IsMeleeInHand && !core.IsMeleeChanging) core.HideMelee();

        Transform body = core.transform;
        Vector3 to = partner.transform.position - body.position;
        to.y = 0f;
        if (to.sqrMagnitude > 0.01f)
        {
            Quaternion facing = Quaternion.LookRotation(to);
            float angle = Quaternion.Angle(body.rotation, facing);
            if (angle > TurnFrom) turning = true;
            else if (angle < TurnTo) turning = false;
            if (turning) body.rotation = Quaternion.RotateTowards(body.rotation, facing, TurnSpeed * Time.deltaTime);
        }

        LookAtPartner(body);
        return true;
    }

    private void LookAtPartner(Transform body)
    {
        Vector3 head = partnerHead != null ? partnerHead.position : partner.transform.position + Vector3.up * FaceHeight;
        Vector3 to = Quaternion.Inverse(body.rotation) * (head - body.position - Vector3.up * FaceHeight);
        float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
        float pitch = -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg;
        animatorFacade.SetHeadLook(new Vector2(Mathf.Clamp(pitch, -MaxPitch, MaxPitch), Mathf.Clamp(yaw, -60f, 60f)), LookWeight);
    }

    /// <summary>Przy zombie obok nikt nie stoi i nie rozmawia. Do domu zombie nie wejda.</summary>
    public bool IsThreatened()
    {
        if (Time.time < nextThreatCheck) return threatened;
        nextThreatCheck = Time.time + ThreatCheckInterval;

        threatened = false;
        if (HouseArea.IsInside(core.StandingPosition)) return false;

        foreach (ZombieAi zombie in Object.FindObjectsByType<ZombieAi>(FindObjectsSortMode.None))
        {
            if (Vector3.Distance(zombie.transform.position, core.transform.position) > ThreatDistance || zombie.GetComponent<Health>().IsDead) continue;
            threatened = true;
            break;
        }
        return threatened;
    }
}
