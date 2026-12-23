using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Rozbija model na jego prawdziwe czesci (np. pojedyncze deski), ktore spadaja i po chwili znikaja.
/// Siatka musi miec w imporcie wlaczone Read/Write, inaczej poleca tylko drzazgi.
/// </summary>
public static class BreakIntoPieces
{
    private const int MaxPieces = 40;
    private const int IgnoreRaycastLayer = 2;

    private static Mesh chipMesh;

    public static void Break(GameObject source, Vector3 hitFrom)
    {
        int made = 0;

        foreach (MeshFilter filter in source.GetComponentsInChildren<MeshFilter>())
        {
            var renderer = filter.GetComponent<MeshRenderer>();
            if (renderer == null || !renderer.enabled || filter.sharedMesh == null) continue;

            if (filter.sharedMesh.isReadable) made += SplitMesh(filter, renderer, hitFrom, MaxPieces - made);
            else SpawnChips(renderer, hitFrom, 14);
        }
    }

    /// <summary>Kilka drzazg po ciosie.</summary>
    public static void Chips(GameObject source, Vector3 hitFrom, int count)
    {
        foreach (MeshRenderer renderer in source.GetComponentsInChildren<MeshRenderer>())
        {
            if (!renderer.enabled) continue;
            SpawnChips(renderer, hitFrom, count);
            return;
        }
    }

    private static int SplitMesh(MeshFilter filter, MeshRenderer renderer, Vector3 hitFrom, int limit)
    {
        Mesh mesh = filter.sharedMesh;
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        int[] group = FindGroups(mesh, vertices);

        // grupa -> material -> trojkaty
        var pieces = new Dictionary<int, Dictionary<int, List<int>>>();
        for (int sub = 0; sub < mesh.subMeshCount; sub++)
        {
            int[] triangles = mesh.GetTriangles(sub);
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int id = group[triangles[i]];
                if (!pieces.TryGetValue(id, out var bySub)) pieces[id] = bySub = new Dictionary<int, List<int>>();
                if (!bySub.TryGetValue(sub, out var list)) bySub[sub] = list = new List<int>();
                list.Add(triangles[i]);
                list.Add(triangles[i + 1]);
                list.Add(triangles[i + 2]);
            }
        }

        Material[] materials = renderer.sharedMaterials;
        int made = 0;

        foreach (var bySub in pieces.Values)
        {
            if (made >= limit) break;
            made++;

            var newVertices = new List<Vector3>();
            var newNormals = new List<Vector3>();
            var remap = new Dictionary<int, int>();
            var newTriangles = new List<List<int>>();
            var newMaterials = new List<Material>();

            foreach (var entry in bySub)
            {
                var list = new List<int>(entry.Value.Count);
                foreach (int old in entry.Value)
                {
                    if (!remap.TryGetValue(old, out int index))
                    {
                        remap[old] = index = newVertices.Count;
                        newVertices.Add(vertices[old]);
                        newNormals.Add(normals[old]);
                    }
                    list.Add(index);
                }
                newTriangles.Add(list);
                newMaterials.Add(materials[Mathf.Min(entry.Key, materials.Length - 1)]);
            }

            var bounds = new Bounds(newVertices[0], Vector3.zero);
            foreach (Vector3 v in newVertices) bounds.Encapsulate(v);
            for (int i = 0; i < newVertices.Count; i++) newVertices[i] -= bounds.center;

            var piece = new Mesh { subMeshCount = newTriangles.Count };
            piece.SetVertices(newVertices);
            piece.SetNormals(newNormals);
            for (int i = 0; i < newTriangles.Count; i++) piece.SetTriangles(newTriangles[i], i);
            piece.RecalculateBounds();

            Transform t = filter.transform;
            SpawnPiece(piece, true, newMaterials.ToArray(), t.TransformPoint(bounds.center), t.rotation,
                t.lossyScale, bounds.size, hitFrom, 1.4f, Random.Range(3f, 4f));
        }

        return made;
    }

    /// <summary>Laczy trojkaty, ktore stykaja sie rogami. Kazda deska wychodzi jako osobna grupa.</summary>
    private static int[] FindGroups(Mesh mesh, Vector3[] vertices)
    {
        int[] parent = new int[vertices.Length];
        var byPosition = new Dictionary<Vector3Int, int>();

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3Int key = Vector3Int.RoundToInt(vertices[i] * 5000f);
            if (byPosition.TryGetValue(key, out int first)) parent[i] = first;
            else byPosition[key] = parent[i] = i;
        }

        int Root(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }

        int[] triangles = mesh.triangles;
        for (int i = 0; i < triangles.Length; i += 3)
        {
            parent[Root(triangles[i + 1])] = Root(triangles[i]);
            parent[Root(triangles[i + 2])] = Root(triangles[i]);
        }

        for (int i = 0; i < parent.Length; i++) parent[i] = Root(i);
        return parent;
    }

    private static void SpawnChips(MeshRenderer renderer, Vector3 hitFrom, int count)
    {
        Bounds bounds = renderer.bounds;
        Vector3 origin = bounds.ClosestPoint(hitFrom + Vector3.up);
        Material[] materials = renderer.sharedMaterials;

        for (int i = 0; i < count; i++)
        {
            Vector3 size = new Vector3(Random.Range(0.05f, 0.14f), Random.Range(0.015f, 0.03f), Random.Range(0.02f, 0.04f));
            Vector3 position = origin + Random.insideUnitSphere * 0.15f;
            SpawnPiece(GetChipMesh(), false, new[] { materials[Random.Range(0, materials.Length)] }, position,
                Random.rotation, size, Vector3.one, hitFrom, 1.8f, Random.Range(1f, 1.6f));
        }
    }

    private static Mesh GetChipMesh()
    {
        if (chipMesh == null) chipMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        return chipMesh;
    }

    private static void SpawnPiece(Mesh mesh, bool ownsMesh, Material[] materials, Vector3 position, Quaternion rotation,
        Vector3 scale, Vector3 colliderSize, Vector3 hitFrom, float speed, float lifetime)
    {
        var piece = new GameObject("Debris") { layer = IgnoreRaycastLayer };
        piece.transform.SetPositionAndRotation(position, rotation);
        piece.transform.localScale = scale;
        piece.AddComponent<MeshFilter>().sharedMesh = mesh;
        piece.AddComponent<MeshRenderer>().sharedMaterials = materials;

        // troche mniejszy, zeby stykajace sie deski nie wystrzelily
        piece.AddComponent<BoxCollider>().size = colliderSize * 0.85f;

        var body = piece.AddComponent<Rigidbody>();
        body.mass = 2f;
        body.maxDepenetrationVelocity = 1f;
        // kawalki nie zaczepiaja o postacie ani o zasieg interakcji
        body.excludeLayers = LayerMask.GetMask("Targetable", "EnemyClick", "Interactable");

        Vector3 away = position - hitFrom;
        away.y = 0f;
        body.linearVelocity = away.normalized * (speed * Random.Range(0.4f, 1f))
            + Vector3.up * Random.Range(0.3f, 1.4f) + Random.insideUnitSphere * 0.4f;
        body.angularVelocity = Random.insideUnitSphere * 5f;

        piece.AddComponent<DebrisPiece>().Init(lifetime, ownsMesh ? mesh : null);
    }
}
