using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Miejsce warty na wiezy: gdzie wartownik staje, gdzie siada i gdzie wtedy odklada bron.
/// Kto jest na gorze, ten strzela bez brania amunicji z ekwipunku. Przeladowac i tak musi.
/// </summary>
public class WatchPost : MonoBehaviour
{
    /// <summary>Gotowa wieza. Puste, dopoki jej nie ma albo trwa budowa.</summary>
    public static WatchPost Active { get; private set; }

    [Tooltip("Gdzie wartownik staje. Przod w strone, ktorej pilnuje.")]
    [SerializeField] private Transform[] standPoints;
    [Tooltip("Skad strzela: przy samej balustradzie, zeby lufa wystawala za nia. Wybiera najblizszy krawedzi od strony celu.")]
    [SerializeField] private Transform[] firePoints;
    [Tooltip("Stopy tuz przed krzeslem, tylem do niego.")]
    [SerializeField] private Transform seat;

    [Tooltip("Tu siedzacy wartownik opiera wlasna bron.")]
    [SerializeField] private Transform ownWeaponRest;

    private TowerLadder ladder;

    public TowerLadder Ladder => ladder;
    public IReadOnlyList<Transform> StandPoints => standPoints;
    public IReadOnlyList<Transform> FirePoints => firePoints;
    public Transform Seat => seat;

    /// <summary>Gdzie siedzacy wartownik odklada bron.</summary>
    public Transform WeaponRest => ownWeaponRest;

    // zombie widzace kogos na wiezy staja na podworku, a nie pod sciana
    private const float SiegeDistance = 11f;
    private const float SiegeAngle = 50f;
    private const float AroundTower = 6f;

    /// <summary>Cel albo halas jest na wiezy: skad zombie patrzy na nia z dolu. Z wiezy widac to miejsce.</summary>
    public static bool TryGetSiegePoint(Vector3 target, Vector3 zombie, out Vector3 point)
    {
        point = default;
        if (Active == null) return false;

        Vector3 center = Active.transform.position;
        Vector3 off = target - center;
        if (off.y < -1f || new Vector2(off.x, off.z).magnitude > AroundTower) return false;

        Vector3 front = Active.standPoints[0].forward;
        Vector3 from = zombie - center;
        front.y = from.y = 0f;
        float angle = Mathf.Clamp(Vector3.SignedAngle(front, from, Vector3.up), -SiegeAngle, SiegeAngle);
        point = center + Quaternion.AngleAxis(angle, Vector3.up) * front.normalized * SiegeDistance;
        point.y = zombie.y;
        return true;
    }

    private void Awake()
    {
        ladder = transform.parent.GetComponentInChildren<TowerLadder>();
    }

    private void OnEnable()
    {
        Active = this;
        ladder.OnEntered += Ladder_OnEntered;
        ladder.OnLeft += Ladder_OnLeft;
    }

    private void OnDisable()
    {
        if (Active == this) Active = null;
        ladder.OnEntered -= Ladder_OnEntered;
        ladder.OnLeft -= Ladder_OnLeft;
        foreach (CharacterCore person in ladder.Above)
            if (person != null) Ladder_OnLeft(person);
    }

    private void Ladder_OnEntered(CharacterCore person) => person.HasUnlimitedAmmo = true;

    private void Ladder_OnLeft(CharacterCore person)
    {
        // koniec gry albo zmiana sceny: postaci tez juz znikaja
        if (!gameObject.scene.isLoaded) return;

        person.HasUnlimitedAmmo = false;
    }
}
