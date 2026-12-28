using System.Collections.Generic;
using UnityEngine;

/// <summary>Czesc CharacterCore: spanie. Samym ruchem zajmuje sie CharacterSleeper.</summary>
public partial class CharacterCore
{
    private readonly List<Renderer> hiddenWeapons = new();

    /// <summary>Kladzie sie, spi albo wstaje. Nie chodzi wtedy i nie walczy, takze pod sterowaniem gracza.</summary>
    public bool IsInBed { get; set; }

    /// <summary>Wchodzi po drabinie albo z niej schodzi. Ruchem zajmuje sie CharacterClimber.</summary>
    public bool IsClimbing { get; set; }

    /// <summary>Zajety wlasnym ruchem: ani gracz, ani AI go wtedy nie prowadzi.</summary>
    public bool IsOccupied => IsInBed || IsClimbing || IsSeated;

    /// <summary>Miejsce na podlodze. Lezaca postac ma srodek gdzie indziej, a jej agent czeka przy lozku.</summary>
    public Vector3 StandingPosition => agent.nextPosition;

    /// <summary>Bron na plecach przebijalaby lozko.</summary>
    public void SetCarriedWeaponsVisible(bool visible)
    {
        if (visible)
        {
            foreach (Renderer weapon in hiddenWeapons)
                if (weapon != null) weapon.enabled = true;
            hiddenWeapons.Clear();
            return;
        }

        foreach (Transform socket in new[] { PistolSocketIdle, RifleSocketIdle, meleeIdleShoulderPosition })
        {
            if (socket == null) continue;
            foreach (Renderer weapon in socket.GetComponentsInChildren<Renderer>())
            {
                if (!weapon.enabled) continue;
                weapon.enabled = false;
                hiddenWeapons.Add(weapon);
            }
        }
    }
}
