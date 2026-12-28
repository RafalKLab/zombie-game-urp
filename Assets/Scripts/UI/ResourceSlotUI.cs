using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceSlotUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resourceName;
    [SerializeField] private TextMeshProUGUI amount;
    [SerializeField] private Image icon;

    public void SetName(string resourceName)
    {
        this.resourceName.text = resourceName;
    }

    public void SetIcon(Sprite sprite, Color color)
    {
        if (icon == null || sprite == null) return;

        icon.sprite = sprite;
        icon.color = color;
    }

    public void SetAmount(int amount)
    {
        this.amount.text = amount.ToString();
    }
}
