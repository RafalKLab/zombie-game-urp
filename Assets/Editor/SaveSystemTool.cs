using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sam pilnuje dwoch list, z ktorych korzysta zapis gry: spisu przedmiotow i postaci (GameCatalogSO)
/// oraz spisu rzeczy w scenie (SceneSaveState, przy kazdym zapisaniu sceny).
/// </summary>
[InitializeOnLoad]
public class SaveSystemTool : AssetPostprocessor, IPreprocessBuildWithReport, IProcessSceneWithReport
{
    private const string CatalogPath = "Assets/Resources/" + GameCatalogSO.ResourceName + ".asset";
    private static readonly Type[] savedTypes = { typeof(ItemDefinitionSO), typeof(CharacterSO), typeof(ResourceTypeSO), typeof(BuildingDefinitionSO) };

    private static bool isRefreshPlanned;

    public int callbackOrder => 0;

    static SaveSystemTool() => EditorSceneManager.sceneSaving += (scene, path) => RefreshScene(scene);

    public void OnPreprocessBuild(BuildReport report) => RefreshCatalog();

    /// <summary>Przy starcie gry i przy budowaniu: ostrzega, gdy prefab dostal cos do zapamietania, a sceny potem nie zapisano.</summary>
    public void OnProcessScene(Scene scene, BuildReport report)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        SceneSaveState state = roots.Select(root => root.GetComponentInChildren<SceneSaveState>(true)).FirstOrDefault(found => found != null);
        if (state == null) return;

        var known = new HashSet<GameObject>(state.Entries.Select(entry => entry.target));
        foreach (GameObject missing in FindSavedObjects(roots).Where(target => !known.Contains(target)))
            Debug.LogError($"{missing.name} will not be remembered in saved games. Open the scene {scene.name} and save it.", missing);
    }

    private static IEnumerable<GameObject> FindSavedObjects(GameObject[] roots) => roots
        .SelectMany(root => root.GetComponentsInChildren<ISceneState>(true))
        .Select(part => ((Component)part).gameObject)
        .Distinct();

    private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (isRefreshPlanned || !imported.Concat(deleted).Any(path => path.EndsWith(".asset") && path != CatalogPath)) return;

        // baze plikow mozna przegladac dopiero po skonczonym imporcie
        isRefreshPlanned = true;
        EditorApplication.delayCall += () =>
        {
            isRefreshPlanned = false;
            RefreshCatalog();
        };
    }

    [MenuItem("Tools/Save System/Refresh game catalog")]
    public static void RefreshCatalog()
    {
        var entries = savedTypes
            .SelectMany(type => AssetDatabase.FindAssets($"t:{type.Name}", new[] { "Assets" }))
            .Distinct()
            .OrderBy(guid => guid, StringComparer.Ordinal)
            .Select(guid => new GameCatalogSO.Entry { id = guid, asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(guid)) })
            .Where(entry => entry.asset != null)
            .ToList();

        var catalog = AssetDatabase.LoadAssetAtPath<GameCatalogSO>(CatalogPath);
        if (catalog == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CatalogPath));
            catalog = ScriptableObject.CreateInstance<GameCatalogSO>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        if (!catalog.SetEntries(entries)) return;
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssetIfDirty(catalog);
    }

    /// <summary>Rzecz, ktora juz jest na liscie, zachowuje swoje id. Nowa dostaje nowe.</summary>
    private static void RefreshScene(Scene scene)
    {
        if (Application.isPlaying) return;

        GameObject[] roots = scene.GetRootGameObjects();
        SceneSaveState state = roots.Select(root => root.GetComponentInChildren<SceneSaveState>(true)).FirstOrDefault(found => found != null);
        if (state == null) return;

        var knownIds = new Dictionary<GameObject, string>();
        foreach (SceneSaveState.Entry entry in state.Entries)
            if (entry.target != null) knownIds[entry.target] = entry.id;

        List<SceneSaveState.Entry> entries = FindSavedObjects(roots)
            .Select(target => new SceneSaveState.Entry { id = knownIds.TryGetValue(target, out string id) ? id : Guid.NewGuid().ToString("N"), target = target })
            .ToList();

        if (state.SetEntries(entries)) EditorUtility.SetDirty(state);
    }
}
