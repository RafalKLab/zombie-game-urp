using System;
using UnityEngine;

public enum StrikeLimb
{
    LeftHand,
    RightHand,
    RightElbow,
    LeftFoot,
    RightFoot,
}

[Flags]
public enum StrikeUse
{
    // tylko w seriach
    None = 0,
    // po przytrzymaniu lewego przycisku
    Heavy = 1,
    // pod klawiszem kopniaka
    Kick = 2,
}

/// <summary>Jeden cios reka albo noga. Obrazenia i czasy sa dla mistrza, slabszy bije wolniej i lzej (UnarmedStyleSO).</summary>
[Serializable]
public class UnarmedStrike : MeleeAttack
{
    [Header("Unarmed")]
    [Tooltip("Nazwa, ktorej uzywaja serie.")]
    public string name;
    [Range(1, 10)] public int unlockLevel = 1;
    public StrikeUse use;
    public StrikeLimb limb;
    [Tooltip("Celuje w tulow zamiast w glowe.")]
    public bool atBody;
    [Tooltip("Skad leci cios, patrzac od bijacego: x = w prawo, y = w gore, z = do przodu. Tam odskakuje glowa trafionego.")]
    public Vector3 blow = Vector3.forward;
    [Tooltip("Z jakiej odleglosci od glowy wroga ten cios wyglada najlepiej. Postac sama do niej podchodzi albo sie cofa.")]
    [Min(0.2f)] public float distance = 0.8f;
    [Tooltip("Szansa, ze zombie sie przewroci. Na pierwszym poziomie duzo mniejsza.")]
    [Range(0f, 1f)] public float knockdown;
    [Tooltip("Kopniak dobry tez z bronia w rece.")]
    public bool withWeapon;
}
