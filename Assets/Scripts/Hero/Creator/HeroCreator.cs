using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif

/// <summary>Scena CharacterCreator: skladanie ludzi i zombie z czesci, losowanie, tlum i tworzenie postaci z imieniem.</summary>
public class HeroCreator : MonoBehaviour
{
    private const string PeopleFolder = "Assets/ScriptableObjects/HeroLooks";
    private const string ZombieFolder = "Assets/ScriptableObjects/ZombieLooks";

    private static readonly string[] BloodNames = { "None", "Some", "A lot" };
    private static readonly string[] DirtNames = { "Clean", "Dirty" };

    [Tooltip("Po jednym zestawie czesci na plec, potem zestawy zombie.")]
    [SerializeField] private HeroPartsSO[] genders;
    [Tooltip("Model z koscmi i Animatorem, na ktory zakladane sa czesci.")]
    [SerializeField] private HeroBody bodyPrefab;
    [SerializeField] private HeroCreatorCamera creatorCamera;
    [SerializeField] private HeroPoser.Pose[] poses;
    [SerializeField] private HeroPoser.Pose[] zombiePoses;

    [Header("Crowd")]
    [SerializeField] private int crowdSize = 12;
    [SerializeField] private int crowdColumns = 6;
    [SerializeField] private Vector2 crowdSpacing = new(1.05f, 1.5f);

    [Header("UI")]
    [SerializeField] private HeroCreatorRowUI rowPrefab;
    [SerializeField] private Transform partRows;
    [SerializeField] private Transform colorRows;
    [SerializeField] private Transform otherRows;
    [SerializeField] private Button randomButton;
    [SerializeField] private Button crowdButton;
    [SerializeField] private TextMeshProUGUI crowdButtonText;
    [SerializeField] private Button createButton;
    [SerializeField] private HeroNameWindowUI nameWindow;
    [SerializeField] private Button bodyButton;
    [SerializeField] private Button faceButton;
    [SerializeField] private TextMeshProUGUI statusText;

    private readonly System.Random random = new();
    private readonly List<GameObject> crowd = new();
    private readonly List<HeroLookSO> saved = new();
    private Action refreshRows;

    private HeroPartsSO parts;
    private HeroLook look = new() { hair = 1 };
    private HeroBody hero;
    private HeroPoser poser;
    private Transform headBone;
    private int poseIndex;
    private int savedIndex = -1;

    private HeroPoser.Pose[] Poses => parts.isZombie ? zombiePoses : poses;

    private void Start()
    {
        parts = genders[0];
        hero = Instantiate(bodyPrefab, transform);
        poser = hero.gameObject.AddComponent<HeroPoser>();

        // w tlumie postac jest wylaczona i Animator nie oddaje kosci
        headBone = hero.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.Head);

        AddRow(partRows, "Gender", () => genders.Length, () => Array.IndexOf(genders, parts), SetGender, v => (genders[v].genderName, null));
        AddPartRow("Face", () => parts.faces.Select(p => p.name), () => look.face, v => look.face = v);
        AddPartRow("Hair", () => parts.hairs.Select(p => p.name).Prepend("Bald"), () => look.hair, v => look.hair = v);
        AddPartRow("Beard", () => parts.beards.Select(p => p.name), () => look.beard, v => look.beard = v);
        AddPartRow("Top", () => parts.tops.Select(p => p.name), () => look.top, v => look.top = v);
        AddPartRow("Pants", () => parts.pants.Select(p => p.name), () => look.pants, v => look.pants = v);
        AddPartRow("Boots", () => parts.boots.Select(p => p.name), () => look.boots, v => look.boots = v);

        AddPartRow("Wound", () => parts.wounds.Select(p => p.name), () => look.wound, v => look.wound = v);
        AddPartRow("Arms", () => parts.arms.Select(p => p.name), () => look.arms, v => look.arms = v);

        AddColorRow("Skin", () => parts.skinColors, () => look.skinColor, v => look.skinColor = v);
        AddColorRow("Hair", () => parts.hairColors, () => look.hairColor, v => look.hairColor = v);
        AddColorRow("Eyes", () => parts.eyeColors, () => look.eyeColor, v => look.eyeColor = v);
        AddColorRow("Top", () => parts.topColors, () => look.topColor, v => look.topColor = v);
        AddColorRow("Accent", () => parts.scarfColors, () => look.scarfColor, v => look.scarfColor = v);
        AddColorRow("Pants", () => parts.pantsColors, () => look.pantsColor, v => look.pantsColor = v);
        AddColorRow("Boots", () => parts.bootsColors, () => look.bootsColor, v => look.bootsColor = v);
        AddRow(colorRows, "Blood", () => parts.isZombie ? BloodNames.Length : 0, () => look.blood, v => look.blood = v, v => (BloodNames[v], null));
        AddRow(colorRows, "Dirt", () => parts.isZombie ? DirtNames.Length : 0, () => look.dirt, v => look.dirt = v, v => (DirtNames[v], null));

        AddRow(otherRows, "Animation", () => Poses.Length, () => poseIndex, v =>
        {
            poseIndex = v;
            ShowPose();
        }, v => (Poses[v].name, null));
        AddSavedRow();

        randomButton.onClick.AddListener(Randomize);
        crowdButton.onClick.AddListener(ToggleCrowd);
        bodyButton.onClick.AddListener(creatorCamera.ShowBody);
        faceButton.onClick.AddListener(creatorCamera.ShowFace);
        createButton.onClick.AddListener(OpenNameWindow);
        createButton.interactable = Application.isEditor;

        statusText.text = string.Empty;
        Refresh();
        ShowPose();
    }

    private void SetGender(int index)
    {
        ChangeParts(genders[index]);
        savedIndex = -1;
    }

    private void ChangeParts(HeroPartsSO newParts)
    {
        bool isOtherKind = newParts.isZombie != parts.isZombie;
        parts = newParts;
        parts.Fit(look);
        creatorCamera.Head = parts.isZombie ? headBone : null;
        if (!isOtherKind) return;

        // ludzie i zombie maja osobne animacje
        poseIndex = 0;
        ShowPose();
        if (creatorCamera.IsCrowd) FillCrowd();
    }

    private void AddPartRow(string label, Func<IEnumerable<string>> names, Func<int> get, Action<int> set) =>
        AddRow(partRows, label, () => names().Count(), get, set, v => (names().ElementAt(v), null));

    private void AddColorRow(string label, Func<HeroPartsSO.ColorOption[]> options, Func<int> get, Action<int> set) =>
        AddRow(colorRows, label, () => options().Length, get, set, v => (options()[v].name, options()[v].color));

    private void AddRow(Transform parent, string label, Func<int> count, Func<int> get, Action<int> set, Func<int, (string, Color?)> describe)
    {
        HeroCreatorRowUI row = Instantiate(rowPrefab, parent);
        row.Setup(label, step =>
        {
            set((get() + step + count()) % count());
            Refresh();
        });
        refreshRows += () =>
        {
            // jedna opcja to zaden wybor, np. broda u kobiet
            row.gameObject.SetActive(count() > 1);
            if (count() == 0) return;

            (string value, Color? color) = describe(get());
            row.SetValue($"{value}  <alpha=#70>{get() + 1}/{count()}", color);
        };
    }

    private void Randomize()
    {
        look = parts.CreateRandom(random);
        savedIndex = -1;
        Refresh();
        if (creatorCamera.IsCrowd) FillCrowd();
    }

    private void Refresh()
    {
        hero.Show(parts, look);
        refreshRows?.Invoke();
    }

    private void ShowPose()
    {
        if (hero.gameObject.activeSelf) poser.Play(Poses[poseIndex]);
        foreach (GameObject person in crowd) person.GetComponent<HeroPoser>().Play(Poses[poseIndex], (float)random.NextDouble());
    }

    private void ToggleCrowd()
    {
        creatorCamera.IsCrowd = !creatorCamera.IsCrowd;
        crowdButtonText.text = creatorCamera.IsCrowd ? "One person" : $"Crowd of {crowdSize}";
        hero.gameObject.SetActive(!creatorCamera.IsCrowd);

        if (creatorCamera.IsCrowd) FillCrowd();
        else ClearCrowd();

        // wylaczony Animator gubi poze
        if (hero.gameObject.activeSelf) poser.Play(Poses[poseIndex]);
    }

    private void FillCrowd()
    {
        ClearCrowd();

        HeroPartsSO[] sameKind = genders.Where(set => set.isZombie == parts.isZombie).ToArray();
        int rows = Mathf.CeilToInt(crowdSize / (float)crowdColumns);
        for (int i = 0; i < crowdSize; i++)
        {
            float x = (i % crowdColumns - (crowdColumns - 1) * 0.5f) * crowdSpacing.x;
            float z = (i / crowdColumns - (rows - 1) * 0.5f) * -crowdSpacing.y;

            // drugi rzad stoi w przerwach pierwszego
            if (i / crowdColumns % 2 == 1) x += crowdSpacing.x * 0.5f;

            HeroBody person = Instantiate(bodyPrefab, new Vector3(x, 0f, z), Quaternion.identity, transform);
            HeroPartsSO personParts = sameKind[random.Next(sameKind.Length)];
            person.Show(personParts, personParts.CreateRandom(random));
            person.gameObject.AddComponent<HeroPoser>().Play(Poses[poseIndex], (float)random.NextDouble());
            crowd.Add(person.gameObject);
        }
    }

    private void ClearCrowd()
    {
        foreach (GameObject person in crowd) Destroy(person);
        crowd.Clear();
    }

    private void AddSavedRow()
    {
#if UNITY_EDITOR
        foreach (string folder in new[] { PeopleFolder, ZombieFolder }.Where(AssetDatabase.IsValidFolder))
        {
            saved.AddRange(AssetDatabase.FindAssets($"t:{nameof(HeroLookSO)}", new[] { folder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<HeroLookSO>(AssetDatabase.GUIDToAssetPath(guid)))
                .OrderBy(asset => asset.name));
        }
#endif

        HeroCreatorRowUI row = Instantiate(rowPrefab, otherRows);
        row.Setup("Saved", step =>
        {
            if (saved.Count == 0) return;

            savedIndex = savedIndex < 0 ? (step > 0 ? 0 : saved.Count - 1) : (savedIndex + step + saved.Count) % saved.Count;
            look = saved[savedIndex].look.Clone();
            ChangeParts(saved[savedIndex].parts != null ? saved[savedIndex].parts : parts);
            Refresh();
        });
        refreshRows += () => row.SetValue(savedIndex >= 0 ? saved[savedIndex].name : saved.Count == 0 ? "None" : $"{saved.Count} saved");
    }

    private void OpenNameWindow()
    {
        // w tlumie nie widac osoby, ktora powstanie
        if (creatorCamera.IsCrowd) ToggleCrowd();
        nameWindow.Open(savedIndex >= 0 ? saved[savedIndex].name : string.Empty, Create);
    }

    /// <summary>Zapisuje postac do pliku z jej imieniem. Zwraca tekst bledu albo null.</summary>
    private string Create(string heroName)
    {
#if UNITY_EDITOR
        int index = saved.FindIndex(asset => string.Equals(asset.name, heroName, StringComparison.OrdinalIgnoreCase));
        if (index >= 0 && index != savedIndex) return $"{saved[index].name} already exists";

        bool isNew = index < 0;
        HeroLookSO hero = isNew ? ScriptableObject.CreateInstance<HeroLookSO>() : saved[index];
        hero.heroName = isNew ? heroName : hero.name;
        hero.parts = parts;
        hero.look = look.Clone();

        if (isNew)
        {
            string folder = parts.isZombie ? ZombieFolder : PeopleFolder;
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
            AssetDatabase.CreateAsset(hero, $"{folder}/{heroName}.asset");
            saved.Add(hero);
            savedIndex = saved.Count - 1;
        }

        EditorUtility.SetDirty(hero);
        AssetDatabase.SaveAssetIfDirty(hero);
        statusText.text = isNew ? $"{hero.name} created" : $"{hero.name} updated";
        refreshRows();
        return null;
#else
        return "Works only in the Unity editor";
#endif
    }
}
