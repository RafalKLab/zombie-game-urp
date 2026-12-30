using UnityEngine;

/// <summary>Stawia postac w scenie: wlasciwe statystyki i ubranie. Nie dopisuje jej do osady.</summary>
public static class CharacterSpawner
{
    /// <summary>Null, gdy prefab postaci jest zepsuty.</summary>
    public static CharacterCore Create(CharacterSO characterSO, Vector3 position)
    {
        // pod wylaczonym obiektem Awake czeka, az postac dowie sie, kim jest (wspolny prefab bohaterow)
        var waitingRoom = new GameObject("Spawning character");
        waitingRoom.SetActive(false);

        Transform characterTransform = Object.Instantiate(characterSO.prefab, position, Quaternion.identity, waitingRoom.transform);
        CharacterCore characterCore = characterTransform.GetComponent<CharacterCore>();
        if (characterCore != null) characterCore.SetCharacterSO(characterSO);

        characterTransform.SetParent(null);
        Object.Destroy(waitingRoom);

        HeroLookSO hero = characterSO.hero == null && characterSO.randomLook != null ? characterSO.randomLook.CreateHero() : characterSO.hero;
        if (hero != null) characterTransform.GetComponentInChildren<HeroBody>().Dress(hero);
        if (characterCore != null) return characterCore;

        Debug.LogError($"Prefab {characterSO.name} missing CharacterCore!");
        Object.Destroy(characterTransform.gameObject);
        return null;
    }
}
