using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jeden pasek powiadomienia: ikona, nazwa, ilosc.</summary>
public class ItemNotificationEntryUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image icon;
    [SerializeField] private Image accent;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI detailText;
    [SerializeField] private TextMeshProUGUI amountText;

    [Header("Colors")]
    [SerializeField] private Color pickedUpColor = new Color(0.55f, 0.78f, 0.36f);
    [SerializeField] private Color droppedColor = new Color(0.9f, 0.45f, 0.25f);
    [SerializeField] private Color storedColor = new Color(0.93f, 0.7f, 0.3f);

    [Header("Animation")]
    [SerializeField] private float stayTime = 3f;
    [SerializeField] private float fadeTime = 0.35f;
    [SerializeField] private float slideDistance = 120f;
    [SerializeField] private float moveSpeed = 14f;

    private RectTransform rect;
    private int amount;
    private float shownFor;
    private float hideAt;
    private float pulse;
    private float height;

    public ItemDefinitionSO Item { get; private set; }
    public ItemNotificationType Type { get; private set; }
    public bool IsFinished => Time.time >= hideAt + fadeTime;
    public bool IsFading => Time.time >= hideAt;
    public float Height => rect.rect.height;

    public void Init(ItemDefinitionSO item, ItemNotificationType type, float startHeight)
    {
        rect = (RectTransform)transform;
        Item = item;
        Type = type;
        height = startHeight;

        icon.sprite = item.UiIcon;
        icon.enabled = icon.sprite != null;
        nameText.text = item.displayName;

        Color color = type switch
        {
            ItemNotificationType.DroppedNoSpace => droppedColor,
            ItemNotificationType.StoredInBase => storedColor,
            _ => pickedUpColor,
        };
        accent.color = color;
        amountText.color = color;
    }

    public void Add(int added, int totalInBag)
    {
        amount += added;
        hideAt = Time.time + stayTime;
        pulse = 1f;

        amountText.text = Type == ItemNotificationType.PickedUp ? $"+{amount}" : amount.ToString();
        detailText.text = Type switch
        {
            ItemNotificationType.DroppedNoSpace => "Bag full - left on the ground",
            ItemNotificationType.StoredInBase => "Moved to base storage",
            // bron, ktora od razu trafila na swoje miejsce, nie lezy w plecaku
            _ => totalInBag == 0 && Item is WeaponItemSO ? "Equipped" : $"In bag: {totalInBag}",
        };
    }

    public void Animate(float targetHeight)
    {
        shownFor += Time.deltaTime;
        height = Mathf.Lerp(height, targetHeight, 1f - Mathf.Exp(-moveSpeed * Time.deltaTime));
        pulse = Mathf.MoveTowards(pulse, 0f, Time.deltaTime * 4f);

        float appear = Mathf.SmoothStep(0f, 1f, shownFor / fadeTime);
        float vanish = Mathf.Clamp01((Time.time - hideAt) / fadeTime);

        canvasGroup.alpha = appear * (1f - vanish);
        rect.anchoredPosition = new Vector2((1f - appear) * slideDistance, height);
        amountText.transform.localScale = Vector3.one * (1f + 0.35f * pulse);
    }
}
