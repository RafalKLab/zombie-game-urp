using System;

/// <summary>Wyglad jednego czlowieka: numery czesci i kolorow z HeroPartsSO.</summary>
[Serializable]
public class HeroLook
{
    public int face;
    /// <summary>0 = lysy.</summary>
    public int hair;
    /// <summary>0 = gladko ogolony, 1 = zarost, dalej brody.</summary>
    public int beard;
    public int top;
    public int pants;
    public int boots;

    public int skinColor;
    public int hairColor;
    public int eyeColor;
    public int topColor;
    public int scarfColor;
    public int pantsColor;
    public int bootsColor;

    public HeroLook Clone() => (HeroLook)MemberwiseClone();
}
