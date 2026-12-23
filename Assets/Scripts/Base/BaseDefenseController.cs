using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseDefenseController : MonoBehaviour
{
    public event Action onDefenseSpotsChanged;
    public event Action onCharacterDefenseStateChanged;
    private void NotifyDefenseSpotsChanged() => onDefenseSpotsChanged?.Invoke();
    private void NotifyCharacterDefenseStateChanged() => onCharacterDefenseStateChanged?.Invoke();

    [SerializeField] private List<DefenseSpot> defenseSpotsForCharacters;

    private void CharacterDeathManager_OnCharacterKilled(object sender, CharacterDeathManager.CharacterKilledEventArgs e)
    {
        PlayableCharacter killedCharacter = e.playableCharacter;

        if (killedCharacter == null)
            return;

        foreach (var spot in defenseSpotsForCharacters)
        {
            if (spot.assignedCharacter == killedCharacter)
            {
                UnassignCharacterFromSpot(spot);
                break;
            }
        }
    }

    private void Start()
    {
        InitDefenseSpots();

        if (CharacterDeathManager.Instance != null)
            CharacterDeathManager.Instance.OnCharacterKilled += CharacterDeathManager_OnCharacterKilled;
    }

    private void OnDisable()
    {
        if (CharacterDeathManager.Instance != null)
            CharacterDeathManager.Instance.OnCharacterKilled -= CharacterDeathManager_OnCharacterKilled;
    }

    private void InitDefenseSpots()
    {
        foreach (var spot in defenseSpotsForCharacters)
        {
            spot.assignedCharacter = null;
        }

        NotifyDefenseSpotsChanged();
    }

    public List<DefenseSpot> GetDefenseSpotsForCharacters()
    {
        return defenseSpotsForCharacters;
    }

    public void AssignCharacterToSpot(PlayableCharacter playableCharacter, DefenseSpot defenseSpot)
    {
        playableCharacter.GetCharacterAi().CommandDefendPoint(defenseSpot.anchor);
        defenseSpot.assignedCharacter = playableCharacter;
        NotifyCharacterDefenseStateChanged();
    }

    public void UnassignCharacterFromSpot(DefenseSpot defenseSpot)
    {
        PlayableCharacter playableCharacter = defenseSpot.assignedCharacter;
        CharacterAi ai = playableCharacter?.GetCharacterAi();
        ai?.CommandIdle();
        defenseSpot.assignedCharacter = null;
        NotifyCharacterDefenseStateChanged();
    }

    public void RegisterDefencePoint(BaseDefensePoint baseDefensePoint)
    {
        if (baseDefensePoint == null || baseDefensePoint.Anchor == null)
            return;

        // prevent duplicate registration
        foreach (var spot in defenseSpotsForCharacters)
        {
            if (spot.baseDefensePoint == baseDefensePoint)
                return;
        }

        DefenseSpot defenseSpot = new DefenseSpot
        {
            baseDefensePoint = baseDefensePoint,
            anchor = baseDefensePoint.Anchor,
            displayName = baseDefensePoint.PositionName
        };

        defenseSpotsForCharacters.Add(defenseSpot);

        NotifyDefenseSpotsChanged();
    }

    public void UnregisterDefencePoint(BaseDefensePoint baseDefensePoint)
    {
        if (baseDefensePoint == null)
            return;

        DefenseSpot spotToRemove = null;

        foreach (var spot in defenseSpotsForCharacters)
        {
            if (spot.baseDefensePoint == baseDefensePoint)
            {
                spotToRemove = spot;
                break;
            }
        }

        if (spotToRemove == null)
            return;

        // If someone is using this point, release them first
        if (spotToRemove.assignedCharacter != null)
        {
            UnassignCharacterFromSpot(spotToRemove);
        }

        defenseSpotsForCharacters.Remove(spotToRemove);

        NotifyDefenseSpotsChanged();
    }

}

[System.Serializable]
public class DefenseSpot
{
    public BaseDefensePoint baseDefensePoint;
    public Transform anchor;
    public string displayName;

    [System.NonSerialized]
    public PlayableCharacter assignedCharacter;
}

public class DefenseAssignContext
{
    public BaseDefenseController baseDefenseController;
    public DefenseSpot defenseSpot;

    public DefenseAssignContext(BaseDefenseController baseDefenseController, DefenseSpot defenseSpot)
    {
        this.baseDefenseController = baseDefenseController;
        this.defenseSpot = defenseSpot;
    }
}