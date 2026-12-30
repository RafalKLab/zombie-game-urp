using System;

public enum RobberyOutcome { None, BagsTaken, RobberShot }

/// <summary>Co gra pamieta o napadzie przy sklepie. Zdarza sie raz w calej grze, a jego skutek zostaje na zawsze.</summary>
[Serializable]
public class RobberyData
{
    public RobberyOutcome outcome;
    public bool hasLook;
    /// <summary>Wyglad wylosowany w tej grze.</summary>
    public HeroLook look = new();
}
