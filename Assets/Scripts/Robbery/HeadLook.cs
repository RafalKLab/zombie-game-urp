using System;
using UnityEngine;

/// <summary>
/// Glowa i szyja patrza na wskazane miejsce, takze w trakcie animacji. Bez celu glowa plynnie wraca do animacji.
/// Skret liczy sie od przodu postaci i ma granice, wiec szyja nie zrobi obrotu do tylu.
/// </summary>
[DefaultExecutionOrder(100)]
public class HeadLook : MonoBehaviour
{
    private const float MaxSide = 70f;
    private const float MaxUp = 35f;
    private const float MaxDown = 55f;
    // reszte skretu robi sama glowa
    private const float NeckPart = 0.4f;
    private const float BlendTime = 0.3f;
    private const float TurnSpeed = 6f;

    private Transform head;
    private Transform neck;
    // przod twarzy w osiach kosci glowy
    private Quaternion faceRotation;
    private Func<Vector3> target;
    private float weight;
    private Vector2 angles;

    private void Awake()
    {
        Animator animator = GetComponentInChildren<Animator>();
        head = animator.GetBoneTransform(HumanBodyBones.Head);
        neck = animator.GetBoneTransform(HumanBodyBones.Neck);
        faceRotation = Quaternion.Inverse(GetRestRotation(animator));
    }

    public void LookAt(Func<Vector3> target) => this.target = target;
    public void Stop() => target = null;

    // obrot glowy wzgledem postaci stojacej na bacznosc, twarza do przodu
    private Quaternion GetRestRotation(Animator animator)
    {
        SkeletonBone[] skeleton = animator.avatar.humanDescription.skeleton;
        Quaternion rotation = Quaternion.identity;
        for (Transform bone = head; bone != null && bone != animator.transform; bone = bone.parent)
        {
            int index = Array.FindIndex(skeleton, rest => rest.name == bone.name);
            rotation = (index >= 0 ? skeleton[index].rotation : bone.localRotation) * rotation;
        }
        return rotation;
    }

    private void LateUpdate()
    {
        weight = Mathf.MoveTowards(weight, target != null ? 1f : 0f, Time.deltaTime / BlendTime);
        if (weight <= 0f) return;

        if (target != null)
        {
            Vector3 local = Quaternion.Inverse(transform.rotation) * (target() - head.position);
            var wanted = new Vector2(
                Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -MaxSide, MaxSide),
                Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -MaxUp, MaxDown));
            angles = Vector2.Lerp(angles, wanted, 1f - Mathf.Exp(-TurnSpeed * Time.deltaTime));
        }

        Quaternion look = transform.rotation * Quaternion.Euler(angles.y, angles.x, 0f);
        float smooth = Mathf.SmoothStep(0f, 1f, weight);
        if (neck != null) Turn(neck, look, smooth * NeckPart);
        Turn(head, look, smooth);
    }

    private void Turn(Transform bone, Quaternion look, float part)
    {
        Quaternion face = head.rotation * faceRotation;
        Quaternion turn = look * Quaternion.Inverse(face);
        bone.rotation = Quaternion.Slerp(Quaternion.identity, turn, part) * bone.rotation;
    }
}
