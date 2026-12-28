using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Wchodzenie po drabinie. Ruch ciala jest z klipu Mixamo, a jego tempo wynika z wysokosci,
/// wiec w dol gra od tylu. Skrypt przesuwa postac i dosuwa dlonie oraz stopy do szczebli tej drabiny. Dodaje sie sam przy pierwszym wejsciu.
/// </summary>
public class CharacterClimber : MonoBehaviour
{
    private const float ClimbSpeed = 1f;
    private const float StepTime = 0.7f;
    private const float HandsFreeTimeout = 2f;

    // szczeble modelu SB_TowerLadder
    private const float FirstRung = 0.28f;
    private const float RungSpacing = 0.3f;
    private const float Stride = RungSpacing * 2f;
    private const float HandRung = FirstRung + RungSpacing * 5f;
    private const float AnkleHeight = 0.09f;
    private const float HandSide = 0.17f;
    private const float FootSide = 0.1f;
    // nadgarstek i kostka sa przed szczeblem
    // na drabinie cialo jest blizej niz stojac pod nia, inaczej rece nie siegaja
    private const float LeanIn = 0.15f;
    private const float WristDepth = 0.07f;
    private const float AnkleDepth = 0.1f;

    private CharacterCore core;
    private CharacterAnimatorFacade animatorFacade;
    private NavMeshAgent agent;
    private Animator animator;

    private TowerLadder ladder;
    private Vector3 position;
    private Quaternion rotation;
    private Vector3 rungs;
    private float ladderHeight;
    private float grip;
    private Coroutine routine;

    private void Awake()
    {
        core = GetComponent<CharacterCore>();
        animatorFacade = GetComponent<CharacterAnimatorFacade>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        core.OnKilled += Core_OnKilled;
    }

    private void OnDestroy()
    {
        if (core != null) core.OnKilled -= Core_OnKilled;
    }

    public void Climb(TowerLadder newLadder, bool up)
    {
        ladder = newLadder;
        ladder.User = this;
        rungs = ladder.Rungs;
        ladderHeight = ladder.LadderHeight;
        core.IsClimbing = true;
        core.ResetPath();
        agent.updatePosition = false;
        agent.updateRotation = false;
        position = transform.position;
        rotation = transform.rotation;
        routine = StartCoroutine(ClimbRoutine(up));
    }

    /// <summary>Drabina zniknela: laduje na dole.</summary>
    public void Drop()
    {
        if (ladder == null) return;

        if (routine != null) StopCoroutine(routine);
        Finish(ladder.Bottom, false);
    }

    private void Core_OnKilled(object sender, System.EventArgs e) => Drop();

    private IEnumerator ClimbRoutine(bool up)
    {
        if (!core.IsDirectControl)
        {
            core.HolsterWeapon();
            if (core.IsMeleeInHand && !core.IsMeleeChanging) core.HideMelee();
        }
        // graczowi bron chowa DirectPlayerController
        float waitUntil = Time.time + HandsFreeTimeout;
        while (Time.time < waitUntil && (core.IsMeleeInHand || core.IsRangedInHand || core.IsMeleeChanging || core.IsRangedChanging)) yield return null;

        Vector3 bottom = ladder.Bottom;
        Quaternion facing = ladder.Facing;
        Vector3 onLadder = bottom + facing * Vector3.forward * LeanIn;
        Vector3 onLadderTop = new Vector3(onLadder.x, ladder.Top.y, onLadder.z);

        if (up)
        {
            animatorFacade.PlayClimb(0.35f);
            yield return MoveBody(onLadder, facing, 0.35f, 0f, 1f);
            yield return MoveBody(onLadderTop, facing, (onLadderTop.y - position.y) / ClimbSpeed, 1f, 1f);
            animatorFacade.PlayStanding(0.4f);
            animatorFacade.SetWalkInPlace(1f);
            yield return MoveBody(ladder.Top, facing, StepTime, 1f, 0f);
            Finish(ladder.Top, true);
            yield break;
        }

        // tylem do drabiny: najpierw obrot, potem krok w tyl nad otwor
        yield return MoveBody(ladder.Top, facing, 0.5f, 0f, 0f);
        animatorFacade.PlayClimb(StepTime);
        yield return MoveBody(onLadderTop, facing, StepTime, 0f, 1f);
        yield return MoveBody(onLadder, facing, (position.y - bottom.y) / ClimbSpeed, 1f, 1f);
        Finish(bottom, false);
    }

    private IEnumerator MoveBody(Vector3 to, Quaternion facing, float time, float gripFrom, float gripTo)
    {
        Vector3 from = position;
        Quaternion rotationFrom = rotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(time, 0.01f))
        {
            position = Vector3.Lerp(from, to, t);
            rotation = Quaternion.Slerp(rotationFrom, facing, t * 2f);
            grip = Mathf.Lerp(gripFrom, gripTo, t);
            yield return null;
        }
        position = to;
        rotation = facing;
        grip = gripTo;
    }

    private void Finish(Vector3 place, bool above)
    {
        // na gorze wstal juz przy ostatnim kroku
        if (!above && !core.IsDead) animatorFacade.PlayStanding(0.3f);
        animatorFacade.SetWalkInPlace(0f);
        grip = 0f;
        ladder.Left(core);
        if (above) ladder.Entered(core);
        ladder.User = null;
        ladder = null;
        routine = null;
        core.IsClimbing = false;
        if (!agent.enabled)
        {
            transform.position = place;
            return;
        }

        agent.updatePosition = true;
        agent.updateRotation = !core.IsDirectControl;
        agent.Warp(place);
    }

    private void Update()
    {
        if (ladder != null) animatorFacade.SetClimbTime((position.y - rungs.y) / Stride);
    }

    private void LateUpdate()
    {
        if (ladder == null) return;

        agent.velocity = Vector3.zero;
        transform.SetPositionAndRotation(position, rotation);
        if (grip <= 0f) return;

        float height = position.y - rungs.y;
        Grab(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, -HandSide, HandRung, WristDepth, height, 0f, Vector3.down);
        Grab(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HandSide, HandRung, WristDepth, height, 0.5f, Vector3.down);
        Grab(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, -FootSide, FirstRung + AnkleHeight, AnkleDepth, height, 0.5f, rotation * Vector3.forward);
        Grab(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, FootSide, FirstRung + AnkleHeight, AnkleDepth, height, 0f, rotation * Vector3.forward);
    }

    /// <summary>Pol kroku konczyna trzyma szczebel, a przez drugie pol siega o dwa wyzej.</summary>
    private void Grab(HumanBodyBones upperBone, HumanBodyBones lowerBone, HumanBodyBones endBone,
        float side, float firstHeight, float depth, float height, float phase, Vector3 bend)
    {
        float step = height / Stride + phase;
        float held = Mathf.Floor(step);
        float reach = Mathf.SmoothStep(0f, 1f, (step - held - 0.5f) * 2f);
        float limbHeight = firstHeight + (held + reach - phase) * Stride;
        // oderwana konczyna jest troche dalej od drabiny
        float away = depth + Mathf.Sin(reach * Mathf.PI) * 0.08f;

        Vector3 target = rungs + rotation * new Vector3(side, 0f, -away);
        target.y = rungs.y + Mathf.Min(limbHeight, ladderHeight - 0.05f);
        Bend(animator.GetBoneTransform(upperBone), animator.GetBoneTransform(lowerBone), animator.GetBoneTransform(endBone), target, bend);
    }

    private void Bend(Transform upper, Transform lower, Transform end, Vector3 target, Vector3 bendTowards)
    {
        target = Vector3.Lerp(end.position, target, grip);
        Quaternion endRotation = end.rotation;
        float upperLength = Vector3.Distance(upper.position, lower.position);
        float lowerLength = Vector3.Distance(lower.position, end.position);

        Vector3 toTarget = target - upper.position;
        float distance = Mathf.Clamp(toTarget.magnitude, 0.05f, (upperLength + lowerLength) * 0.995f);
        Vector3 direction = toTarget.normalized;
        Vector3 side = Vector3.ProjectOnPlane(bendTowards, direction).normalized;

        // trojkat: bark, lokiec, dlon
        float along = (upperLength * upperLength - lowerLength * lowerLength + distance * distance) / (2f * distance);
        float bulge = Mathf.Sqrt(Mathf.Max(0f, upperLength * upperLength - along * along));
        Vector3 joint = upper.position + direction * along + side * bulge;

        upper.rotation = Quaternion.FromToRotation(lower.position - upper.position, joint - upper.position) * upper.rotation;
        lower.rotation = Quaternion.FromToRotation(end.position - lower.position, upper.position + direction * distance - lower.position) * lower.rotation;
        end.rotation = endRotation;
    }
}
