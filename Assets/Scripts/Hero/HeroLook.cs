using System;

/// <summary>Wyglad jednego czlowieka albo zombie: numery czesci i kolorow z HeroPartsSO.</summary>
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

    // tylko zombie
    public int wound;
    public int arms;
    /// <summary>0 = bez krwi na ubraniu, 1 = troche, 2 = duzo.</summary>
    public int blood;
    /// <summary>0 = czyste ubranie, 1 = brudne.</summary>
    public int dirt;

    public HeroLook Clone() => (HeroLook)MemberwiseClone();
}
