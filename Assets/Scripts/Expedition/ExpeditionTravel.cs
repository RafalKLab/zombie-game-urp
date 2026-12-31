using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Droga miedzy scenami. Osoba odchodzi, potem widac tylko jej nogi na asfalcie, a w nowej scenie kamera
/// podnosi sie za plecy i gracz dostaje sterowanie. Prefab lezy w Resources i istnieje tylko na czas drogi.
/// </summary>
public class ExpeditionTravel : MonoBehaviour
{
    private const string PrefabName = "ExpeditionTravel";
    private const int ShotPriority = 1000;
    // tyle klatek po zaladowaniu ludzie i kamera trafiaja na miejsca
    private const int SettleFrames = 4;
    private const float LoadedProgress = 0.9f;

    [SerializeField] private CinemachineCamera shotCamera;

    [Header("Black screen")]
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private CanvasGroup texts;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI detailText;
    [SerializeField, Min(0.01f)] private float fadeTime = 0.5f;
    [SerializeField, Min(0f)] private float placeTextTime = 1.8f;

    [Header("Walk")]
    [SerializeField, Min(0.1f)] private float walkSpeed = 2f;
    [Tooltip("Jak dlugo widac osobe, ktora odchodzi.")]
    [SerializeField, Min(0f)] private float leaveTime = 4f;
    [SerializeField] private float leaveFov = 45f;
    [Tooltip("Zombie blizej niz tyle od odchodzacego znikaja, zeby zaden nie stal przed kamera.")]
    [SerializeField, Min(0f)] private float hideZombiesRadius = 14f;
    [Tooltip("Najkrotszy czas ujecia na nogi. Trwa dluzej, gdy scena jeszcze sie laduje.")]
    [SerializeField, Min(0f)] private float legsTime = 3.5f;
    [Tooltip("Nogi po zaladowaniu, zanim kamera sie podniesie.")]
    [SerializeField, Min(0f)] private float arriveTime = 1.8f;
    [SerializeField, Min(0.1f)] private float riseTime = 2.2f;

    [Header("Legs camera (wzgledem idacego)")]
    [SerializeField] private Vector3 legsCamera = new(0.75f, 0.32f, -1.15f);
    [SerializeField] private Vector3 legsLookAt = new(0f, 0.24f, 0.1f);
    [SerializeField] private float legsFov = 34f;

    [Header("Road under the legs")]
    [SerializeField] private GameObject road;
    [Tooltip("Rusza sie pod nogami i wraca co dlugosc kawalka.")]
    [SerializeField] private Transform roadTiles;
    [SerializeField, Min(0.1f)] private float tileLength = 12f;

    [Header("Death")]
    [Tooltip("Ile widac cialo, zanim ekran sciemnieje.")]
    [SerializeField, Min(0f)] private float deathWait = 2.5f;
    [SerializeField, Min(0f)] private float deathTextTime = 4.5f;

    private static ExpeditionTravel instance;

    private readonly HiddenCanvases hiddenCanvases = new();
    private CharacterCore walker;
    private bool cameraAtLegs;

    /// <summary>Droga albo napad przed droga: gracz nie steruje, nie mozna zapisac ani otworzyc menu.</summary>
    public static bool IsTravelling => instance != null || RobberyScene.IsPlaying;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => instance = null;

    /// <summary>Wysyla osobe do innej sceny. Gracz przejmuje ja na miejscu. AlreadyLeft: ekran jest juz czarny i nie widac, jak odchodzi.</summary>
    public static bool Go(PlayableCharacter traveller, string scene, string placeName, float hours, bool alreadyLeft = false)
    {
        if (IsTravelling || LoadingScreenUI.IsLoading || traveller == null || GameSave.IsDying(traveller)) return false;
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"Scene {scene} is not in the build settings.");
            return false;
        }

        if (ExplorationManager.Instance != null) ExplorationManager.Instance.FinishDepartures(traveller);
        // zapis sprzed wyprawy, zanim zacznie sie droga
        if (SceneManager.GetActiveScene().name == GameSave.FirstScene) GameSave.AutoSave();
        Create().StartCoroutine(instance.TravelRoutine(traveller, scene, placeName, hours, alreadyLeft));
        return true;
    }

    /// <summary>Gracz zginal poza domem i nikogo wiecej tu nie ma. Dalej gra ktos z tych, ktorzy zostali w domu.</summary>
    public static void PlayerDied(string personName, string homeScene)
    {
        if (IsTravelling || LoadingScreenUI.IsLoading) return;

        if (ExplorationManager.Instance != null) ExplorationManager.Instance.Close();
        Create().StartCoroutine(instance.DeathRoutine(personName, homeScene));
    }

    private static ExpeditionTravel Create()
    {
        instance = Instantiate(Resources.Load<ExpeditionTravel>(PrefabName));
        DontDestroyOnLoad(instance.gameObject);
        return instance;
    }

    private void Awake()
    {
        blackScreen.alpha = 0f;
        texts.alpha = 0f;
        road.SetActive(false);
        shotCamera.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (!cameraAtLegs || walker == null) return;

        Transform person = walker.transform;
        shotCamera.transform.position = person.TransformPoint(legsCamera);
        shotCamera.transform.LookAt(person.TransformPoint(legsLookAt));
    }

    private IEnumerator TravelRoutine(PlayableCharacter traveller, string scene, string placeName, float hours, bool alreadyLeft)
    {
        if (alreadyLeft) blackScreen.alpha = 1f;
        GameInput.Instance.SetEnabled(false);
        hiddenCanvases.Hide();
        traveller.GetComponent<AiTarget>().IsHidden = true;
        // od razu, bo zombie, ktory juz goni, moze zabic te osobe, zanim ekran sciemnieje
        PersonData data = GameSave.SendPerson(traveller, scene, hours);
        yield return Fade(blackScreen, 1f);

        // stan tej sceny jest juz zapamietany, a na ekranie idzie dubler
        foreach (Renderer part in traveller.GetComponentsInChildren<Renderer>()) part.enabled = false;

        TravelPoint point = FindFirstObjectByType<TravelPoint>();
        walker = CharacterSpawner.Create(traveller.GetCharacterCore().GetCharacterSO(), point != null ? point.Departure.position : traveller.transform.position);
        AiTarget walkerTarget = walker.GetComponent<AiTarget>();
        walkerTarget.SetFaction(Faction.Player);
        walkerTarget.IsHidden = true;
        PersonState.RestoreWeapons(walker, data);
        walker.SetDirectControl(true);

        CutToShotCamera();
        if (point != null && !alreadyLeft) yield return LeaveShot(point);

        MoveToRoad();
        AsyncOperation loading = SceneManager.LoadSceneAsync(scene);
        loading.allowSceneActivation = false;
        yield return LegsShot(loading);

        yield return ShowTexts(placeName, HoursText(hours));
        float textUntil = Time.unscaledTime + placeTextTime;
        yield return FinishLoading(loading);
        while (Time.unscaledTime < textUntil) yield return null;
        yield return Fade(texts, 0f);

        yield return ArriveShot();
        Finish();
    }

    private IEnumerator LeaveShot(TravelPoint point)
    {
        walker.transform.rotation = point.Departure.rotation;
        cameraAtLegs = false;
        HideZombiesNear(point.Departure.position);
        shotCamera.Lens.FieldOfView = leaveFov;
        shotCamera.transform.position = point.DepartureCamera.position;

        Coroutine fade = StartCoroutine(Fade(blackScreen, 0f));
        for (float time = 0f; time < leaveTime; time += Time.deltaTime)
        {
            walker.DirectMove(walker.transform.forward * walkSpeed);
            shotCamera.transform.LookAt(walker.transform.position + Vector3.up);
            yield return null;
        }
        yield return fade;
        yield return WalkWhile(Fade(blackScreen, 1f));
    }

    // stan sceny jest juz zapamietany i zaraz zniknie, wiec nie trzeba ich przywracac
    private void HideZombiesNear(Vector3 place)
    {
        foreach (ZombieAi zombie in FindObjectsByType<ZombieAi>(FindObjectsSortMode.None))
            if (Vector3.Distance(zombie.transform.position, place) < hideZombiesRadius) zombie.gameObject.SetActive(false);
    }

    private IEnumerator WalkWhile(IEnumerator routine)
    {
        while (routine.MoveNext())
        {
            walker.DirectMove(walker.transform.forward * walkSpeed);
            yield return routine.Current;
        }
    }

    // droga stoi wysoko nad scena, zeby nic nie rzucalo na nia cienia
    private void MoveToRoad()
    {
        walker.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;
        walker.GetComponent<CharacterAi>().enabled = false;
        walker.enabled = false;
        road.SetActive(true);
        walker.transform.SetPositionAndRotation(road.transform.position, road.transform.rotation);
        walker.GetComponent<CharacterAnimatorFacade>().SetWalkInPlace(walkSpeed);
        shotCamera.Lens.FieldOfView = legsFov;
        cameraAtLegs = true;
    }

    private IEnumerator LegsShot(AsyncOperation loading)
    {
        Coroutine fade = StartCoroutine(Fade(blackScreen, 0f));
        for (float time = 0f; time < legsTime || loading.progress < LoadedProgress; time += Time.deltaTime)
        {
            ScrollRoad();
            yield return null;
        }
        yield return fade;

        IEnumerator fadeOut = Fade(blackScreen, 1f);
        while (fadeOut.MoveNext())
        {
            ScrollRoad();
            yield return null;
        }
    }

    private void ScrollRoad()
    {
        float z = Mathf.Repeat(roadTiles.localPosition.z - walkSpeed * Time.deltaTime, tileLength);
        roadTiles.localPosition = new Vector3(0f, 0f, z);
    }

    private IEnumerator ArriveShot()
    {
        PlayableCharacter traveller = CommunityManager.Instance.SavedPlayer;
        DirectPlayerController controller = FindFirstObjectByType<DirectPlayerController>();
        AiTarget target = traveller.GetComponent<AiTarget>();
        target.IsHidden = true;
        walker = traveller.GetCharacterCore();
        shotCamera.Lens.FieldOfView = legsFov;
        cameraAtLegs = true;
        controller.AutoWalk = true;
        yield return Fade(blackScreen, 0f);
        yield return new WaitForSeconds(arriveTime);

        // kamera gry stoi juz za plecami, wiec wystarczy do niej przejsc
        CinemachineBrain brain = FindFirstObjectByType<CinemachineBrain>();
        CinemachineBlendDefinition normalBlend = brain.DefaultBlend;
        brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, riseTime);
        shotCamera.Priority = -1;
        yield return new WaitForSeconds(riseTime);

        brain.DefaultBlend = normalBlend;
        controller.AutoWalk = false;
        target.IsHidden = false;
    }

    private IEnumerator DeathRoutine(string personName, string homeScene)
    {
        // otwarte menu pozwoliloby w tym czasie wczytac inna gre
        PauseMenuUI.CloseForDeath();
        GameInput.Instance.SetEnabled(false);
        yield return new WaitForSeconds(deathWait);

        yield return Fade(blackScreen, 1f);
        PersonData next = GameSave.TakeOverSomeoneIn(homeScene);
        string nextName = next != null ? GameCatalogSO.Find<CharacterSO>(next.character).characterName : null;
        yield return ShowTexts("You died", next != null
            ? $"{personName} is dead. The body and everything on it stays there.\nYou are now {nextName}{(next.arriving ? ", just back from exploring" : "")}."
            : $"{personName} is dead. Nobody is left at home.");
        yield return new WaitForSeconds(deathTextTime);

        if (next == null)
        {
            GameSave.GoToMainMenu();
            while (LoadingScreenUI.IsLoading) yield return null;
            Destroy(gameObject);
            yield break;
        }

        yield return FinishLoading(SceneManager.LoadSceneAsync(homeScene));
        yield return Fade(texts, 0f);
        yield return Fade(blackScreen, 0f);
        Finish();
    }

    private IEnumerator FinishLoading(AsyncOperation loading)
    {
        hiddenCanvases.Forget();
        cameraAtLegs = false;
        loading.allowSceneActivation = true;
        while (!loading.isDone) yield return null;

        road.SetActive(false);
        GameInput.Instance.SetEnabled(false);
        hiddenCanvases.Hide();
        for (int i = 0; i < SettleFrames; i++) yield return null;
    }

    private void Finish()
    {
        hiddenCanvases.Show();
        GameInput.Instance.SetEnabled(true);
        instance = null;
        // w sklepie nie, zeby zostal zapis sprzed wyprawy
        if (SceneManager.GetActiveScene().name == GameSave.FirstScene) AutoSaver.Request();
        Destroy(gameObject);
    }

    private void CutToShotCamera()
    {
        FindFirstObjectByType<CinemachineBrain>().DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
        shotCamera.gameObject.SetActive(true);
        shotCamera.Priority = ShotPriority;
    }

    private IEnumerator ShowTexts(string title, string detail)
    {
        titleText.text = title;
        detailText.text = detail;
        yield return Fade(texts, 1f);
    }

    private static string HoursText(float hours) => Mathf.Approximately(hours, 1f) ? "1 hour later" : $"{hours:0.#} hours later";

    private IEnumerator Fade(CanvasGroup group, float target)
    {
        while (!Mathf.Approximately(group.alpha, target))
        {
            // ograniczony krok, zeby dluga klatka po ladowaniu nie zjadla efektu
            group.alpha = Mathf.MoveTowards(group.alpha, target, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime);
            yield return null;
        }
    }
}
