using System.Collections;
using UnityEngine;

/// <summary>Cialo kogos z osady. Lezy tam, gdzie zginal, razem ze wszystkim, co niosl, i mozna je przeszukac pod E.</summary>
public class FallenPerson : MonoBehaviour, IInteractableAction
{
    // bron znika z reki dopiero, gdy cialo juz lezy
    private const float FallTime = 1.5f;
    // dalej niz koniec animacji upadku, wiec cialo od razu lezy
    private const float FallFinished = 60f;

    private CharacterCore core;
    private bool searchable;
    private bool turnOutOfWalls;

    public int Priority => 0;
    public bool IsDepleted => false;

    public static void Mark(CharacterCore core) => core.StartCoroutine(Add(core).LetFall());

    /// <summary>Cialo z zapisu gry.</summary>
    public static void Restore(PersonData data)
    {
        CharacterSO character = GameCatalogSO.Find<CharacterSO>(data.character);
        CharacterCore core = character != null ? CharacterSpawner.Create(character, data.position) : null;
        if (core == null) return;

        core.GetComponent<AiTarget>().SetFaction(Faction.Player);
        InventoryState.Restore(core.inventory, data.inventory);
        PersonState.RestoreWeapons(core, data);
        if (core.GetComponent<CharacterAnimatorFacade>().HasPose(data.lyingPose)) core.KillLying(data.lyingPose);
        else if (data.fellBack) core.KillByHeadshot(FallFinished);
        else core.KillByStealth(FallFinished);
        core.transform.SetPositionAndRotation(data.position, Quaternion.Euler(0f, data.yaw, 0f));
        FallenPerson fallen = Add(core);
        fallen.turnOutOfWalls = true;
        fallen.MakeSearchable();
    }

    public PersonData Capture()
    {
        PersonData data = PersonState.CaptureBelongings(core);
        data.position = transform.position;
        data.yaw = transform.eulerAngles.y;
        data.fellBack = core.FellBack;
        data.lyingPose = core.GetComponent<CharacterAnimatorFacade>().CurrentPose;
        return data;
    }

    private static FallenPerson Add(CharacterCore core)
    {
        FallenPerson fallen = core.gameObject.AddComponent<FallenPerson>();
        fallen.core = core;
        core.GetComponent<Interactable>().AddAction(fallen);
        return fallen;
    }

    private IEnumerator LetFall()
    {
        yield return new WaitForSeconds(FallTime);
        MakeSearchable();
    }

    private void MakeSearchable()
    {
        core.PutWeaponsInBackpack();
        searchable = true;
        StartCoroutine(MoveAreaToBody());
    }

    /// <summary>Pudelko pod E stoi tam, gdzie postac stala. Lezace cialo jest obok, a na starym miejscu moga lezec inne rzeczy.</summary>
    private IEnumerator MoveAreaToBody()
    {
        // tyle cialo jeszcze sie uklada
        const float SettleTime = 2f;
        const float Height = 0.5f;

        Animator animator = core.GetComponentInChildren<Animator>();
        BoxCollider area = null;
        foreach (BoxCollider box in core.GetComponentsInChildren<BoxCollider>())
            if (box.gameObject.layer == LayerMask.NameToLayer("Interactable")) area = box;
        if (animator == null || area == null) yield break;

        Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
        Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        if (turnOutOfWalls)
        {
            // tyle klatek, az kosci beda w pozie lezacej
            for (int i = 0; i < 3; i++) yield return null;
            TurnOutOfWalls(head, hips);
        }
        for (float time = 0f; time < SettleTime; time += Time.deltaTime)
        {
            yield return null;
            Vector3 along = head.position - hips.position;
            along.y = 0f;
            // jeszcze stoi
            if (along.magnitude < 0.3f) continue;

            Vector3 middle = (head.position + hips.position) / 2f;
            middle.y = core.transform.position.y + Height / 2f;
            area.transform.SetPositionAndRotation(middle, Quaternion.LookRotation(along));
            area.transform.localScale = new Vector3(0.7f, Height, along.magnitude + 0.4f);
        }
    }

    /// <summary>Przy scianie cialo moglo lezec w srodku niej. Obraca je wokol miejsca, w ktorym osoba stala. Tylko po wczytaniu, wiec nikt tego nie widzi.</summary>
    private void TurnOutOfWalls(Transform head, Transform hips)
    {
        const int Turns = 12;
        Vector3 pivot = core.transform.position;
        for (int i = 0; i < Turns; i++)
        {
            // na zmiane w lewo i w prawo, coraz dalej
            float angle = (i + 1) / 2 * (i % 2 == 0 ? 1f : -1f) * 360f / Turns;
            Quaternion turn = Quaternion.AngleAxis(angle, Vector3.up);
            if (!IsFree(pivot, pivot + turn * (hips.position - pivot)) || !IsFree(pivot, pivot + turn * (head.position - pivot))) continue;

            core.transform.rotation = turn * core.transform.rotation;
            return;
        }
    }

    private static bool IsFree(Vector3 from, Vector3 to)
    {
        const float Height = 0.45f;
        const float Radius = 0.15f;
        from.y = to.y = from.y + Height;
        Vector3 way = to - from;
        foreach (RaycastHit hit in Physics.SphereCastAll(from, Radius, way.normalized, way.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            if (hit.collider.GetComponentInParent<AiTarget>() == null) return false;
        return true;
    }

    public bool CanExecute(Interactor interactor) => searchable && interactor != null && interactor.Character != core;

    public bool Execute(Interactor interactor)
    {
        if (!CanExecute(interactor) || UiEventsManager.Instance == null) return false;

        UiEventsManager.Instance.RequestOpenStorage(core.inventory, core.GetCharacterSO().characterName);
        return true;
    }

    public string GetExecutePrompt(Interactor interactor) => $"Search {core.GetCharacterSO().characterName}";
}
