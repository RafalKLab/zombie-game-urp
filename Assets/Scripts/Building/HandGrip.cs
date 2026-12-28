using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Zaciska prawa dlon na trzonku. Animacje pracy maja dlon otwarta.
/// Palce licza sie od wyprostowanej dloni, bo w prefabach postaci sa juz roznie zgiete.
/// </summary>
public class HandGrip
{
    private struct Joint
    {
        public Transform bone;
        public Quaternion closed;
    }

    // o ile kolejne czlony palca sa obrocone wzgledem dloni, jako wielokrotnosc zgiecia pierwszego
    private static readonly float[] bends = { 1f, 2.35f, 3.6f };
    private const int JointsPerFinger = 3;

    private readonly List<Joint> joints = new();

    public HandGrip(Animator animator, float firstJointBend)
    {
        Transform hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        Transform index = animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
        Transform middle = animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
        Transform little = animator.GetBoneTransform(HumanBodyBones.RightLittleProximal);
        if (hand == null || index == null || middle == null || little == null) return;

        // palce zginaja sie wokol linii przez kostki dloni
        Vector3 knuckles = (little.position - index.position).normalized;
        Vector3 straight = Vector3.ProjectOnPlane(middle.position - hand.position, knuckles).normalized;

        for (int first = (int)HumanBodyBones.RightIndexProximal; first <= (int)HumanBodyBones.RightLittleProximal; first += JointsPerFinger)
        {
            for (int i = 0; i < JointsPerFinger; i++)
            {
                Transform bone = animator.GetBoneTransform((HumanBodyBones)(first + i));
                if (bone == null || bone.childCount == 0) break;

                Vector3 wanted = Quaternion.AngleAxis(firstJointBend * bends[i], knuckles) * straight;
                bone.rotation = Quaternion.FromToRotation(bone.GetChild(0).position - bone.position, wanted) * bone.rotation;
                joints.Add(new Joint { bone = bone, closed = bone.localRotation });
            }
        }

        // kciuk w prefabach jest juz zlozony do chwytu
        for (int i = 0; i < JointsPerFinger; i++)
        {
            Transform bone = animator.GetBoneTransform(HumanBodyBones.RightThumbProximal + i);
            if (bone != null) joints.Add(new Joint { bone = bone, closed = bone.localRotation });
        }
    }

    /// <summary>Wolac w LateUpdate, po animacji.</summary>
    public void Close()
    {
        foreach (Joint joint in joints) joint.bone.localRotation = joint.closed;
    }
}
