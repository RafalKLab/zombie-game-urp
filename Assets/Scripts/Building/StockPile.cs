using UnityEngine;

/// <summary>Widoczny zapas jednego zasobu bazy, np. kanistry albo deski. Im wiecej w bazie, tym wiecej rzeczy tu stoi.</summary>
public class StockPile : MonoBehaviour
{
    [SerializeField] private ResourceTypeSO resource;
    [Tooltip("Ile zasobu to jedna rzecz z listy Pieces.")]
    [SerializeField, Min(1)] private int unitsPerPiece = 10;
    [Tooltip("Od pierwszej do ostatniej. Wiecej niz jest na liscie nie widac.")]
    [SerializeField] private GameObject[] pieces;
    [Tooltip("Pojedyncze sztuki na to, co nie wypelnia calej rzeczy, np. puszki. Puste = zaczeta rzecz stoi juz cala.")]
    [SerializeField] private GameObject[] singles;

    public ResourceTypeSO Resource => resource;

    public void Show(int amount)
    {
        bool hasSingles = singles.Length > 0;
        int full = hasSingles ? amount / unitsPerPiece : (amount + unitsPerPiece - 1) / unitsPerPiece;
        full = Mathf.Min(full, pieces.Length);

        ShowFirst(pieces, full);
        if (hasSingles) ShowFirst(singles, amount - full * unitsPerPiece);
    }

    private static void ShowFirst(GameObject[] items, int count)
    {
        for (int i = 0; i < items.Length; i++) items[i].SetActive(i < count);
    }
}
