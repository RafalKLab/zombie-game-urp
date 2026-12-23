using UnityEngine;

/// <summary>
/// Czesc ciala z wlasnym mnoznikiem obrazen (np. glowa, tulow, reka). Stoi na tym samym obiekcie co collider.
/// Mnoznik dziala przy strzalach gracza, AI zadaje zwykle obrazenia.
/// </summary>
public class HitZone : MonoBehaviour
{
    [SerializeField, Min(0f)] private float damageMultiplier = 1f;

    public float DamageMultiplier => damageMultiplier;
}
