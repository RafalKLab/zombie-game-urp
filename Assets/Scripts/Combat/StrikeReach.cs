using System;
using UnityEngine;

/// <summary>
/// Prowadzi piesc, lokiec albo stope do celu. Animacja robi caly ruch, a tutaj tuz przed trafieniem
/// konczyna jest dociagana do wroga (ramie + lokiec albo udo + kolano), przy ciosach reka tulow tez sie doklada.
/// </summary>
[DefaultExecutionOrder(100)]
public class StrikeReach : MonoBehaviour
{
    private const float MaxTorsoTurn = 26f;
    // dalej od miejsca, w ktore trafia animacja, konczyna nie skreca
    private const float MaxPull = 0.6f;
    // noga idzie wtedy z gory na ziemie, a to dluga droga
    private const float MaxPullDown = 1.3f;
    // cale cialo podsuwa sie za ciosem, gdy konczyna jest za krotka
    private const float MaxShift = 0.38f;
    private const float FistLength = 0.09f;
    private const float FootLength = 0.13f;
    private const float Straight = 0.985f;

    private Animator animator;
    private Func<Vector3> target;
    private StrikeLimb limb;
    private float weight;
    private float maxPull;
    private AnimatorCullingMode normalCulling;

    /// <summary>Jak daleko od celu jest teraz piesc albo stopa. Do testow i do miejsca krwi.</summary>
    public Vector3 Tip { get; private set; }

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        normalCulling = animator.cullingMode;
    }

    public void Begin(StrikeLimb strikeLimb, Func<Vector3> strikeTarget, bool downwards)
    {
        limb = strikeLimb;
        target = strikeTarget;
        weight = 0f;
        maxPull = downwards ? MaxPullDown : MaxPull;
        // poza kadrem animator nie odswieza kosci i ruch by sie sumowal
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    }

    public void SetWeight(float value) => weight = target != null ? value : 0f;

    public void End()
    {
        animator.cullingMode = normalCulling;
        target = null;
        weight = 0f;
    }

    private void LateUpdate()
    {
        if (weight <= 0f || target == null) return;

        bool leg = limb == StrikeLimb.LeftFoot || limb == StrikeLimb.RightFoot;
        bool left = limb == StrikeLimb.LeftFoot || limb == StrikeLimb.LeftHand;
        Transform upper = Bone(leg ? (left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg)
            : left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
        Transform lower = Bone(leg ? (left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg)
            : left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
        Transform end = Bone(leg ? (left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot)
            : left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
        if (upper == null || lower == null || end == null) return;

        Vector3 goal = target();
        if (!leg) TurnTorso(upper, lower, end, goal);

        Shift(upper, lower, end, goal);

        if (limb == StrikeLimb.RightElbow)
        {
            Vector3 pulled = Pull(lower.position, goal);
            upper.rotation = Quaternion.FromToRotation(lower.position - upper.position, pulled - upper.position) * upper.rotation;
            Tip = lower.position;
            return;
        }

        Vector3 tip = GetTip(lower, end, leg);
        Vector3 toTip = tip - end.position;
        Quaternion endRotation = end.rotation;
        Bend(upper, lower, end, Pull(tip, goal) - toTip);
        end.rotation = endRotation;
        Tip = end.position + toTip;
    }

    private void Shift(Transform upper, Transform lower, Transform end, Vector3 goal)
    {
        Transform hips = Bone(HumanBodyBones.Hips);
        if (hips == null) return;

        float length = Vector3.Distance(upper.position, lower.position);
        if (limb != StrikeLimb.RightElbow) length += Vector3.Distance(lower.position, end.position) + FootLength;
        Vector3 toGoal = goal - upper.position;
        float missing = Mathf.Clamp(toGoal.magnitude - length, 0f, MaxShift);
        toGoal.y = 0f;
        hips.position += toGoal.normalized * (missing * weight);
    }

    private Transform Bone(HumanBodyBones bone) => animator.GetBoneTransform(bone);

    private static Vector3 GetTip(Transform lower, Transform end, bool leg) =>
        end.position + (end.position - lower.position).normalized * (leg ? FootLength : FistLength);

    private Vector3 Pull(Vector3 from, Vector3 goal) => from + Vector3.ClampMagnitude(goal - from, maxPull) * weight;

    /// <summary>Tulow pochyla sie i skreca za ciosem, wiec piesc siega tez niskiej albo bocznej glowy.</summary>
    private void TurnTorso(Transform upper, Transform lower, Transform end, Vector3 goal)
    {
        Turn(HumanBodyBones.Spine, 0.5f);
        Turn(HumanBodyBones.Chest, 1f);

        void Turn(HumanBodyBones bone, float part)
        {
            Transform spine = Bone(bone);
            if (spine == null) return;

            Vector3 tip = limb == StrikeLimb.RightElbow ? lower.position : GetTip(lower, end, false);
            Quaternion.FromToRotation(tip - spine.position, Pull(tip, goal) - spine.position).ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f) angle -= 360f;
            if (Mathf.Abs(angle) < 0.01f) return;

            angle = Mathf.Clamp(angle * part, -MaxTorsoTurn * 0.5f, MaxTorsoTurn * 0.5f);
            spine.rotation = Quaternion.AngleAxis(angle, axis) * spine.rotation;
        }
    }

    /// <summary>Dwie kosci do punktu: najpierw zgiecie w lokciu lub kolanie, potem obrot calej konczyny.</summary>
    private static void Bend(Transform upper, Transform lower, Transform end, Vector3 goal)
    {
        float a = Vector3.Distance(upper.position, lower.position);
        float b = Vector3.Distance(lower.position, end.position);
        Vector3 toGoal = goal - upper.position;
        float length = Mathf.Clamp(toGoal.magnitude, Mathf.Abs(a - b) + 0.05f, (a + b) * Straight);

        Vector3 toUpper = upper.position - lower.position;
        Vector3 toEnd = end.position - lower.position;
        Vector3 axis = Vector3.Cross(toUpper, toEnd);
        // zupelnie prosta konczyna nie mowi, w ktora strone sie zgina
        if (axis.sqrMagnitude < 0.000001f) axis = Vector3.Cross(toUpper, Vector3.up);

        float bent = Vector3.Angle(toUpper, toEnd);
        float wanted = Mathf.Acos(Mathf.Clamp((a * a + b * b - length * length) / (2f * a * b), -1f, 1f)) * Mathf.Rad2Deg;
        lower.rotation = Quaternion.AngleAxis(wanted - bent, axis.normalized) * lower.rotation;
        upper.rotation = Quaternion.FromToRotation(end.position - upper.position, toGoal) * upper.rotation;
    }
}
