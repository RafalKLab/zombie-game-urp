using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Jeden punkt misji: kwadracik, nazwa i licznik.</summary>
public class MissionObjectiveRowUI : MonoBehaviour
{
    [SerializeField] private Image doneMark;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI extraText;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private Color normalColor = new Color(0.93f, 0.91f, 0.86f);
    [SerializeField] private Color doneColor = new Color(0.93f, 0.91f, 0.86f, 0.45f);

    public void Show(MissionObjective objective)
    {
        MissionObjective.Progress state = objective.State;
        doneMark.enabled = state.IsDone;
        nameText.text = objective.Text;
        extraText.text = state.Extra ?? "";
        countText.text = $"{state.Current} / {state.Total}";
        nameText.color = countText.color = state.IsDone ? doneColor : normalColor;
    }
}
