using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Napis w menu: wybrany myszka albo strzalkami robi sie jasny i dostaje kreske pod spodem.</summary>
public class MenuTextButton : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private RectTransform underline;
    [SerializeField] private Color normalColor = new Color(0.72f, 0.70f, 0.66f, 0.85f);
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private float selectedScale = 1.12f;
    [SerializeField] private float underlineMargin = 14f;

    private void Awake() => Highlight(false);

    private void OnDisable() => Highlight(false);

    public void OnSelect(BaseEventData eventData) => Highlight(true);

    public void OnDeselect(BaseEventData eventData) => Highlight(false);

    public void OnPointerEnter(PointerEventData eventData) => EventSystem.current.SetSelectedGameObject(gameObject);

    private void Highlight(bool selected)
    {
        label.color = selected ? selectedColor : normalColor;
        label.transform.localScale = Vector3.one * (selected ? selectedScale : 1f);
        underline.gameObject.SetActive(selected);
        if (selected) underline.sizeDelta = new Vector2(label.preferredWidth * selectedScale + underlineMargin, underline.sizeDelta.y);
    }
}
