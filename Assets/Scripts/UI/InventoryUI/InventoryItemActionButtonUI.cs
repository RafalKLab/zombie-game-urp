using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InventoryItemActionButtonUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;

    public void Init(ItemActionSO itemAction, ItemStack itemStack, CharacterCore characterCore)
    {
        Init(itemAction.actionName, () => itemAction.Execute(itemStack, characterCore));
    }

    public void Init(string label, UnityAction onClick)
    {
        buttonText.text = label;

        Button button = gameObject.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(onClick);
        }

    }
}
