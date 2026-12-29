using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Robi modele cieni dla MergedShadows: ta sama siatka, ale w jednym kawalku. Uruchomic po dodaniu nowych rzeczy.</summary>
public static class MergedShadowsTool
{
    private const string MeshesPath = "Assets/3Dmodels/StartingBase/MergedShadowMeshes.asset";
    private const string MaterialPath = "Assets/Materials/MergedShadow.mat";
    private const string SceneObjectName = "Merged shadows";

    [MenuItem("Tools/Merged Shadows/Refresh (scene and buildings)")]
    public static void Refresh()
    {
        if (Application.isPlaying) return;

        Material material = GetMaterial();
        Dictionary<string, Mesh> meshes = LoadMeshes();

        foreach (GameObject prefab in FindBuildingPrefabs())
        {
            string path = AssetDatabase.GetAssetPath(prefab);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            if (Fill(root, root.GetComponentsInChildren<MeshRenderer>(true), material, meshes)) PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        var scene = EditorSceneManager.GetActiveScene();
        GameObject owner = scene.GetRootGameObjects().FirstOrDefault(o => o.name == SceneObjectName);
        if (owner == null) owner = new GameObject(SceneObjectName);
        // oszczednosc jest przy swiecach, dalej nie warto trzymac dodatkowych siatek
        Light[] candles = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<NightLight>(true))
            .SelectMany(candle => candle.GetComponentsInChildren<Light>(true)).ToArray();
        var inScene = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<MeshRenderer>(true))
            .Where(r => candles.Any(c => r.bounds.SqrDistance(c.transform.position) < c.range * c.range));
        Fill(owner, inScene, material, meshes);

        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"Merged shadows: {meshes.Count} meshes. Save the scene to keep the list.");
    }

    // rusztowania stoja krotko i pokazuja sie po kawalku, wiec tylko gotowe pokoje i dom
    private static IEnumerable<GameObject> FindBuildingPrefabs()
    {
        return AssetDatabase.FindAssets("t:BuildingDefinitionSO")
            .Select(guid => AssetDatabase.LoadAssetAtPath<BuildingDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(building => building.buildingType is BaseBuildingType.House or BaseBuildingType.Bedroom or BaseBuildingType.Medbay)
            .Select(building => building.finishedBuildingPrefab)
            .Where(prefab => prefab != null)
            .Distinct();
    }

    private static bool Fill(GameObject owner, IEnumerable<MeshRenderer> renderers, Material material, Dictionary<string, Mesh> meshes)
    {
        var entries = new List<(MeshRenderer source, Mesh mesh)>();
        foreach (MeshRenderer renderer in renderers)
        {
            if (!CanMerge(renderer)) continue;
            entries.Add((renderer, GetShadowMesh(renderer.GetComponent<MeshFilter>().sharedMesh, meshes)));
        }
        if (entries.Count == 0 && !owner.TryGetComponent<MergedShadows>(out _)) return false;

        if (!owner.TryGetComponent(out MergedShadows shadows)) shadows = owner.AddComponent<MergedShadows>();
        var data = new SerializedObject(shadows);
        data.FindProperty("shadowMaterial").objectReferenceValue = material;
        SerializedProperty list = data.FindProperty("entries");
        list.arraySize = entries.Count;
        for (int i = 0; i < entries.Count; i++)
        {
            SerializedProperty item = list.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("source").objectReferenceValue = entries[i].source;
            item.FindPropertyRelative("shadowMesh").objectReferenceValue = entries[i].mesh;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        return true;
    }

    /// <summary>Tylko zwykle, nieprzezroczyste materialy: ich cienie niczym sie od siebie nie roznia.</summary>
    private static bool CanMerge(MeshRenderer renderer)
    {
        if (renderer.shadowCastingMode != ShadowCastingMode.On || renderer.sharedMaterials.Length < 2) return false;
        if (renderer.GetComponentInParent<LODGroup>(true) != null) return false;
        if (!renderer.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null) return false;
        if (filter.sharedMesh.subMeshCount != renderer.sharedMaterials.Length || !AssetDatabase.Contains(filter.sharedMesh)) return false;

        return renderer.sharedMaterials.All(m => m != null && m.shader.name == "Universal Render Pipeline/Lit"
            && m.renderQueue < (int)RenderQueue.AlphaTest && m.GetFloat("_AlphaClip") == 0f && m.GetFloat("_Cull") == (float)CullMode.Back);
    }

    private static Mesh GetShadowMesh(Mesh source, Dictionary<string, Mesh> meshes)
    {
        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source, out string guid, out long id);
        string key = $"{source.name} {guid} {id}";
        bool known = meshes.TryGetValue(key, out Mesh mesh);
        if (known && refreshed.Contains(key)) return mesh;

        if (!known) mesh = new Mesh { name = key };
        Copy(source, mesh);
        refreshed.Add(key);
        if (known) return mesh;

        meshes[key] = mesh;
        if (AssetDatabase.LoadMainAssetAtPath(MeshesPath) == null) AssetDatabase.CreateAsset(mesh, MeshesPath);
        else AssetDatabase.AddObjectToAsset(mesh, MeshesPath);
        return mesh;
    }

    private static readonly HashSet<string> refreshed = new();

    private static void Copy(Mesh source, Mesh mesh)
    {
        // dziala tez dla siatek bez Read/Write
        using Mesh.MeshDataArray read = MeshUtility.AcquireReadOnlyMeshData(source);
        Mesh.MeshData data = read[0];
        using var vertices = new Unity.Collections.NativeArray<Vector3>(data.vertexCount, Unity.Collections.Allocator.Temp);
        using var normals = new Unity.Collections.NativeArray<Vector3>(data.vertexCount, Unity.Collections.Allocator.Temp);
        data.GetVertices(vertices);
        data.GetNormals(normals);

        var triangles = new List<int>();
        for (int i = 0; i < data.subMeshCount; i++)
        {
            using var part = new Unity.Collections.NativeArray<int>(data.GetSubMesh(i).indexCount, Unity.Collections.Allocator.Temp);
            data.GetIndices(part, i);
            triangles.AddRange(part);
        }

        mesh.Clear();
        mesh.indexFormat = data.vertexCount > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        EditorUtility.SetDirty(mesh);
    }

    private static Dictionary<string, Mesh> LoadMeshes()
    {
        refreshed.Clear();
        return AssetDatabase.LoadAllAssetsAtPath(MeshesPath).OfType<Mesh>().ToDictionary(mesh => mesh.name);
    }

    private static Material GetMaterial()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material != null) return material;

        material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        AssetDatabase.CreateAsset(material, MaterialPath);
        return material;
    }
}
