using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>Zamienia czlowieka z osady na dane zapisu i z powrotem.</summary>
public static class PersonState
{
    private const float TowerWait = 5f;

    public static PersonData Capture(PlayableCharacter person)
    {
        CharacterCore core = person.GetCharacterCore();
        TowerLadder tower = FindTowerOf(core);
        var data = new PersonData
        {
            id = person.GetInstanceGuid(),
            character = GameCatalogSO.IdOf(core.GetCharacterSO()),
            // spiacy lezy obok miejsca, w ktorym stoi jego agent
            position = tower != null ? tower.Bottom : core.StandingPosition,
            yaw = core.transform.eulerAngles.y,
            onTower = tower != null,
            health = core.GetComponent<Health>().CurrentHealth,
            rangedWeapon = GameCatalogSO.IdOf(core.HasWeapon() ? core.GetWeaponItemSO() : null),
            rangedAmmo = core.HasWeapon() ? core.GetAmmoInfo().CurrentAmmo : 0,
            meleeWeapon = GameCatalogSO.IdOf(core.HasMeleeWeapon() ? core.GetMeleeWeaponItemSO() : null),
            inventory = InventoryState.Capture(core.inventory),
        };
        if (core.TryGetComponent(out CharacterStamina stamina)) data.stamina = stamina.Current;
        if (core.TryGetComponent(out CharacterSkills skills)) data.skills = skills.Capture();
        if (core.TryGetComponent(out CharacterHunger hunger))
        {
            data.missedMeals = hunger.MissedMeals;
            data.hungerPenalty = hunger.Penalty;
        }
        return data;
    }

    public static void Restore(PlayableCharacter person, PersonData data)
    {
        CharacterCore core = person.GetCharacterCore();

        InventoryState.Restore(core.inventory, data.inventory);
        core.RestoreWeapons(GameCatalogSO.Find<WeaponItemSO>(data.rangedWeapon), data.rangedAmmo, GameCatalogSO.Find<WeaponItemSO>(data.meleeWeapon));

        // glod zmniejsza maksimum, wiec idzie przed zdrowiem i kondycja
        if (data.missedMeals > 0)
        {
            CharacterHunger hunger = core.TryGetComponent(out CharacterHunger existing) ? existing : core.gameObject.AddComponent<CharacterHunger>();
            hunger.Restore(data.missedMeals, data.hungerPenalty);
        }
        core.GetComponent<Health>().Restore(data.health);
        if (core.TryGetComponent(out CharacterStamina stamina)) stamina.Restore(data.stamina);
        if (core.TryGetComponent(out CharacterSkills skills)) skills.Restore(data.skills);

        Place(core, data);
    }

    private static void Place(CharacterCore core, PersonData data)
    {
        NavMeshAgent agent = core.GetComponent<NavMeshAgent>();
        agent.Warp(data.position);
        core.transform.rotation = Quaternion.Euler(0f, data.yaw, 0f);
        if (data.onTower) core.StartCoroutine(ReturnToTower(core, agent));
    }

    // po podlodze wiezy mozna chodzic dopiero chwile po jej postawieniu; do tego czasu osoba czeka pod drabina
    private static IEnumerator ReturnToTower(CharacterCore core, NavMeshAgent agent)
    {
        for (float waited = 0f; waited < TowerWait && !core.IsDead; waited += Time.deltaTime)
        {
            yield return null;
            TowerLadder tower = Object.FindFirstObjectByType<TowerLadder>();
            if (tower == null || !NavMesh.SamplePosition(tower.Top, out NavMeshHit deck, 0.5f, agent.areaMask)) continue;

            agent.Warp(deck.position);
            tower.Entered(core);
            yield break;
        }
    }

    private static TowerLadder FindTowerOf(CharacterCore core)
    {
        foreach (TowerLadder tower in Object.FindObjectsByType<TowerLadder>(FindObjectsSortMode.None))
            if (tower.IsAbove(core)) return tower;
        return null;
    }
}
