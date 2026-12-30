using System;
using UnityEngine;

/// <summary>Z czego losowac wyglad napastnika. Nazwy sa te same co w HeroPartsSO.</summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Robber Look")]
public class RobberLookSO : ScriptableObject
{
    [SerializeField] private HeroPartsSO parts;

    [Header("Parts")]
    [SerializeField] private string[] faces;
    [SerializeField] private string[] hairs;
    [SerializeField] private string[] beards;
    [SerializeField] private string[] tops;
    [SerializeField] private string[] pants;
    [SerializeField] private string[] boots;

    [Header("Colors")]
    [SerializeField] private string[] hairColors;
    [SerializeField] private string[] topColors;
    [SerializeField] private string[] scarfColors;
    [SerializeField] private string[] pantsColors;
    [SerializeField] private string[] bootsColors;

    /// <summary>Ubranie napastnika z tej gry. Za pierwszym razem je losuje.</summary>
    public HeroLookSO CreateHero()
    {
        RobberyData robbery = GameSave.Robbery;
        if (!robbery.hasLook)
        {
            robbery.look = CreateRandom(new System.Random());
            robbery.hasLook = true;
        }

        HeroLookSO hero = CreateInstance<HeroLookSO>();
        hero.name = hero.heroName = name;
        hero.parts = parts;
        hero.look = robbery.look.Clone();
        parts.Fit(hero.look);
        return hero;
    }

    private HeroLook CreateRandom(System.Random random)
    {
        HeroLook look = parts.CreateRandom(random);
        look.face = Pick(random, faces, parts.faces, part => part.name);
        // zero to lysy
        look.hair = Pick(random, hairs, parts.hairs, part => part.name) + 1;
        look.beard = Pick(random, beards, parts.beards, beard => beard.name);
        look.top = Pick(random, tops, parts.tops, part => part.name);
        look.pants = Pick(random, pants, parts.pants, part => part.name);
        look.boots = Pick(random, boots, parts.boots, part => part.name);
        look.hairColor = Pick(random, hairColors, parts.hairColors, color => color.name);
        look.topColor = Pick(random, topColors, parts.topColors, color => color.name);
        look.scarfColor = Pick(random, scarfColors, parts.scarfColors, color => color.name);
        look.pantsColor = Pick(random, pantsColors, parts.pantsColors, color => color.name);
        look.bootsColor = Pick(random, bootsColors, parts.bootsColors, color => color.name);
        return look;
    }

    private int Pick<T>(System.Random random, string[] allowed, T[] options, Func<T, string> nameOf)
    {
        string chosen = allowed[random.Next(allowed.Length)];
        int index = Array.FindIndex(options, option => nameOf(option) == chosen);
        if (index >= 0) return index;

        Debug.LogError($"{name}: there is no part or color named {chosen}.", this);
        return 0;
    }
}
