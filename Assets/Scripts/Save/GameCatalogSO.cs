using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spis przedmiotow, postaci, zasobow i budynkow, zeby zapis gry mogl je odnalezc po id.
/// Wypelnia sie sam (GameCatalogBuilder w Editor), recznie nic sie tu nie dopisuje.
/// </summary>
public class GameCatalogSO : ScriptableObject
{
    public const string ResourceName = "GameCatalog";

    [Serializable]
    public struct Entry
    {
        public string id;
        public ScriptableObject asset;
    }

    [SerializeField] private List<Entry> entries = new();

    private static GameCatalogSO instance;
    private Dictionary<string, ScriptableObject> assetById;
    private Dictionary<ScriptableObject, string> idByAsset;

    private static GameCatalogSO Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<GameCatalogSO>(ResourceName);
            if (instance.assetById == null) instance.BuildLookup();
            return instance;
        }
    }

    /// <summary>Puste id, gdy nic nie podano.</summary>
    public static string IdOf(ScriptableObject asset)
    {
        if (asset == null) return "";
        if (Instance.idByAsset.TryGetValue(asset, out string id)) return id;

        Debug.LogError($"{asset.name} is missing in the game catalog, so it will not be saved.", asset);
        return "";
    }

    /// <summary>Null, gdy rzeczy o tym id juz nie ma w grze.</summary>
    public static T Find<T>(string id) where T : ScriptableObject
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (Instance.assetById.TryGetValue(id, out ScriptableObject asset) && asset is T found) return found;

        Debug.LogWarning($"Saved {typeof(T).Name} {id} no longer exists in the game.");
        return null;
    }

    private void BuildLookup()
    {
        assetById = new Dictionary<string, ScriptableObject>();
        idByAsset = new Dictionary<ScriptableObject, string>();
        foreach (Entry entry in entries)
        {
            if (entry.asset == null) continue;
            assetById[entry.id] = entry.asset;
            idByAsset[entry.asset] = entry.id;
        }
    }

#if UNITY_EDITOR
    /// <summary>Zwraca true, gdy cos sie zmienilo.</summary>
    public bool SetEntries(List<Entry> newEntries)
    {
        bool same = entries.Count == newEntries.Count;
        for (int i = 0; same && i < entries.Count; i++)
            same = entries[i].id == newEntries[i].id && entries[i].asset == newEntries[i].asset;
        if (same) return false;

        entries = newEntries;
        assetById = null;
        return true;
    }
#endif
}
