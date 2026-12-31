using UnityEngine;

/// <summary>Kim ta osoba byla i od kiedy jest w grupie. Gra wymysla to raz i pamieta w zapisie.</summary>
public class CharacterStory : MonoBehaviour
{
    public string Text { get; private set; } = "";
    public int JoinedDay { get; private set; } = 1;

    public int DaysInGroup => DayNightManager.Instance == null ? 1 : Mathf.Max(1, DayNightManager.Instance.CurrentDay - JoinedDay + 1);

    public void Set(string text, int joinedDay)
    {
        Text = text;
        JoinedDay = Mathf.Max(1, joinedDay);
    }
}
