using UnityEngine;

/// <summary>Kawalek rozbitego mebla: lezy chwile, zmniejsza sie i znika.</summary>
public class DebrisPiece : MonoBehaviour
{
    private const float ShrinkTime = 0.5f;

    private float removeAt;
    private Vector3 fullScale;
    private Mesh ownedMesh;

    public void Init(float lifetime, Mesh meshToDestroy)
    {
        removeAt = Time.time + lifetime;
        fullScale = transform.localScale;
        ownedMesh = meshToDestroy;
    }

    private void Update()
    {
        float left = removeAt - Time.time;
        if (left <= 0f) Destroy(gameObject);
        else if (left < ShrinkTime) transform.localScale = fullScale * (left / ShrinkTime);
    }

    private void OnDestroy()
    {
        if (ownedMesh != null) Destroy(ownedMesh);
    }
}
