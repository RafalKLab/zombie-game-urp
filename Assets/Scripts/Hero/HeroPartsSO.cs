using System;
using UnityEngine;
using Random = System.Random;

/// <summary>
/// Zestaw czesci i kolorow, z ktorych sklada sie ludzi albo zombie.
/// Nowa czesc: siatka do FBX z zestawem (ten sam szkielet i uklad palety) i wpis na koncu listy.
/// </summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Hero Parts")]
public class HeroPartsSO : ScriptableObject
{
    [Serializable]
    public class Part
    {
        public string name;
        public SkinnedMeshRenderer mesh;
    }

    [Serializable]
    public class TopPart : Part
    {
        [Tooltip("Tylko zombie: ta sama gora z dziura na kazda rane, w kolejnosci ran. Pusto = zawsze ta sama siatka.")]
        public SkinnedMeshRenderer[] meshPerWound;
    }

    [Serializable]
    public class PantsPart : Part
    {
        [Tooltip("Nogawki wpuszczone w wysokie buty. Pusto = ta sama siatka.")]
        public SkinnedMeshRenderer tuckedMesh;
    }

    [Serializable]
    public class BootsPart : Part
    {
        [Tooltip("Wysoka cholewka: spodnie sa wpuszczone do srodka.")]
        public bool isTall;
    }

    /// <summary>Broda jest dopasowana do kazdej twarzy osobno.</summary>
    [Serializable]
    public class Beard
    {
        public string name;
        [Tooltip("Zarost namalowany na skorze.")]
        [Range(0f, 1f)] public float stubble;
        [Tooltip("Po jednej siatce na twarz, w kolejnosci twarzy. Pusto = sam zarost.")]
        public SkinnedMeshRenderer[] meshPerFace;
    }

    [Serializable]
    public class ColorOption
    {
        public string name;
        public Color color = Color.white;
        [Tooltip("Drugi kolor: wykonczenia kurtki, mankiety spodni, podeszwa.")]
        public Color accent = Color.gray;
    }

    // Uklad palety jest wpisany w UV modeli (skrypt Blendera). Kolejnosc wierszy musi zostac.
    private enum Slot
    {
        Hair, Brow, Top, TopTrim, Shirt, Pants, PantsCuff, Boots, Sole, Scarf, Leather, Metal, Patch, Lace, EyeWhite, Iris, Pupil, HighVisibility,
        // tylko zombie
        Blood, Gore, Flesh, Bone, Dirt, Teeth, TopStain, TopStainWide, PantsStain, PantsStainWide, TopDirt, PantsDirt,
    }

    private const int PaletteSize = 64;
    private const int SkinSize = 32;
    private const float MinShade = 0.6f;
    private const float MaxShade = 1.4f;
    private const float ClothDirt = 0.55f;

    public const int BloodLevels = 3;
    public const int DirtLevels = 2;

    [Tooltip("Nazwa w kreatorze, np. Male.")]
    public string genderName;

    [Header("Parts")]
    [Tooltip("Zawsze widoczne, np. dlonie.")]
    public Part[] always;
    public Part[] faces;
    public Part[] hairs;
    public Beard[] beards;
    public TopPart[] tops;
    public PantsPart[] pants;
    public BootsPart[] boots;

    [Header("Zombie")]
    public bool isZombie;
    [Tooltip("Cialo pod ubraniem, za kazdym razem z inna rana.")]
    public Part[] wounds;
    public Part[] arms;

    [Header("Colors")]
    public ColorOption[] skinColors;
    public ColorOption[] hairColors;
    public ColorOption[] eyeColors;
    public ColorOption[] topColors;
    public ColorOption[] scarfColors;
    public ColorOption[] pantsColors;
    public ColorOption[] bootsColors;

    [Header("Fixed colors")]
    [SerializeField] private Color shirt = new(0.80f, 0.76f, 0.66f);
    [SerializeField] private Color leather = new(0.30f, 0.19f, 0.13f);
    [SerializeField] private Color metal = new(0.62f, 0.60f, 0.56f);
    [SerializeField] private Color lace = new(0.66f, 0.58f, 0.44f);
    [SerializeField] private Color eyeWhite = new(0.88f, 0.86f, 0.81f);
    [SerializeField] private Color pupil = new(0.07f, 0.06f, 0.06f);
    [Tooltip("Kamizelka drogowa i kawalki znakow.")]
    [SerializeField] private Color highVisibility = new(0.86f, 0.42f, 0.12f);
    [SerializeField] private Color lipTint = new(0.90f, 0.75f, 0.72f);
    [Tooltip("Cien malowany na twarzy: makijaz oczu i zaglebienia. Bialy = brak.")]
    [SerializeField] private Color shadeTint = Color.white;
    [Tooltip("Jasnosc brwi wzgledem wlosow.")]
    [SerializeField, Range(0.2f, 1f)] private float browShade = 0.75f;

    [Header("Zombie colors")]
    [SerializeField] private Color blood = new(0.33f, 0.04f, 0.035f);
    [Tooltip("Zaschnieta krew na ubraniu.")]
    [SerializeField] private Color driedBlood = new(0.27f, 0.035f, 0.03f);
    [Tooltip("Wnetrze ran.")]
    [SerializeField] private Color gore = new(0.36f, 0.04f, 0.035f);
    [SerializeField] private Color flesh = new(0.42f, 0.11f, 0.09f);
    [SerializeField] private Color bone = new(0.56f, 0.52f, 0.43f);
    [SerializeField] private Color dirt = new(0.16f, 0.135f, 0.11f);
    [SerializeField] private Color teeth = new(0.62f, 0.55f, 0.36f);

    [Header("Material")]
    public Material material;

    public HeroLook CreateRandom(Random random) => new()
    {
        face = random.Next(faces.Length),
        hair = random.Next(hairs.Length + 1),
        beard = random.Next(beards.Length),
        top = random.Next(tops.Length),
        pants = random.Next(pants.Length),
        boots = random.Next(boots.Length),
        skinColor = random.Next(skinColors.Length),
        hairColor = random.Next(hairColors.Length),
        eyeColor = random.Next(eyeColors.Length),
        topColor = random.Next(topColors.Length),
        scarfColor = random.Next(scarfColors.Length),
        pantsColor = random.Next(pantsColors.Length),
        bootsColor = random.Next(bootsColors.Length),
        wound = isZombie ? random.Next(wounds.Length) : 0,
        arms = isZombie ? random.Next(arms.Length) : 0,
        blood = isZombie ? random.Next(BloodLevels) : 0,
        dirt = isZombie ? random.Next(DirtLevels) : 0,
    };

    /// <summary>Po zmianie plci numery moga wyjsc poza liste drugiego zestawu.</summary>
    public void Fit(HeroLook look)
    {
        look.face %= faces.Length;
        look.hair %= hairs.Length + 1;
        look.beard %= beards.Length;
        look.top %= tops.Length;
        look.pants %= pants.Length;
        look.boots %= boots.Length;
        look.skinColor %= skinColors.Length;
        look.hairColor %= hairColors.Length;
        look.eyeColor %= eyeColors.Length;
        look.topColor %= topColors.Length;
        look.scarfColor %= scarfColors.Length;
        look.pantsColor %= pantsColors.Length;
        look.bootsColor %= bootsColors.Length;
        look.wound = isZombie ? look.wound % wounds.Length : 0;
        look.arms = isZombie ? look.arms % arms.Length : 0;
    }

    public static Texture2D CreatePalette() => new(PaletteSize, PaletteSize, TextureFormat.RGBA32, false)
    {
        name = "Hero palette",
        filterMode = FilterMode.Point,
        wrapMode = TextureWrapMode.Clamp,
        hideFlags = HideFlags.DontSave,
    };

    /// <summary>Wiersz to jeden material (od ciemnego do jasnego), a u gory jest skora: po lewej usta, po prawej zarost, w gore coraz ciemniejszy cien.</summary>
    public void FillPalette(Texture2D palette, HeroLook look)
    {
        var pixels = new Color[PaletteSize * PaletteSize];

        Color hair = Pick(hairColors, look.hairColor).color;
        ColorOption top = Pick(topColors, look.topColor);
        ColorOption trousers = Pick(pantsColors, look.pantsColor);
        ColorOption shoes = Pick(bootsColors, look.bootsColor);
        Color scarf = Pick(scarfColors, look.scarfColor).color;

        SetRow(pixels, Slot.Hair, hair);
        SetRow(pixels, Slot.Brow, hair * browShade);
        SetRow(pixels, Slot.Top, top.color);
        SetRow(pixels, Slot.TopTrim, top.accent);
        SetRow(pixels, Slot.Shirt, shirt);
        SetRow(pixels, Slot.Pants, trousers.color);
        SetRow(pixels, Slot.PantsCuff, trousers.accent);
        SetRow(pixels, Slot.Boots, shoes.color);
        SetRow(pixels, Slot.Sole, shoes.accent);
        SetRow(pixels, Slot.Scarf, scarf);
        SetRow(pixels, Slot.Leather, leather);
        SetRow(pixels, Slot.Metal, metal);
        SetRow(pixels, Slot.Patch, scarf);
        SetRow(pixels, Slot.Lace, lace);
        SetRow(pixels, Slot.EyeWhite, eyeWhite);
        SetRow(pixels, Slot.Iris, Pick(eyeColors, look.eyeColor).color);
        SetRow(pixels, Slot.Pupil, pupil);
        SetRow(pixels, Slot.HighVisibility, highVisibility);

        if (isZombie) SetZombieRows(pixels, top.color, trousers.color, look);

        SetSkin(pixels, Pick(skinColors, look.skinColor).color, hair, beards[look.beard].stubble);

        palette.SetPixels(pixels);
        palette.Apply(false);
    }

    /// <summary>Plamy na ubraniu maja wlasne wiersze: bez krwi i brudu dostaja po prostu kolor ubrania.</summary>
    private void SetZombieRows(Color[] pixels, Color top, Color trousers, HeroLook look)
    {
        SetRow(pixels, Slot.Blood, blood);
        SetRow(pixels, Slot.Gore, gore);
        SetRow(pixels, Slot.Flesh, flesh);
        SetRow(pixels, Slot.Bone, bone);
        SetRow(pixels, Slot.Dirt, dirt);
        SetRow(pixels, Slot.Teeth, teeth);

        Color dirtyTop = look.dirt > 0 ? Color.Lerp(top, dirt, ClothDirt) : top;
        Color dirtyTrousers = look.dirt > 0 ? Color.Lerp(trousers, dirt, ClothDirt) : trousers;
        SetRow(pixels, Slot.TopDirt, dirtyTop);
        SetRow(pixels, Slot.PantsDirt, dirtyTrousers);

        SetRow(pixels, Slot.TopStain, look.blood > 0 ? driedBlood : top);
        SetRow(pixels, Slot.PantsStain, look.blood > 0 ? driedBlood : trousers);
        SetRow(pixels, Slot.TopStainWide, look.blood > 1 ? driedBlood : top);
        SetRow(pixels, Slot.PantsStainWide, look.blood > 1 ? driedBlood : trousers);
    }

    private static ColorOption Pick(ColorOption[] options, int index) => options[Mathf.Clamp(index, 0, options.Length - 1)];

    private static void SetRow(Color[] pixels, Slot slot, Color color)
    {
        for (int x = 0; x < PaletteSize; x++)
        {
            pixels[(int)slot * PaletteSize + x] = Opaque(color * Mathf.Lerp(MinShade, MaxShade, x / (PaletteSize - 1f)));
        }
    }

    private void SetSkin(Color[] pixels, Color skin, Color hair, float stubble)
    {
        Color stubbleColor = Color.Lerp(skin * 0.62f, hair * 0.8f, 0.35f);

        for (int y = 0; y < SkinSize; y++)
        {
            Color shade = Color.Lerp(Color.white, shadeTint, y / (SkinSize - 1f));
            for (int x = 0; x < SkinSize; x++)
            {
                pixels[(SkinSize + y) * PaletteSize + x] = Opaque(Color.Lerp(skin, skin * lipTint, x / (SkinSize - 1f)) * shade);
                pixels[(SkinSize + y) * PaletteSize + SkinSize + x] = Opaque(Color.Lerp(skin, stubbleColor, x / (SkinSize - 1f) * stubble) * shade);
            }
        }
    }

    private static Color Opaque(Color color) =>
        new(Mathf.Clamp01(color.r), Mathf.Clamp01(color.g), Mathf.Clamp01(color.b), 1f);
}
