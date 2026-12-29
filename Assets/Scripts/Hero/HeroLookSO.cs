using UnityEngine;

/// <summary>Zapisany czlowiek z kreatora postaci: imie i wyglad. Plik nazywa sie tak jak imie.</summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Hero Look")]
public class HeroLookSO : ScriptableObject
{
    public string heroName;
    public HeroPartsSO parts;
    public HeroLook look = new();
}
