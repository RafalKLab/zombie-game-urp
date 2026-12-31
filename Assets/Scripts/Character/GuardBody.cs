using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Cialo w bloku: nogi ida w bok albo do tylu z wlasnych animacji (stan Guard Walk), a rece i glowa sa zwrocone prosto na wroga.
/// Dziala tylko w klatkach, w ktorych ktos wola Hold.
/// </summary>
[DefaultExecutionOrder(50)] // po animacji i rigach, przed StrikeReach
public class GuardBody : MonoBehaviour
{
    private const float DampTime = 0.08f;
    private const float FadeSpeed = 6f;
    // na skos idzie chod w sasiednia strone z biodrami dokreconymi o tyle (kolejnosc jest w stanie Guard Walk)
    private const float DiagonalTurn = -45f;
    // animacje bloku sa nagrane bokiem: o tyle trzeba obrocic klatke, zeby zaslona byla przed twarza
    private const float FistsTurn = 40f;
    private const float WeaponTurn = 57f;
    private const float HeadPitch = 5f;
    private const float NeckShare = 0.4f;

    private static readonly int guardHash = Animator.StringToHash("Guard");
    private static readonly int guardXHash = Animator.StringToHash("GuardX");
    private static readonly int guardZHash = Animator.StringToHash("GuardZ");

    private class Bone
    {
        public Transform transform;
        public Quaternion animated;
        public Quaternion written;
    }

    private Animator animator;
    private NavMeshAgent agent;
    private Transform leftLeg;
    private Transform rightLeg;
    private Bone hips;
    private Bone[] spine;
    private Bone neck;
    private Bone head;
    private bool fists;
    private bool walks;
    private int heldFrame = -1;
    private float weight;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        leftLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
        rightLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
        hips = Find(HumanBodyBones.Hips);
        neck = Find(HumanBodyBones.Neck);
        head = Find(HumanBodyBones.Head);
        spine = System.Array.FindAll(
            new[] { Find(HumanBodyBones.Spine), Find(HumanBodyBones.Chest), Find(HumanBodyBones.UpperChest) }, bone => bone != null);
    }

    /// <summary>Wolac co klatke, dopoki postac trzyma blok. Kucanie ma wlasny chod we wszystkie strony, wtedy walk = false.</summary>
    public void Hold(bool withFists, bool walk)
    {
        fists = withFists;
        walks = walk;
        heldFrame = Time.frameCount;
    }

    private void LateUpdate()
    {
        bool held = heldFrame == Time.frameCount;
        animator.SetBool(guardHash, held && walks);
        if (held)
        {
            Vector3 local = transform.InverseTransformDirection(agent.velocity);
            animator.SetFloat(guardXHash, local.x, DampTime, Time.deltaTime);
            animator.SetFloat(guardZHash, local.z, DampTime, Time.deltaTime);
        }

        weight = Mathf.MoveTowards(weight, held ? 1f : 0f, FadeSpeed * Time.deltaTime);
        if (weight <= 0f || hips == null || spine.Length == 0) return;

        if (walks) Turn(hips, GetDiagonalTurn() * weight);

        // klatka nie moze krecic sie razem z biodrami
        Vector3 across = transform.InverseTransformDirection(rightLeg.position - leftLeg.position);
        float hipsYaw = -Mathf.Atan2(across.z, across.x) * Mathf.Rad2Deg;
        float chestTurn = (fists ? FistsTurn : WeaponTurn) - hipsYaw;
        foreach (Bone bone in spine) Turn(bone, chestTurn * weight / spine.Length);
        LookAhead();
    }

    private void LookAhead()
    {
        if (neck == null || head == null) return;

        Restore(neck);
        Restore(head);
        Quaternion level = transform.rotation * Quaternion.Euler(HeadPitch, 0f, 0f);
        Quaternion wanted = Quaternion.Slerp(head.transform.rotation, level, weight);
        Quaternion turn = wanted * Quaternion.Inverse(head.transform.rotation);
        neck.transform.rotation = Quaternion.Slerp(Quaternion.identity, turn, NeckShare) * neck.transform.rotation;
        neck.written = neck.transform.localRotation;
        head.transform.rotation = wanted;
        head.written = head.transform.localRotation;
    }

    /// <summary>Zero prosto i w bok, najwiecej dokladnie na skos.</summary>
    private float GetDiagonalTurn()
    {
        var move = new Vector2(animator.GetFloat(guardXHash), animator.GetFloat(guardZHash));
        float angle = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;
        float diagonal = Mathf.PingPong(angle + 360f, 45f) / 45f;
        return DiagonalTurn * diagonal * Mathf.Clamp01(move.magnitude);
    }

    private Bone Find(HumanBodyBones humanBone)
    {
        Transform found = animator.GetBoneTransform(humanBone);
        return found == null ? null : new Bone { transform = found, animated = found.localRotation, written = found.localRotation };
    }

    // gdy Animator nie odswiezyl kosci (np. postac poza kadrem), obrot nie moze sie sumowac
    private static void Restore(Bone bone)
    {
        if (bone.transform.localRotation != bone.written) bone.animated = bone.transform.localRotation;
        bone.transform.localRotation = bone.animated;
    }

    private void Turn(Bone bone, float angle)
    {
        Restore(bone);
        bone.transform.rotation = Quaternion.AngleAxis(angle, transform.up) * bone.transform.rotation;
        bone.written = bone.transform.localRotation;
    }
}
