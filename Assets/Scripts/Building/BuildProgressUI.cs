using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Pasek postepu budowy, przy ktorej stoi gracz, z punktami za ostatnie uderzenie.</summary>
public class BuildProgressUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI pointsText;
    [SerializeField] private TextMeshProUGUI skillText;
    [SerializeField] private TextMeshProUGUI hitText;
    [SerializeField] private RectTransform fill;

    [SerializeField] private float fadeSpeed = 6f;
    [SerializeField] private float hitTextTime = 0.9f;
    [SerializeField] private float hitTextRise = 40f;
    [Tooltip("Jak dlugo widac gotowa budowe albo nowy poziom.")]
    [SerializeField] private float messageTime = 2.5f;

    private PlayableCharacter character;
    private Interactor interactor;
    private CharacterBuilder builder;
    private CharacterSkills skills;
    private ConstructionSite lastSite;

    private Vector2 hitTextHome;
    private float lastHit = float.NegativeInfinity;
    private float messageUntil;
    private float finishedUntil;
    private float shownFill;

    private void Awake()
    {
        hitTextHome = hitText.rectTransform.anchoredPosition;
        hitText.alpha = 0f;
        canvasGroup.alpha = 0f;
        RoomArea.OnClutterBroken += ShowRoom;
    }

    private void OnDestroy()
    {
        RoomArea.OnClutterBroken -= ShowRoom;
        SetCharacter(null);
    }

    private void ShowRoom(RoomArea room)
    {
        int cleared = room.ClutterTotal - room.ClutterLeft;
        SetFill((float)cleared / room.ClutterTotal);
        nameText.text = room.DisplayName;
        pointsText.text = $"Cleared {cleared} / {room.ClutterTotal}";
        skillText.text = room.IsClear ? "Ready to build. Choose a room at the map table" : "Break the rest of the old furniture";
        finishedUntil = Time.time + messageTime;
    }

    private void Update()
    {
        PlayableCharacter active = ActiveCharacterManager.Instance != null
            ? ActiveCharacterManager.Instance.GetActivePlayableCharacter()
            : null;
        if (active != character) SetCharacter(active);

        ConstructionSite site = builder == null ? null
            : builder.IsWorking ? builder.Site
            : interactor.GetCurrentInteractable() as ConstructionSite;

        // plac budowy znika po ostatnim uderzeniu, takze gdy zadal je ktos z osady
        if (site == null && !ReferenceEquals(lastSite, null) && lastSite == null)
        {
            if (canvasGroup.alpha > 0f && lastSite.BuildPoints >= lastSite.RequiredPoints) ShowFinished();
            lastSite = null;
        }

        bool visible = UiEventsManager.Instance.IsGameplayUi() && (site != null || Time.time < finishedUntil);
        canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, visible ? 1f : 0f, fadeSpeed * Time.deltaTime);

        if (site != null) ShowSite(site);
        AnimateHitText();
    }

    private void ShowSite(ConstructionSite site)
    {
        float progress = site.RequiredPoints > 0 ? (float)site.BuildPoints / site.RequiredPoints : 0f;
        shownFill = site == lastSite
            ? Mathf.Lerp(shownFill, progress, 1f - Mathf.Exp(-12f * Time.deltaTime))
            : progress;
        lastSite = site;
        finishedUntil = 0f;

        SetFill(shownFill);
        nameText.text = site.DisplayName;
        pointsText.text = $"{site.BuildPoints} / {site.RequiredPoints}";
        if (Time.time >= messageUntil) skillText.text = GetSkillLabel() + (builder.IsWorking ? $"   {Interactable.InteractKeyLabel} - stop" : "");
    }

    private string GetSkillLabel() => $"Building level {builder.Level}   +{builder.PointsPerHit} per hit";

    private void SetFill(float value) => fill.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);

    private void AnimateHitText()
    {
        float age = (Time.time - lastHit) / hitTextTime;
        hitText.alpha = Mathf.Clamp01(1f - age);
        hitText.rectTransform.anchoredPosition = hitTextHome + Vector2.up * (hitTextRise * Mathf.Clamp01(age));
    }

    private void SetCharacter(PlayableCharacter newCharacter)
    {
        if (builder != null) builder.OnHit -= Builder_OnHit;
        if (skills != null) skills.OnLevelUp -= Skills_OnLevelUp;

        character = newCharacter;
        interactor = character != null ? character.GetComponent<Interactor>() : null;
        builder = character != null ? character.GetComponent<CharacterBuilder>() : null;
        skills = character != null ? character.GetComponent<CharacterSkills>() : null;
        lastSite = null;

        if (builder != null) builder.OnHit += Builder_OnHit;
        if (skills != null) skills.OnLevelUp += Skills_OnLevelUp;
    }

    private void Builder_OnHit(int points)
    {
        hitText.text = $"+{points}";
        lastHit = Time.time;
    }

    private void ShowFinished()
    {
        SetFill(1f);
        pointsText.text = "Finished!";
        if (Time.time >= messageUntil) skillText.text = GetSkillLabel();
        finishedUntil = Time.time + messageTime;
    }

    private void Skills_OnLevelUp(SkillType type, int level)
    {
        if (type != SkillType.Building) return;

        skillText.text = $"Building level {level}!   Now +{builder.PointsPerHit} per hit";
        messageUntil = Time.time + messageTime;
    }
}
