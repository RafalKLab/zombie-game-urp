using System.Collections.Generic;
using UnityEngine;

/// <summary>Zaciska palce prawej dloni na trzonku. Animacje pracy maja dlon otwarta.</summary>
public class HandGrip
{
    private struct Joint
    {
        public Transform bone;
        public Quaternion closed;
    }

    private readonly List<Joint> joints = new();

    public HandGrip(Animator animator, float degreesPerJoint)
    {
        Transform index = animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
        Transform little = animator.GetBoneTransform(HumanBodyBones.RightLittleProximal);
        if (index == null || little == null) return;

        // palce zginaja sie wokol linii przez kostki dloni
        Vector3 knuckles = (little.position - index.position).normalized;

        for (int i = (int)HumanBodyBones.RightIndexProximal; i <= (int)HumanBodyBones.RightLittleDistal; i++)
        {
            Transform bone = animator.GetBoneTransform((HumanBodyBones)i);
            if (bone == null) continue;

            Vector3 axis = bone.InverseTransformDirection(knuckles);
            joints.Add(new Joint { bone = bone, closed = bone.localRotation * Quaternion.AngleAxis(degreesPerJoint, axis) });
        }
    }

    /// <summary>Wolac w LateUpdate, po animacji.</summary>
    public void Close()
    {
        foreach (Joint joint in joints) joint.bone.localRotation = joint.closed;
    }
}
