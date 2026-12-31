using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Zaklada wybrane czesci na szkielet postaci. Dziala na kazdym modelu z koscmi Mixamo z gry.</summary>
public class HeroBody : MonoBehaviour
{
    private const string RootBoneName = "mixamorig:Hips";

    // zapas, zeby postac nie znikala przy krawedzi ekranu w szerokich ruchach
    private static readonly Bounds PartBounds = new(new Vector3(0f, -0.12f, 0f), new Vector3(1.9f, 2.1f, 1.9f));

    [SerializeField] private HeroPartsSO parts;

    // kazda zalozona raz czesc zostaje na postaci wylaczona: podmiana siatki w jednym rendererze psuje rysowanie
    private readonly Dictionary<Mesh, SkinnedMeshRenderer> wornParts = new();
    private Dictionary<string, Transform> bones;
    private Texture2D palette;
    private Material material;
    private Mesh mergedMesh;

    public void Show(HeroLook look) => Show(parts, look);

    public void Show(HeroPartsSO heroParts, HeroLook look)
    {
        parts = heroParts;
        Prepare();

        parts.FillPalette(palette, look);

        foreach (SkinnedMeshRenderer part in wornParts.Values) part.enabled = false;

        foreach (HeroPartsSO.Part part in parts.always) Wear(part.mesh);

        Wear(parts.faces[look.face].mesh);
        if (look.hair > 0) Wear(parts.hairs[look.hair - 1].mesh);

        SkinnedMeshRenderer[] beard = parts.beards[look.beard].meshPerFace;
        if (look.face < beard.Length) Wear(beard[look.face]);

        HeroPartsSO.TopPart top = parts.tops[look.top];
        Wear(look.wound < top.meshPerWound.Length ? top.meshPerWound[look.wound] : top.mesh);

        if (parts.isZombie)
        {
            Wear(parts.wounds[look.wound].mesh);
            Wear(parts.arms[look.arms].mesh);
        }

        HeroPartsSO.PantsPart pants = parts.pants[look.pants];
        HeroPartsSO.BootsPart boots = parts.boots[look.boots];
        Wear(boots.isTall && pants.tuckedMesh != null ? pants.tuckedMesh : pants.mesh);
        Wear(boots.mesh);
    }

    /// <summary>Na stale ubiera postac w grze. Czesci lacza sie w jeden model, zeby rysowala sie raz, a nie siedem razy.</summary>
    public void Dress(HeroLookSO hero)
    {
        Show(hero.parts, hero.look);
        MergeParts(hero.name);
    }

    private void Prepare()
    {
        if (bones != null) return;

        bones = new Dictionary<string, Transform>();
        foreach (Transform bone in GetComponentsInChildren<Transform>(true)) bones.TryAdd(bone.name, bone);

        palette = HeroPartsSO.CreatePalette();
        material = new Material(parts.material) { hideFlags = HideFlags.DontSave };
        material.mainTexture = palette;
    }

    private void Wear(SkinnedMeshRenderer source)
    {
        if (source == null) return;

        if (!wornParts.TryGetValue(source.sharedMesh, out SkinnedMeshRenderer part))
        {
            part = CreatePart(source);
            wornParts.Add(source.sharedMesh, part);
        }

        part.enabled = true;
    }

    private SkinnedMeshRenderer CreatePart(SkinnedMeshRenderer source)
    {
        Transform[] sourceBones = source.bones;
        var ownBones = new Transform[sourceBones.Length];
        for (int i = 0; i < ownBones.Length; i++)
        {
            if (!bones.TryGetValue(sourceBones[i].name, out ownBones[i]))
                Debug.LogError($"{name}: brak kosci {sourceBones[i].name} dla czesci {source.name}", this);
        }

        return AddRenderer(source.name, source.sharedMesh, ownBones);
    }

    private SkinnedMeshRenderer AddRenderer(string partName, Mesh mesh, Transform[] meshBones)
    {
        var part = new GameObject(partName).AddComponent<SkinnedMeshRenderer>();
        part.transform.SetParent(transform, false);
        part.gameObject.layer = gameObject.layer;
        part.sharedMaterial = material;
        part.sharedMesh = mesh;
        part.bones = meshBones;
        part.rootBone = bones[RootBoneName];
        part.localBounds = PartBounds;
        return part;
    }

    private void MergeParts(string heroName)
    {
        SkinnedMeshRenderer[] worn = wornParts.Values.ToArray();

        // kosci i pozycje spoczynkowe ida w tej samej kolejnosci co laczone siatki
        mergedMesh = new Mesh { name = heroName, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mergedMesh.CombineMeshes(worn.Select(part => new CombineInstance { mesh = part.sharedMesh }).ToArray(), true, false);
        mergedMesh.UploadMeshData(true);

        SkinnedMeshRenderer body = AddRenderer(heroName, mergedMesh, worn.SelectMany(part => part.bones).ToArray());

        foreach (SkinnedMeshRenderer part in worn)
        {
            part.enabled = false;
            Destroy(part.gameObject);
        }

        wornParts.Clear();
        wornParts.Add(mergedMesh, body);
    }

    private void OnDestroy()
    {
        Destroy(palette);
        Destroy(material);
        Destroy(mergedMesh);
    }
}
