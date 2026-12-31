using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

/// <summary>
/// Napad przy wyjsciu ze sklepu, raz w calej grze. Napastnik kaze rzucic torby. Kto ma Glocka z nabojem, moze go zastrzelic,
/// gdy ten sie schyla. Wszystkie miejsca sa liczone od punktu odejscia (TravelPoint.Departure): Z to kierunek do domu.
/// </summary>
public class RobberyScene : MonoBehaviour
{
    private const int ShotPriority = 1000;
    // tyle klatek kamera gry staje za plecami
    private const int SettleFrames = 3;

    private const string PickUpState = "Robbery Pick Up";
    private const string CockyState = "Robbery Cocky";

    [SerializeField] private TravelPoint travelPoint;
    [SerializeField] private CinemachineCamera shotCamera;
    [SerializeField] private RobberyUI ui;
    [SerializeField] private AudioSource sound;

    [Header("Robber")]
    [SerializeField] private CharacterSO robberCharacter;
    [SerializeField] private WeaponItemSO rifle;
    [SerializeField] private WeaponItemSO knife;
    [SerializeField] private WeaponAmmoItemSO rifleAmmo;
    [SerializeField, Min(0)] private int rifleAmmoAmount = 60;
    [SerializeField] private ItemDefinitionSO food;
    [SerializeField, Min(0)] private int foodAmount = 3;

    [Header("Effects")]
    [SerializeField] private MeleeEffectsSO effects;
    [SerializeField] private AudioClip cockSound;
    [SerializeField] private AudioClip bagSound;

    [Header("Places (od punktu odejscia)")]
    [Tooltip("Czeka tu, zanim wejdzie w kadr.")]
    [SerializeField] private Vector3 waitingPlace = new(-3f, 0f, -5f);
    [SerializeField] private Vector3 robberPlace = new(-0.25f, 0f, 0.4f);
    [SerializeField] private Vector3 bagPlace = new(-0.05f, 0f, 3.35f);
    [SerializeField] private Vector3 secondBagPlace = new(0.4f, 0f, 3.6f);
    [Tooltip("Tu podchodzi po torby.")]
    [SerializeField] private Vector3 pickUpPlace = new(0.25f, 0f, 2.68f);
    [Tooltip("Nasz czlowiek po rzuceniu toreb.")]
    [SerializeField] private Vector3 heroStepBack = new(0f, 0f, 5.2f);
    [Tooltip("W te strone odchodzi z torbami.")]
    [SerializeField] private Vector3 forest = new(-9f, 0f, -1f);

    [Header("Time")]
    [SerializeField, Min(0.1f)] private float walkSpeed = 2f;
    [SerializeField, Min(0f)] private float walkBeforeRobbery = 2.4f;
    [Tooltip("Ile prawdziwych sekund jest na strzal.")]
    [SerializeField, Min(0.1f)] private float shootTime = 3f;
    [SerializeField, Range(0.02f, 1f)] private float slowMotion = 0.14f;
    [SerializeField, Min(0.01f)] private float fadeTime = 0.5f;

    private static RobberyScene playing;

    private readonly HiddenCanvases canvases = new();
    private readonly List<DroppedItemStack> bags = new();
    private readonly List<ZombieAi> hiddenZombies = new();
    private readonly List<ZombieAi> heldZombies = new();

    private PlayableCharacter traveller;
    private CharacterCore hero;
    private CharacterCore robber;
    private CharacterAnimatorFacade heroAnimator;
    private CharacterAnimatorFacade robberAnimator;
    private DirectPlayerController controller;
    private CinemachineBrain brain;
    private CinemachineBlendDefinition normalBlend;

    private HeadLook heroHead;
    private HeadLook robberHead;

    private Vector3 heroVelocity;
    private Vector3 robberVelocity;
    private Vector3 heroLook;
    private Vector3 robberLook;

    private Func<Vector3> cameraPosition;
    private Func<Vector3> cameraTarget;

    public static bool IsPlaying => playing != null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => playing = null;

    private void Awake()
    {
        shotCamera.gameObject.SetActive(false);
        ui.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (playing != this) return;

        playing = null;
        Time.timeScale = 1f;
    }

    /// <summary>Kto niesie co najmniej jedna torbe, ten zostanie napadniety. Tylko raz.</summary>
    public bool CanStart(PlayableCharacter person) =>
        !IsPlaying && !ExpeditionTravel.IsTravelling && GameSave.Robbery.outcome == RobberyOutcome.None
        && person != null && !GameSave.IsDying(person) && FindBags(person.GetCharacterCore()).Count > 0;

    /// <summary>GoHome wola sie po napadzie, w ktorym gracz oddal torby. Ekran jest wtedy czarny.</summary>
    public void Play(PlayableCharacter person, Action goHome)
    {
        if (!CanStart(person)) return;

        playing = this;
        traveller = person;
        hero = person.GetCharacterCore();
        heroAnimator = hero.GetComponent<CharacterAnimatorFacade>();
        StartCoroutine(SceneRoutine(goHome));
    }

    private static List<ItemStack> FindBags(CharacterCore person) =>
        person.inventory.GetHugeSlots().Where(stack => stack != null && stack.definition is ResourceItemSO).ToList();

    // ===== Przebieg =====

    private IEnumerator SceneRoutine(Action goHome)
    {
        yield return Prepare();
        bool oneBag = FindBags(hero).Count == 1;
        bool canShoot = hero.HasPistolWithRound();

        yield return WalkAway();
        yield return Stopped(oneBag);
        yield return DropBags(oneBag);

        bool shot = false;
        yield return ComeForBags(canShoot, pressed => shot = pressed);
        if (shot)
        {
            yield return ShootRobber();
            yield return GiveControlBack();
            yield break;
        }

        yield return TakeBags();
        yield return LeaveWithoutBags(goHome);
    }

    private IEnumerator Prepare()
    {
        GameInput.Instance.SetEnabled(false);
        // napad zaczyna sie w srodku klatki sterowania graczem
        yield return null;
        canvases.Hide(ui.transform);
        ui.gameObject.SetActive(true);
        ui.Clear();
        hero.GetComponent<AiTarget>().IsHidden = true;
        controller = FindFirstObjectByType<DirectPlayerController>();
        controller.SetScene(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // zegar stoi, zeby polnoc i glod nie trafily w srodek scenki
        DayNightManager.Instance.enabled = false;
        if (hero.IsMeleeInHand) hero.HideMelee();
        StopZombies();
        yield return Fade(1f);

        if (hero.IsMeleeChanging) hero.ForceFinishMeleeChange(false);
        HideZombiesNearby();
        Place(hero, Vector3.zero, Vector3.forward);
        CreateRobber();
        // postac musi przejsc przez Start, zanim wezmie bron do reki
        yield return null;
        yield return null;
        robber.SetDirectControl(true);
        robber.GetComponent<CharacterAi>().enabled = false;
        robber.PrepareWeapon();
        ShowRobber(false);

        brain = FindFirstObjectByType<CinemachineBrain>();
        normalBlend = brain.DefaultBlend;
        brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
        shotCamera.gameObject.SetActive(true);
        shotCamera.Priority = ShotPriority;
        ui.ShowBars(true);
    }

    private void CreateRobber()
    {
        robber = CharacterSpawner.Create(robberCharacter, World(waitingPlace));
        robberAnimator = robber.GetComponent<CharacterAnimatorFacade>();
        heroHead = hero.gameObject.AddComponent<HeadLook>();
        robberHead = robber.gameObject.AddComponent<HeadLook>();
        AiTarget target = robber.GetComponent<AiTarget>();
        target.SetFaction(Faction.Player);
        target.IsHidden = true;

        InventoryState.Restore(robber.inventory, new InventoryData());
        robber.RestoreWeapons(rifle, rifle.weaponTypeSO.magazineCapacity, knife);
        robber.inventory.TryAdd(rifleAmmo, rifleAmmoAmount);
        robber.inventory.TryAdd(food, foodAmount);
    }

    private IEnumerator WalkAway()
    {
        SetCamera(() => travelPoint.DepartureCamera.position, () => hero.transform.position + Vector3.up, 45f);
        heroVelocity = Direction(Vector3.forward) * walkSpeed;
        StartCoroutine(Fade(0f));
        yield return new WaitForSeconds(walkBeforeRobbery - 0.6f);

        sound.PlayOneShot(cockSound);
        yield return new WaitForSeconds(0.6f);
        ui.Say("Hey! Don't move.");
        heroVelocity = Vector3.zero;
        yield return new WaitForSeconds(0.9f);
    }

    private IEnumerator Stopped(bool oneBag)
    {
        // zza ramienia napastnika: lufa i nasz czlowiek, ktory sie odwraca
        Place(robber, robberPlace, Vector3.forward);
        ShowRobber(true);
        SetCamera(() => robber.transform.TransformPoint(0.95f, 1.62f, -1.1f), () => hero.transform.position + Vector3.up * 1.2f + Direction(new Vector3(0.35f, 0f, 0f)), 42f);
        // najpierw sama glowa, potem reszta
        heroHead.LookAt(FaceOf(robber));
        robberHead.LookAt(FaceOf(hero));
        yield return new WaitForSeconds(0.5f);
        heroLook = Direction(Vector3.back);
        yield return new WaitForSeconds(1.7f);

        // twarz
        ui.Say(oneBag ? "Drop the bag. Now." : "Drop the bags. Now.");
        robber.DisableAim();
        robberAnimator.PlayMeleeState(CockyState, 0.2f, 1f, 0.2f);
        Transform head = HeadOf(robber);
        SetCamera(() => robber.transform.TransformPoint(0.3f, 1.42f, 1.15f), () => head.position + Vector3.up * 0.05f, 30f);
        yield return new WaitForSeconds(2.3f);
        ui.Say("");
    }

    private IEnumerator DropBags(bool oneBag)
    {
        // zza plecow gracza, znow pod lufa
        robberAnimator.EndMeleeState(false, 0.15f);
        robber.EnableAim();
        SetCamera(() => hero.transform.TransformPoint(-0.85f, 1.6f, -1.3f), () => robber.transform.position + Vector3.up * 1.2f, 42f);
        yield return new WaitForSeconds(0.4f);

        ui.ShowPrompt(oneBag ? "Drop the bag" : "Drop the bags", false);
        while (!Pressed()) yield return null;
        ui.HidePrompt();

        // sam asfalt, na ktory spadaja torby. Nasz czlowiek czeka dalej, zeby w kadrze nie bylo butow ani cienia
        Place(hero, heroStepBack + Vector3.forward * 2f, Vector3.back);
        Vector3 middle = (bagPlace + secondBagPlace) / 2f;
        SetCamera(() => World(middle + new Vector3(1.45f, 1.5f, 0.1f)), () => World(middle), 42f);
        TakeBagsOut();
        yield return new WaitForSeconds(0.25f);
        for (int i = 0; i < bags.Count; i++)
        {
            StartCoroutine(Fall(bags[i], World(i == 0 ? bagPlace : secondBagPlace), i == 0 ? 18f : -35f));
            yield return new WaitForSeconds(0.45f);
        }
        yield return new WaitForSeconds(0.9f);
    }

    private IEnumerator ComeForBags(bool canShoot, Action<bool> done)
    {
        // nisko przy torbach
        robber.DisableAim();
        Place(hero, heroStepBack, Vector3.back);
        SetCamera(() => World(new Vector3(1.75f, 0.4f, 4.75f)), () => robber.transform.position + Vector3.up * 0.85f, 48f);
        yield return Walk(robber, robberAnimator, pickUpPlace, velocity => robberVelocity = velocity, look => robberLook = look);
        robberLook = Direction(Vector3.forward);
        robberHead.LookAt(() => World(bagPlace));
        yield return new WaitForSeconds(0.35f);
        robberHead.Stop();

        robberAnimator.PlayMeleeState(PickUpState, 0.7f, 1.3f, 0.25f);
        yield return new WaitForSeconds(0.6f);
        if (!canShoot)
        {
            done(false);
            yield break;
        }

        Time.timeScale = slowMotion;
        ui.ShowPrompt("Shoot", true);
        // klawisz z poprzedniej podpowiedzi nie moze wystrzelic
        yield return null;
        bool pressed = false;
        for (float left = shootTime; left > 0f && !pressed; left -= Time.unscaledDeltaTime)
        {
            ui.SetTimeLeft(left / shootTime);
            pressed = Pressed();
            yield return null;
        }
        ui.HidePrompt();
        Time.timeScale = 1f;
        done(pressed);
    }

    private IEnumerator ShootRobber()
    {
        // z prawej strony: reka siega za plecy
        SetCamera(() => hero.transform.TransformPoint(1.5f, 1.15f, 1.0f), () => hero.transform.position + Vector3.up * 1.15f, 45f);
        hero.EquipLoadedPistol();
        hero.DrawRanged();
        for (float waited = 0f; !(hero.IsRangedInHand && !hero.IsRangedChanging) && waited < 1.5f; waited += Time.deltaTime) yield return null;
        hero.FinishRangedChange(true);
        yield return new WaitForSeconds(0.1f);
        hero.EnableAim();
        yield return new WaitForSeconds(0.45f);

        // z boku: napastnik podnosi glowe i widzi wycelowana lufe
        robberAnimator.EndMeleeState(false, 0.3f);
        robberHead.LookAt(FaceOf(hero));
        SetCamera(() => World(new Vector3(3.7f, 1.35f, 3.5f)), () => World(new Vector3(0.1f, 1.0f, 3.65f)), 50f);
        yield return new WaitForSeconds(0.75f);

        Vector3 head = HeadOf(robber).position + Vector3.up * 0.1f;
        Vector3 direction = hero.ShootAt(head);
        effects.PlayBulletHit(head, direction, 1.5f);
        effects.PlayBlood(head, direction, 1.6f);
        GameSave.Robbery.outcome = RobberyOutcome.RobberShot;
        robberLook = Vector3.zero;
        Destroy(robberHead);
        robber.KillByHeadshot(0.45f);
        FallenPerson.Mark(robber);

        // chwila zwolnienia na sam strzal
        Time.timeScale = 0.3f;
        yield return new WaitForSecondsRealtime(0.9f);
        Time.timeScale = 1f;
        yield return new WaitForSeconds(1.3f);

        // cialo, a nad nim nasz czlowiek
        Vector3 body = HeadOf(robber).position;
        if (effects.showBlood) BloodSplat.Spawn(effects.splatPrefab, new Vector3(body.x, robber.transform.position.y, body.z), Vector3.up, 1.7f);
        ShowHiddenZombies();
        SetCamera(() => body + Direction(new Vector3(1.1f, 0.35f, -1.3f)), () => hero.transform.position + Vector3.up * 0.75f, 48f);
        yield return new WaitForSeconds(0.8f);
        hero.DisableAim();
        yield return new WaitForSeconds(1.5f);
    }

    private IEnumerator TakeBags()
    {
        // lewa dlon jest teraz przy ziemi
        yield return new WaitForSeconds(0.35f);
        Transform hand = robber.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.LeftHand);
        for (int i = 0; i < bags.Count; i++) StartCoroutine(Grab(bags[i], hand, i));
        sound.PlayOneShot(bagSound, 0.5f);
        yield return new WaitForSeconds(1.3f);

        robberAnimator.EndMeleeState(false, 0.35f);
        robberHead.LookAt(FaceOf(hero));
        yield return new WaitForSeconds(0.3f);
        Transform head = HeadOf(robber);
        SetCamera(() => robber.transform.TransformPoint(-0.35f, 1.4f, 1.3f), () => head.position, 34f);
        ui.Say("Smart choice.");
        yield return new WaitForSeconds(1.7f);
        ui.Say("");
    }

    private IEnumerator LeaveWithoutBags(Action goHome)
    {
        // odchodzi w las
        robberHead.Stop();
        SetCamera(() => World(new Vector3(1.6f, 1.75f, 6.3f)), () => robber.transform.position + Vector3.up, 45f);
        robberAnimator.SetPlayerRun(true, true, false);
        Vector3 away = World(forest) - robber.transform.position;
        away.y = 0f;
        robberLook = away.normalized;
        yield return new WaitForSeconds(0.25f);
        robberVelocity = away.normalized * walkSpeed;
        yield return new WaitForSeconds(2.6f);
        yield return Fade(1f);

        GameSave.Robbery.outcome = RobberyOutcome.BagsTaken;
        cameraPosition = null;
        heroHead.Stop();
        foreach (DroppedItemStack bag in bags) Destroy(bag.gameObject);
        Destroy(robber.gameObject);
        robber = null;
        // Destroy czeka do konca klatki, a droga zapamietuje ta scene od razu
        yield return null;

        End();
        goHome();
    }

    private IEnumerator GiveControlBack()
    {
        controller.SetScene(false);
        shotCamera.Priority = -1;
        for (int i = 0; i < SettleFrames; i++) yield return null;

        Vector3 muzzle = hero.transform.position + Vector3.up;
        End();
        // strzal bylo slychac, tylko zombie na czas scenki staly
        Noise.Make(muzzle, hero.GetWeaponTypeSO() != null ? hero.GetWeaponTypeSO().noiseRadius : 0f, hero.transform);
    }

    private void End()
    {
        playing = null;
        cameraPosition = null;
        Destroy(heroHead);
        heroLook = robberLook = heroVelocity = robberVelocity = Vector3.zero;
        shotCamera.gameObject.SetActive(false);
        brain.DefaultBlend = normalBlend;
        ui.Clear();
        ui.gameObject.SetActive(false);
        canvases.Show();
        DayNightManager.Instance.enabled = true;
        ReleaseZombies();
        hero.GetComponent<AiTarget>().IsHidden = false;
        GameInput.Instance.SetEnabled(true);
    }

    // ===== Torby =====

    // czekaja nad kadrem
    private void TakeBagsOut()
    {
        foreach (ItemStack stack in FindBags(hero))
        {
            hero.inventory.RemoveStack(stack);
            DroppedItemStack bag = ItemDropHandler.Instance.SpawnStack(stack, World(new Vector3(0f, 20f, 0f)), Quaternion.identity);
            SetColliders(bag, false);
            bags.Add(bag);
        }
    }

    // torba wisi pod dlonia, uchwytem do gory
    private static void Carry(DroppedItemStack bag, Transform hand, int index)
    {
        SetColliders(bag, false);
        StickToHand stick = bag.gameObject.AddComponent<StickToHand>();
        stick.Hand = hand;
        stick.Offset = new Vector3(0f, -0.42f, 0.16f * index);
    }

    private IEnumerator Fall(DroppedItemStack bag, Vector3 to, float yaw)
    {
        const float Height = 1.5f;
        const float Tilt = 14f;
        const float BounceTime = 0.16f;
        const float Bounce = 0.05f;

        Quaternion rest = Quaternion.Euler(0f, travelPoint.Departure.eulerAngles.y + 90f + yaw, 0f);
        float fallTime = Mathf.Sqrt(2f * Height / -Physics.gravity.y);
        for (float time = 0f; time < fallTime; time += Time.deltaTime)
        {
            float part = time / fallTime;
            bag.transform.SetPositionAndRotation(to + Vector3.up * (Height * (1f - part * part)), rest * Quaternion.Euler(Tilt, 0f, Tilt * 0.6f));
            yield return null;
        }

        // ciezka torba tylko lekko podskakuje i kladzie sie plasko
        sound.PlayOneShot(bagSound);
        for (float time = 0f; time < BounceTime; time += Time.deltaTime)
        {
            float part = time / BounceTime;
            bag.transform.SetPositionAndRotation(
                to + Vector3.up * (4f * Bounce * part * (1f - part)),
                rest * Quaternion.Slerp(Quaternion.Euler(Tilt, 0f, Tilt * 0.6f), Quaternion.identity, part));
            yield return null;
        }
        bag.transform.SetPositionAndRotation(to, rest);
        SetColliders(bag, true);
    }

    private static IEnumerator Grab(DroppedItemStack bag, Transform hand, int index)
    {
        yield return new WaitForSeconds(0.12f * index);
        Carry(bag, hand, index);
        bag.GetComponent<StickToHand>().Blend = 0.25f;
    }

    private static void SetColliders(DroppedItemStack bag, bool enabled)
    {
        foreach (Collider part in bag.GetComponentsInChildren<Collider>(true)) part.enabled = enabled;
    }

    // ===== Zombie =====

    private void StopZombies()
    {
        foreach (ZombieAi zombie in FindObjectsByType<ZombieAi>(FindObjectsSortMode.None))
        {
            if (zombie.GetComponent<Health>().IsDead) continue;

            zombie.HoldForStealth(true);
            heldZombies.Add(zombie);
        }
    }

    // zaden nie moze stac w tle i patrzec
    private void HideZombiesNearby()
    {
        const float Radius = 40f;
        foreach (ZombieAi zombie in heldZombies)
        {
            if (zombie == null || Vector3.Distance(zombie.transform.position, World(bagPlace)) > Radius) continue;

            zombie.gameObject.SetActive(false);
            hiddenZombies.Add(zombie);
        }
    }

    private void ShowHiddenZombies()
    {
        foreach (ZombieAi zombie in hiddenZombies)
            if (zombie != null) zombie.gameObject.SetActive(true);
        hiddenZombies.Clear();
    }

    private void ReleaseZombies()
    {
        ShowHiddenZombies();
        foreach (ZombieAi zombie in heldZombies)
            if (zombie != null) zombie.HoldForStealth(false);
        heldZombies.Clear();
    }

    // ===== Ruch i kamera =====

    private void Update()
    {
        if (playing != this) return;

        Drive(hero, heroVelocity, heroLook);
        Drive(robber, robberVelocity, robberLook);
    }

    private static void Drive(CharacterCore person, Vector3 velocity, Vector3 look)
    {
        const float TurnSpeed = 320f;
        if (person == null || person.IsDead) return;

        person.DirectMove(velocity);
        if (look.sqrMagnitude > 0.01f)
            person.transform.rotation = Quaternion.RotateTowards(person.transform.rotation, Quaternion.LookRotation(look), TurnSpeed * Time.deltaTime);
    }

    private IEnumerator Walk(CharacterCore person, CharacterAnimatorFacade animator, Vector3 place, Action<Vector3> setVelocity, Action<Vector3> setLook)
    {
        const float Near = 0.08f;
        const float Longest = 4f;

        animator.SetPlayerRun(true, true, false);
        for (float time = 0f; time < Longest; time += Time.deltaTime)
        {
            Vector3 to = World(place) - person.transform.position;
            to.y = 0f;
            if (to.magnitude < Near) break;

            setVelocity(to.normalized * Mathf.Min(walkSpeed, to.magnitude / 0.15f));
            setLook(to.normalized);
            yield return null;
        }
        setVelocity(Vector3.zero);
        animator.SetPlayerRun(false, false, false);
    }

    private void LateUpdate()
    {
        if (playing != this || cameraPosition == null) return;

        shotCamera.transform.position = cameraPosition();
        shotCamera.transform.LookAt(cameraTarget());
    }

    private void SetCamera(Func<Vector3> position, Func<Vector3> target, float fov)
    {
        cameraPosition = position;
        cameraTarget = target;
        shotCamera.Lens.FieldOfView = fov;
        shotCamera.PreviousStateIsValid = false;
    }

    private void Place(CharacterCore person, Vector3 place, Vector3 direction)
    {
        person.GetComponent<NavMeshAgent>().Warp(World(place));
        person.transform.rotation = Quaternion.LookRotation(Direction(direction));
    }

    private void ShowRobber(bool shown)
    {
        foreach (Renderer part in robber.GetComponentsInChildren<Renderer>()) part.forceRenderingOff = !shown;
    }

    private Vector3 World(Vector3 place) => travelPoint.Departure.TransformPoint(place);
    private Vector3 Direction(Vector3 direction) => travelPoint.Departure.TransformDirection(direction);
    private static Func<Vector3> FaceOf(CharacterCore person)
    {
        Transform head = HeadOf(person);
        return () => head.position + Vector3.up * 0.08f;
    }
    private static Transform HeadOf(CharacterCore person) => person.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.Head);

    // sterowanie gry jest wylaczone, wiec klawisze prosto z klawiatury i myszy
    private static bool Pressed() =>
        (Keyboard.current != null && (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
        || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

    private IEnumerator Fade(float target)
    {
        while (!Mathf.Approximately(ui.BlackScreen.alpha, target))
        {
            ui.BlackScreen.alpha = Mathf.MoveTowards(ui.BlackScreen.alpha, target, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime);
            yield return null;
        }
    }
}
