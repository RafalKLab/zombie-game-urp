using UnityEngine;

/// <summary>
/// Szuka wolnych ludzi w osadzie i wysyla ich na budowy. Najpierw ta, ktora zlecono wczesniej.
/// Postac sterowana przez gracza i ludzie z innym rozkazem zostaja w spokoju.
/// </summary>
public class BuildCrew : MonoBehaviour
{
    [SerializeField] private int maxWorkersPerSite = 3;
    [Tooltip("Co ile sekund szuka wolnych ludzi.")]
    [SerializeField] private float checkInterval = 1f;

    private float nextCheck;

    private void Update()
    {
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + checkInterval;

        if (ConstructionSite.All.Count == 0 || CommunityManager.Instance == null) return;

        foreach (PlayableCharacter character in CommunityManager.Instance.GetIdlePlayableCharacters())
        {
            ConstructionSite site = FindSite();
            if (site == null) return;

            character.GetCharacterAi().CommandBuild(site);
        }
    }

    private ConstructionSite FindSite()
    {
        foreach (ConstructionSite site in ConstructionSite.All)
        {
            if (site.WorkerCount < maxWorkersPerSite) return site;
        }
        return null;
    }
}
