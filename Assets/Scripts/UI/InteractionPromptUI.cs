using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Podpowiedz interakcji na ekranie, w stylu HUD: kropka na rzeczy, na ktora patrzy gracz, a obok klawisz i nazwa akcji.
/// Przy kilku akcjach pokazuje liste z numerami.
/// </summary>
public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform root;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private RectTransform rowsParent;
    [Tooltip("Pierwszy wiersz, reszta to jego kopie.")]
    [SerializeField] private InteractionPromptRowUI row;

    [SerializeField] private float fadeSpeed = 9f;
    [SerializeField] private float followSpeed = 16f;
    [Tooltip("Tyle miejsca zostaje do krawedzi ekranu.")]
    [SerializeField] private float screenMargin = 60f;

    private readonly List<InteractionPromptRowUI> rows = new();
    private object target;
    private Vector3 point;
    private bool visible;

    private void Awake()
    {
        rows.Add(row);
        group.alpha = 0f;
    }

    /// <summary>Wolac co klatke. Nowy cel od razu przeskakuje, ten sam idzie plynnie za wzrokiem.</summary>
    public void Show(object newTarget, Vector3 worldPoint)
    {
        bool same = ReferenceEquals(newTarget, target) && group.alpha > 0f;
        if (!same) group.alpha = 0f;
        point = same ? Vector3.Lerp(point, worldPoint, 1f - Mathf.Exp(-followSpeed * Time.deltaTime)) : worldPoint;
        target = newTarget;
        visible = true;
    }

    public void SetRowCount(int count)
    {
        while (rows.Count < count) rows.Add(Instantiate(row, rowsParent));
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i].gameObject.activeSelf != i < count) rows[i].gameObject.SetActive(i < count);
        }
    }

    public void SetRow(int index, string key, string label, bool available) => rows[index].Set(key, label, available);

    public void Hide() => visible = false;

    // po kamerze i po InteractionUIManager
    private void LateUpdate()
    {
        Camera view = Camera.main;
        Vector3 onScreen = view != null ? view.WorldToViewportPoint(point) : Vector3.back;
        bool shown = visible && onScreen.z > 0f;
        group.alpha = shown ? Mathf.MoveTowards(group.alpha, 1f, fadeSpeed * Time.deltaTime) : 0f;
        if (!shown) return;

        Vector2 half = canvasRect.rect.size * 0.5f;
        var position = new Vector2((onScreen.x - 0.5f) * canvasRect.rect.width, (onScreen.y - 0.5f) * canvasRect.rect.height);
        float labelWidth = rowsParent.anchoredPosition.x + rowsParent.rect.width;
        position.x = Mathf.Clamp(position.x, -half.x + screenMargin, half.x - screenMargin - labelWidth);
        position.y = Mathf.Clamp(position.y, -half.y + screenMargin, half.y - screenMargin);
        root.anchoredPosition = position;
    }
}
