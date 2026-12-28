using System;
using UnityEngine;

/// <summary>
/// Praca mlotkiem na placu budowy: co Hit Interval jedno uderzenie, ktore dodaje punkty.
/// Ta sama regula dla gracza i dla ludzi w bazie.
/// </summary>
[RequireComponent(typeof(CharacterSkills))]
public class CharacterBuilder : MonoBehaviour
{
    [Header("Work")]
    [Tooltip("Co ile sekund pada uderzenie. Animacja sama sie dopasuje.")]
    [SerializeField] private float hitInterval = 2f;
    [SerializeField] private int pointsAtFirstLevel = 10;
    [SerializeField] private int pointsPerNextLevel = 2;
    [Tooltip("W ktorej czesci animacji mlotek trafia w sciane.")]
    [SerializeField, Range(0f, 1f)] private float hitMoment = 0.4f;

    [Header("Hammer")]
    [SerializeField] private GameObject hammerPrefab;
    [SerializeField] private Vector3 hammerPosition;
    [SerializeField] private Vector3 hammerRotation;
    [Tooltip("O ile stopni zgina sie pierwszy staw palcow na trzonku. Nastepne zginaja sie proporcjonalnie.")]
    [SerializeField] private float fingerBend = 65f;
    [Tooltip("Animacja uderza dlonia wnetrzem w dol. Ten obrot stawia kciuk u gory, wiec trzonek stoi, a obuch leci w sciane.")]
    [SerializeField] private float wristTurn = -75f;
    [Tooltip("Jaka czesc obrotu robi przedramie, zeby nadgarstek sie nie skrecal.")]
    [SerializeField, Range(0f, 1f)] private float forearmShare = 0.5f;

    [Header("Hit effect")]
    [SerializeField] private ParticleSystem sparksPrefab;
    [SerializeField] private AudioClip hitSound;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 0.6f;

    private const float WristTurnTime = 0.25f;

    /// <summary>Po uderzeniu: ile punktow dodalo.</summary>
    public event Action<int> OnHit;

    private CharacterSkills skills;
    private CharacterAnimatorFacade animatorFacade;
    private GameObject hammer;
    private Transform hand;
    private Interactor interactor;
    private HandGrip grip;
    private float swing;
    private bool swinging;
    private float wristWeight;

    public ConstructionSite Site { get; private set; }
    public bool IsWorking => Site != null;
    public int Level => skills.GetLevel(SkillType.Building);
    public int PointsPerHit => pointsAtFirstLevel + (Level - 1) * pointsPerNextLevel;

    private void Awake()
    {
        skills = GetComponent<CharacterSkills>();
        animatorFacade = GetComponent<CharacterAnimatorFacade>();
        interactor = GetComponent<Interactor>();
        Animator animator = GetComponent<Animator>();
        hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        grip = new HandGrip(animator, fingerBend);
    }

    private void OnDisable() => StopWork();

    public void StartWork(ConstructionSite site)
    {
        if (site == null || Site == site) return;

        Site = site;
        swing = 0f;
        swinging = true;
        animatorFacade.SetBuilding(true, 1f / hitInterval);
        ShowHammer(true);
    }

    public void StopWork()
    {
        Site = null;
        if (!swinging) return;

        swinging = false;
        animatorFacade.SetBuilding(false, 1f / hitInterval);
        ShowHammer(false);
    }

    private void Update()
    {
        if (!IsWorking)
        {
            StopWork();
            return;
        }

        float before = swing;
        swing += Time.deltaTime / hitInterval;
        if (before < hitMoment && swing >= hitMoment) Hit();
        if (swing >= 1f) swing -= 1f;
    }

    private void LateUpdate()
    {
        wristWeight = Mathf.MoveTowards(wristWeight, swinging ? 1f : 0f, Time.deltaTime / WristTurnTime);
        if (wristWeight > 0f) TurnWrist(wristTurn * wristWeight);
        if (swinging) grip.Close();
    }

    private void TurnWrist(float degrees)
    {
        Transform forearm = hand.parent;
        Quaternion turned = Quaternion.AngleAxis(degrees, hand.up) * hand.rotation;
        forearm.rotation = Quaternion.AngleAxis(degrees * forearmShare, hand.position - forearm.position) * forearm.rotation;
        hand.rotation = turned;
    }

    private void Hit()
    {
        int points = PointsPerHit;
        PlayHitEffect(Site.GetWorkPoint(hand.position));

        bool finished = Site.Work(points, transform.position);
        skills.AddExperience(SkillType.Building, 1);
        if (finished)
        {
            StopWork();
            if (interactor != null) interactor.ClearCurrentInteractable();
        }
        OnHit?.Invoke(points);
    }

    private void PlayHitEffect(Vector3 wall)
    {
        Vector3 back = transform.position - wall;
        back.y = 0f;

        if (sparksPrefab != null)
        {
            Quaternion rotation = back.sqrMagnitude > 0.001f ? Quaternion.LookRotation(back) : transform.rotation;
            Instantiate(sparksPrefab, wall, rotation);
        }
        if (hitSound != null) AudioSource.PlayClipAtPoint(hitSound, wall, hitVolume);
    }

    private void ShowHammer(bool visible)
    {
        if (hammer == null && visible && hammerPrefab != null)
        {
            hammer = Instantiate(hammerPrefab, hand);
            hammer.transform.SetLocalPositionAndRotation(hammerPosition, Quaternion.Euler(hammerRotation));
        }
        if (hammer != null) hammer.SetActive(visible);
    }
}
