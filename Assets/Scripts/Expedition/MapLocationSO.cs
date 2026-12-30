using UnityEngine;

/// <summary>Jedno miejsce na mapie okolicy, do ktorego mozna kogos wyslac.</summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Map Location")]
public class MapLocationSO : ScriptableObject
{
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    [Tooltip("Miejsce na mapie: 0,0 to lewy dolny rog, 1,1 to prawy gorny.")]
    public Vector2 mapPosition = new(0.5f, 0.5f);
    [Tooltip("Nazwa sceny, ktora sie laduje. Musi byc w Build Settings. Puste = jeszcze jej nie ma.")]
    public string sceneName;
    [Tooltip("Ile godzin gry trwa droga w jedna strone.")]
    [Min(0f)] public float travelHours = 2f;
}
