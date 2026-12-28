using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/ResourceType")]
public class ResourceTypeSO : ScriptableObject
{
    [Header("Visual")]
    public string displayName;
    public Sprite icon;
    public Color color = Color.white;
}
