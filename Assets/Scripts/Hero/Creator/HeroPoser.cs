using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

/// <summary>Animacja i bron postaci w kreatorze.</summary>
public class HeroPoser : MonoBehaviour
{
    [Serializable]
    public class Pose
    {
        public string name;
        [Tooltip("Bron i rekwizyt, a bez klipu ponizej takze animacja.")]
        public PreviewPoseSO previewPose;
        [Tooltip("Wazniejszy od animacji z pozy. Leci w kolko.")]
        public AnimationClip clip;
    }

    private Animator animator;
    private PlayableGraph graph;
    private AnimationClipPlayable playable;
    private GameObject weapon;
    private GameObject prop;

    public void Play(Pose pose, float startOffset = 0f)
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        animator.applyRootMotion = false;

        Stop();

        if (pose.clip != null)
        {
            playable = AnimationPlayableUtilities.PlayClip(animator, pose.clip, out graph);
            playable.SetTime(startOffset * pose.clip.length);
        }
        else
        {
            animator.runtimeAnimatorController = pose.previewPose.controller;
            animator.Play(0, 0, startOffset);
        }

        PreviewPoseSO preview = pose.previewPose;
        if (preview == null) return;

        if (preview.weaponPrefab != null)
        {
            weapon = Instantiate(preview.weaponPrefab, animator.GetBoneTransform(HumanBodyBones.RightHand));
            weapon.transform.SetLocalPositionAndRotation(preview.weaponPosition, Quaternion.Euler(preview.weaponRotation));
        }

        if (preview.propPrefab != null)
        {
            prop = Instantiate(preview.propPrefab, transform);
            prop.transform.SetLocalPositionAndRotation(preview.propPosition, Quaternion.Euler(preview.propRotation));
            prop.transform.localScale = preview.propScale;
        }
    }

    private void Update()
    {
        if (!graph.IsValid()) return;

        // klipy bez petli (np. ciosy siekiera) tez maja sie powtarzac
        double length = playable.GetAnimationClip().length;
        if (playable.GetTime() >= length) playable.SetTime(playable.GetTime() % length);
    }

    private void Stop()
    {
        if (graph.IsValid()) graph.Destroy();
        if (weapon != null) Destroy(weapon);
        if (prop != null) Destroy(prop);
    }

    private void OnDestroy()
    {
        if (graph.IsValid()) graph.Destroy();
    }
}
