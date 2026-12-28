using UnityEngine;

/// <summary>Gotowe ambulatorium: ludzie z osady, ktorzy sa w bazie, powoli odzyskuja zdrowie.</summary>
public class HealingRoom : MonoBehaviour
{
    [SerializeField, Min(0f)] private float healthPerMinute = 30f;
    [Tooltip("Jak daleko od pokoju jeszcze dziala. Domyslnie cala baza.")]
    [SerializeField, Min(0f)] private float radius = 50f;

    private const float Interval = 1f;
    private float nextHeal;

    private void Update()
    {
        if (Time.time < nextHeal) return;
        nextHeal = Time.time + Interval;

        if (CommunityManager.Instance == null) return;

        foreach (PlayableCharacter character in CommunityManager.Instance.GetSpawnedPlayableCharacterDictionary().Values)
        {
            if (character == null) continue;
            if ((character.transform.position - transform.position).sqrMagnitude > radius * radius) continue;

            character.GetComponent<Health>().Heal(healthPerMinute / 60f * Interval);
        }
    }
}
