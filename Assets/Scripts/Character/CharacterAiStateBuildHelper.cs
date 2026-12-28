using UnityEngine;

/// <summary>Praca przy budowie: podejdz na swoje miejsce, uderzaj, a gdy ten kawalek gotowy, przejdz do nastepnego.</summary>
[System.Serializable]
public class CharacterAiStateBuildHelper
{
    [SerializeField] private float arriveDistance = 0.3f;
    [Tooltip("Gdy cos blokuje droge, wystarczy dojsc na taka odleglosc.")]
    [SerializeField] private float blockedArriveDistance = 1.2f;
    [Tooltip("Dalej niz tyle metrow postac biegnie, blizej idzie.")]
    [SerializeField] private float runDistance = 6f;
    [SerializeField] private float turnSpeed = 360f;
    [Tooltip("Po tylu sekundach bez dojscia na miejsce postac rezygnuje.")]
    [SerializeField] private float maxWalkTime = 40f;

    private const float StandingStillTime = 0.7f;
    private const float MaxHeightDifference = 1f;

    private enum BuildSubState
    {
        Walking,
        Working,
    }

    private CharacterBuilder builder;
    private ConstructionSite site;
    private ConstructionSite.WorkSpot spot;
    private BuildSubState buildSubState;

    private float walkStarted;
    private Vector3 lastPosition;
    private float standingSince;

    /// <summary>Zajmuje miejsce na budowie. False, gdy nie ma gdzie stanac.</summary>
    public bool TryEnter(CharacterCore characterCore, ConstructionSite newSite)
    {
        builder = characterCore.GetComponent<CharacterBuilder>();
        site = newSite;
        if (builder == null || site == null) return false;

        return TryGoToNextSpot(characterCore);
    }

    /// <summary>False = praca skonczona albo niemozliwa, postac jest znowu wolna.</summary>
    public bool Tick(CharacterCore characterCore, Transform ownerTransform)
    {
        if (site == null) return false;

        if (site.IsDone(spot))
        {
            builder.StopWork();
            if (!TryGoToNextSpot(characterCore)) return false;
        }

        if (buildSubState == BuildSubState.Working) return builder.IsWorking;

        if (Time.time - walkStarted > maxWalkTime) return false;
        if (HasArrived(ownerTransform.position)) PrepareAndStart(characterCore, ownerTransform);
        return true;
    }

    public void Exit()
    {
        if (site != null) site.ReleaseSpot(builder);
        if (builder != null) builder.StopWork();
        site = null;
    }

    private bool TryGoToNextSpot(CharacterCore characterCore)
    {
        if (!site.TryTakeSpot(builder, out spot)) return false;

        buildSubState = BuildSubState.Walking;
        walkStarted = standingSince = Time.time;
        lastPosition = characterCore.transform.position;

        if (FlatDistance(lastPosition, spot.standPoint) > runDistance) characterCore.RunTo(spot.standPoint);
        else characterCore.MoveTo(spot.standPoint);
        return true;
    }

    private bool HasArrived(Vector3 position)
    {
        if ((position - lastPosition).magnitude > 0.2f * Time.deltaTime) standingSince = Time.time;
        lastPosition = position;

        // inne pietro: stoi pod swoim miejscem, a nie na nim
        if (Mathf.Abs(position.y - spot.standPoint.y) > MaxHeightDifference) return false;

        float distance = FlatDistance(position, spot.standPoint);
        if (distance <= arriveDistance) return true;

        // ktos stoi na tym miejscu albo zaslania droge
        return distance <= blockedArriveDistance && Time.time - standingSince > StandingStillTime;
    }

    private void PrepareAndStart(CharacterCore characterCore, Transform ownerTransform)
    {
        characterCore.ResetPath();

        // bron biala najpierw na plecy, bo w dloni bedzie mlotek
        if (characterCore.IsMeleeInHand && !characterCore.IsMeleeChanging) characterCore.HideMelee();

        Vector3 toWall = site.GetWorkPoint(ownerTransform.position) - ownerTransform.position;
        toWall.y = 0f;
        if (toWall.sqrMagnitude < 0.0001f) toWall = spot.wallPoint - spot.standPoint;

        Quaternion facing = Quaternion.LookRotation(toWall);
        ownerTransform.rotation = Quaternion.RotateTowards(ownerTransform.rotation, facing, turnSpeed * Time.deltaTime);

        if (characterCore.IsMeleeInHand || characterCore.IsMeleeChanging) return;
        if (Quaternion.Angle(ownerTransform.rotation, facing) > 5f) return;

        builder.StartWork(site);
        buildSubState = BuildSubState.Working;
    }

    private static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
