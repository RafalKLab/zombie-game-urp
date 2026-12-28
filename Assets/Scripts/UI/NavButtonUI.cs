using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NavButtonUI : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI text;
    [Tooltip("Moze byc puste.")]
    [SerializeField] private Image icon;

    [Header("Colors")]
    [SerializeField] private Color defaultTextColor;
    [SerializeField] private Color selectedTextColor;

    // Awake, nie Start: Start odznaczal zakladke, ktora dopiero co zostala wybrana
    private void Awake()
    {
        Unselect();
    }

    public void Select()
    {
        background.gameObject.SetActive(true);
        SetColor(selectedTextColor);
    }

    public void Unselect()
    {
        background.gameObject.SetActive(false);
        SetColor(defaultTextColor);
    }

    private void SetColor(Color color)
    {
        text.color = color;
        if (icon != null) icon.color = color;
    }
}
