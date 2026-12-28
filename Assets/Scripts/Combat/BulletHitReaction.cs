using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Trafienie pociskiem: krew w miejscu trafienia i szarpniecie tej czesci ciala, w ktora wszedl pocisk.
/// Obrot dokladany jest do gotowej animacji, wiec dziala w kazdej pozie.
/// </summary>
public class BulletHitReaction : MonoBehaviour
{
    [Tooltip("Krew i dzwieki, moga byc te same co w broni bialej.")]
    [SerializeField] private MeleeEffectsSO effects;
    [Tooltip("O ile stopni szarpie trafiona czescia zwykly pocisk (30 obrazen).")]
    [SerializeField, Min(0f)] private float flinchAngle = 20f;
    [SerializeField, Min(0.01f)] private float riseTime = 0.05f;
    [SerializeField, Min(0.01f)] private float fadeTime = 0.35f;
    [Tooltip("Ile z tego ruchu przejmuje tulow, gdy pocisk trafi w glowe, reke albo noge.")]
    [SerializeField, Range(0f, 1f)] private float bodyShare = 0.5f;

    private const float NormalDamage = 30f;
    private const int MaxKicks = 12;

    private struct Kick
    {
        public Transform bone;
        public Vector3 axis;
        public float angle;
        public float age;
    }

    private readonly List<Kick> kicks = new List<Kick>();
    private Animator animator;
    private ZombieAi zombie;
    private Transform torso;
    private Transform hips;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        zombie = GetComponent<ZombieAi>();
        if (animator == null || !animator.isHuman) return;

        hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        torso = animator.GetBoneTransform(HumanBodyBones.Chest);
        if (torso == null) torso = animator.GetBoneTransform(HumanBodyBones.Spine);
    }

    /// <summary>Wolac po TakeDamage. Delay to czas lotu pocisku, taki sam jak przy obrazeniach.</summary>
    public void React(Collider part, Vector3 point, Vector3 direction, float damage, float delay, Transform shooter)
    {
        if (!isActiveAndEnabled) return;

        // cel moze sie ruszyc, zanim doleci pocisk
        Vector3 localPoint = part.transform.InverseTransformPoint(point);
        if (delay > 0f) StartCoroutine(ReactLater(part, localPoint, direction, damage, delay, shooter));
        else Apply(part, localPoint, direction, damage, shooter);
    }

    private IEnumerator ReactLater(Collider part, Vector3 localPoint, Vector3 direction, float damage, float delay, Transform shooter)
    {
        yield return new WaitForSeconds(delay);
        if (part != null) Apply(part, localPoint, direction, damage, shooter);
    }

    private void Apply(Collider part, Vector3 localPoint, Vector3 direction, float damage, Transform shooter)
    {
        Vector3 point = part.transform.TransformPoint(localPoint);
        float force = Mathf.Clamp(Mathf.Sqrt(damage / NormalDamage), 0.6f, 1.8f);

        if (effects != null) effects.PlayBulletHit(point, direction, force);

        bool leg = false;
        if (torso != null)
        {
            Transform limb = LimbOf(part);
            leg = limb != null && IsLeg(limb);
            if (limb != null) AddKick(limb, point, direction, flinchAngle * force);
            AddKick(torso, point, direction, flinchAngle * force * (limb != null ? bodyShare : 1f));
        }

        if (zombie != null) zombie.TakeBulletHit(direction, damage, leg, shooter);
    }

    /// <summary>Kosc trafionej reki, nogi albo glowy. Null = tulow.</summary>
    private Transform LimbOf(Collider part)
    {
        Transform bone = part.transform.parent;
        if (bone == null || bone == hips || bone == torso) return null;
        if (!bone.IsChildOf(hips) || torso.IsChildOf(bone)) return null;
        return bone;
    }

    private bool IsLeg(Transform bone)
    {
        return bone.IsChildOf(animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg))
            || bone.IsChildOf(animator.GetBoneTransform(HumanBodyBones.RightUpperLeg));
    }

    private void AddKick(Transform bone, Vector3 point, Vector3 direction, float angle)
    {
        // os, wokol ktorej trafione miejsce ucieka w strone lotu pocisku
        Vector3 axis = Vector3.Cross(point - bone.position, direction);
        if (axis.sqrMagnitude < 0.0004f) axis = Vector3.Cross(Vector3.up, direction);
        if (axis.sqrMagnitude < 0.0001f) return;

        if (kicks.Count >= MaxKicks) kicks.RemoveAt(0);
        kicks.Add(new Kick { bone = bone, axis = axis.normalized, angle = angle });
    }

    // po animacji
    private void LateUpdate()
    {
        for (int i = kicks.Count - 1; i >= 0; i--)
        {
            Kick kick = kicks[i];
            kick.age += Time.deltaTime;
            if (kick.age >= riseTime + fadeTime || kick.bone == null)
            {
                kicks.RemoveAt(i);
                continue;
            }

            float strength = kick.age < riseTime
                ? kick.age / riseTime
                : 1f - Mathf.SmoothStep(0f, 1f, (kick.age - riseTime) / fadeTime);
            kick.bone.rotation = Quaternion.AngleAxis(kick.angle * strength, kick.axis) * kick.bone.rotation;
            kicks[i] = kick;
        }
    }
}
