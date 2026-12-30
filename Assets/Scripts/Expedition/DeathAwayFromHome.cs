using System.Linq;
using UnityEngine;

/// <summary>Na wyprawie: gdy nikt tu juz nie zyje, gracz przechodzi do kogos w domu.</summary>
public class DeathAwayFromHome : MonoBehaviour
{
    private void Start() => CharacterDeathManager.Instance.OnCharacterKilled += CharacterDeathManager_OnCharacterKilled;

    private void OnDestroy()
    {
        if (CharacterDeathManager.Instance != null) CharacterDeathManager.Instance.OnCharacterKilled -= CharacterDeathManager_OnCharacterKilled;
    }

    private void CharacterDeathManager_OnCharacterKilled(object sender, CharacterDeathManager.CharacterKilledEventArgs e)
    {
        bool anyoneAlive = CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values
            .Any(person => person != null && !person.GetCharacterCore().IsDead);
        if (!anyoneAlive) ExpeditionTravel.PlayerDied(e.playableCharacter.GetCharacterCore().GetCharacterSO().characterName, GameSave.FirstScene);
    }
}
