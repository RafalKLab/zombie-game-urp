using System.Collections;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Zaczyna gre od razu za plecami pierwszej postaci, bez menu wyboru i bez widoku z gory.
/// Zeby wrocic do starego startu, wylacz ten komponent.
/// </summary>
[DefaultExecutionOrder(1000)] // po CommunityManager, ktory w Start tworzy postac
public class StartInThirdPerson : MonoBehaviour
{
    [SerializeField] private CinemachineBrain cinemachineBrain;

    private IEnumerator Start()
    {
        PlayableCharacter character = CommunityManager.Instance.SavedPlayer != null
            ? CommunityManager.Instance.SavedPlayer
            : CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values.FirstOrDefault();

        if (character == null)
        {
            Debug.LogWarning("StartInThirdPerson: brak postaci do przejecia.", this);
            yield break;
        }

        // bez przelotu kamery z widoku z gory
        CinemachineBlendDefinition normalBlend = cinemachineBrain.DefaultBlend;
        cinemachineBrain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);

        ActiveCharacterManager.Instance.SetActivePlayableCharacter(character);

        yield return null;
        yield return null;
        cinemachineBrain.DefaultBlend = normalBlend;
    }
}
