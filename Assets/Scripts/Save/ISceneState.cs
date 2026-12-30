/// <summary>
/// Skrypt na obiekcie w scenie, ktory ma cos do zapamietania w zapisie gry.
/// Obiekt trafia na liste SceneSaveState sam, przy zapisaniu sceny w edytorze.
/// </summary>
public interface ISceneState
{
    /// <summary>Zuzyty albo martwy. Gdy dotyczy to wszystkich takich skryptow na obiekcie, po wczytaniu go nie ma.</summary>
    bool IsGone { get; }

    /// <summary>Stan jako tekst. Null = nic sie nie zmienilo.</summary>
    string SaveState();

    /// <summary>Wolane po Awake, a przed Start.</summary>
    void LoadState(string state);
}
