using UnityEngine;

/// <summary>Poza postaci w menu wyboru: animacja, bron w prawej dloni i rekwizyt (np. skrzynia do siedzenia).</summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Preview Pose")]
public class PreviewPoseSO : ScriptableObject
{
    public RuntimeAnimatorController controller;

    [Tooltip("Czy glowa patrzy w kamere. Wylacz, gdy animacja sama rusza glowa.")]
    public bool lookAtCamera = true;

    [Header("Weapon in right hand")]
    [Tooltip("Moze byc pusta.")]
    public GameObject weaponPrefab;
    public Vector3 weaponPosition;
    public Vector3 weaponRotation;

    [Header("Prop")]
    [Tooltip("Moze byc pusty.")]
    public GameObject propPrefab;
    public Vector3 propPosition;
    public Vector3 propRotation;
    public Vector3 propScale = Vector3.one;
}
