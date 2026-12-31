using UnityEngine;

/// <summary>
/// Glowa i tulow odskakuja w strone, w ktora lecial cios. Dziala na wierzchu kazdej animacji, takze na lezacym.
/// Dodaje sie samo przy pierwszym trafieniu.
/// </summary>
[DefaultExecutionOrder(100)]
public class HitRecoil : MonoBehaviour
{
    private const float LightAngle = 32f;
    private const float HeavyAngle = 52f;
    private const float SnapTime = 0.05f;
    private const float ReturnTime = 0.38f;

    private static readonly (HumanBodyBones bone, float part)[] Bones =
    {
        (HumanBodyBones.Spine, 0.2f),
        (HumanBodyBones.Chest, 0.3f),
        (HumanBodyBones.Neck, 0.3f),
        (HumanBodyBones.Head, 0.5f),
    };

    private Animator animator;
    private AnimatorCullingMode normalCulling;
    private Vector3 direction;
    private float angle;
    private float clock;

    public static void Play(Component victim, Vector3 blow, bool heavy)
    {
        if (!victim.TryGetComponent(out HitRecoil recoil)) recoil = victim.gameObject.AddComponent<HitRecoil>();
        recoil.Begin(blow, heavy ? HeavyAngle : LightAngle);
    }

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator != null) normalCulling = animator.cullingMode;
        enabled = false;
    }

    private void Begin(Vector3 blow, float strength)
    {
        if (animator == null || !animator.isHuman) return;

        direction = blow.normalized;
        angle = strength;
        clock = 0f;
        // poza kadrem animator nie odswieza kosci i obrot by sie sumowal
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        enabled = true;
    }

    private void OnDisable()
    {
        if (animator != null) animator.cullingMode = normalCulling;
    }

    private void LateUpdate()
    {
        clock += Time.deltaTime;
        if (clock >= SnapTime + ReturnTime)
        {
            enabled = false;
            return;
        }

        float part = clock < SnapTime ? clock / SnapTime : 1f - Mathf.SmoothStep(0f, 1f, (clock - SnapTime) / ReturnTime);
        Vector3 flat = new Vector3(direction.x, 0f, direction.z);
        // cios z dolu tez odchyla glowe do tylu
        Vector3 axis = Vector3.Cross(Vector3.up, flat.sqrMagnitude > 0.01f ? flat.normalized : transform.forward);
        float side = Vector3.Dot(flat, transform.right);
        foreach ((HumanBodyBones name, float share) in Bones)
        {
            Transform bone = animator.GetBoneTransform(name);
            if (bone == null) continue;

            float turn = angle * part * share;
            // zamach z boku dodatkowo skreca twarz
            bone.rotation = Quaternion.AngleAxis(-side * turn * 0.8f, Vector3.up) * Quaternion.AngleAxis(turn, axis) * bone.rotation;
        }
    }
}
