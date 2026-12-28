using UnityEngine;

/// <summary>Czesc budynku chowana na czas ogladania pokoi z gory, np. nowy dach albo wieza.</summary>
public class HiddenInRoomView : MonoBehaviour
{
    public void SetVisible(bool visible)
    {
        foreach (Renderer part in GetComponentsInChildren<Renderer>(true)) part.enabled = visible;
    }
}
