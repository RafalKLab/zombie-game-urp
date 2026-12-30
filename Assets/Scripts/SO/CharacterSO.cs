using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Character")]
public class CharacterSO : ScriptableObject
{
    [Header("Visual")]
    public Transform prefab;
    public Transform mesh;
    public Sprite sprite;
    [Tooltip("Poza w menu wyboru postaci. Puste = zwykle stanie.")]
    public PreviewPoseSO previewPose;
    [Tooltip("Wyglad z kreatora postaci. Wtedy prefab to wspolny CharacterHero, a mesh to mesh_hero_stage. Puste = stara postac z wlasnym modelem.")]
    public HeroLookSO hero;
    [Tooltip("Wyglad losowany raz na gre, np. napastnik przy sklepie. Uzywany, gdy Hero jest puste.")]
    public RobberLookSO randomLook;

    [Header("Identity")]
    public string characterName;

    [Header("Movement")]
    public float walkSpeed;
    public float runSpeed;

    [Header("Stats")]
    public float maxHealth;

    [Header("Shooting")]
    public float aimingTime;

    [Header("AI Settings")]
    public float enemyDetectRadius = 50;

}
