using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Walka na piesci i nogi: wszystkie ciosy, serie i od ktorego poziomu Fighting postac je zna.
/// Jeden plik dla calej gry: Resources/UnarmedStyle.
/// </summary>
[CreateAssetMenu(menuName = "ScriptableObjects/UnarmedStyle")]
public class UnarmedStyleSO : ScriptableObject
{
    [Serializable]
    public class Series
    {
        [Range(1, 10)] public int unlockLevel = 1;
        [Tooltip("Nazwy ciosow po kolei.")]
        public string[] strikes;
    }

    private const int MaxLevel = 10;
    // serie o tyle poziomow latwiejsze wprawny juz porzuca
    private const int ForgottenAfter = 5;

    [Header("Strikes")]
    public UnarmedStrike[] strikes;
    public Series[] series;
    [Tooltip("Tym dobija lezacego. Lezacy zombie ginie od jednego trafienia.")]
    public UnarmedStrike finisher;
    [Tooltip("Napis przy awansie: co nowego umie na 2., 3. ... 10. poziomie.")]
    public string[] newMoves;
    [Min(0.05f)] public float heavyHoldTime = 0.22f;
    public LayerMask targetableMask;

    [Header("Level 1 (na 10. poziomie wszystko = 1)")]
    [Range(0.1f, 1f)] public float beginnerSpeed = 0.78f;
    [Range(0.1f, 1f)] public float beginnerDamage = 0.65f;
    [Range(0f, 1f)] public float beginnerKnockdown = 0.3f;

    [Header("Block")]
    public MeleeBlock block = new MeleeBlock();
    [Range(1, 10)] public int skilledBlockLevel = 6;
    [Tooltip("Lepszy blok, ma tez idealny blok.")]
    public MeleeBlock skilledBlock = new MeleeBlock();

    [Header("Effects")]
    [Tooltip("Krew i dzwieki obrony, wspolne z bronia biala.")]
    public MeleeEffectsSO effects;
    public AudioClip[] hitSounds;
    [Range(0f, 1f)] public float hitVolume = 0.8f;
    [Range(0f, 1f)] public float swingVolume = 0.25f;

    private static UnarmedStyleSO loaded;
    public static UnarmedStyleSO Current => loaded != null ? loaded : loaded = Resources.Load<UnarmedStyleSO>("UnarmedStyle");

    public float SpeedAt(int level) => Mathf.Lerp(beginnerSpeed, 1f, Part(level));
    public float DamageAt(int level) => Mathf.Lerp(beginnerDamage, 1f, Part(level));
    public float KnockdownAt(int level) => Mathf.Lerp(beginnerKnockdown, 1f, Part(level));
    public MeleeBlock BlockAt(int level) => level >= skilledBlockLevel ? skilledBlock : block;

    private static float Part(int level) => (level - 1f) / (MaxLevel - 1f);

    public string NewMoveAt(int level) =>
        newMoves != null && level >= 2 && level - 2 < newMoves.Length ? newMoves[level - 2] : "Skill improved";

    public UnarmedStrike Find(string strikeName) => Array.Find(strikes, strike => strike.name == strikeName);

    /// <summary>Losowa znana seria. Trudniejsze wypadaja czesciej.</summary>
    public Series PickSeries(int level, Series previous) => Pick(series, s => s.unlockLevel, s => s.unlockLevel <= level && s.unlockLevel >= level - ForgottenAfter, previous);

    public UnarmedStrike PickStrike(StrikeUse use, int level, bool armed, UnarmedStrike previous) =>
        Pick(strikes, s => s.unlockLevel, s => (s.use & use) != 0 && s.unlockLevel <= level && (!armed || s.withWeapon), previous);

    private static T Pick<T>(T[] all, Func<T, int> weight, Predicate<T> allowed, T previous) where T : class
    {
        List<T> known = new List<T>(Array.FindAll(all, allowed));
        // drugi raz z rzedu to samo tylko wtedy, gdy nie ma wyboru
        if (known.Count > 1) known.Remove(previous);

        float total = 0f;
        foreach (T item in known) total += weight(item);
        float pick = UnityEngine.Random.Range(0f, total);
        foreach (T item in known)
        {
            pick -= weight(item);
            if (pick <= 0f) return item;
        }
        return known.Count > 0 ? known[known.Count - 1] : null;
    }

    public void PlaySwing(Vector3 point)
    {
        if (effects != null && effects.swingSound != null) AudioSource.PlayClipAtPoint(effects.swingSound, point, swingVolume);
    }

    public void PlayHit(Vector3 point, bool heavy)
    {
        if (hitSounds == null || hitSounds.Length == 0) return;

        // ostatni dzwiek jest najciezszy
        int light = Mathf.Max(1, hitSounds.Length - 1);
        AudioClip clip = heavy ? hitSounds[hitSounds.Length - 1] : hitSounds[UnityEngine.Random.Range(0, light)];
        AudioSource.PlayClipAtPoint(clip, point, hitVolume);
    }
}
