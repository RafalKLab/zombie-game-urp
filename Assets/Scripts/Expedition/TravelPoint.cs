using UnityEngine;

/// <summary>Jeden na scene: skad sie wychodzi w droge i gdzie sie z niej wraca.</summary>
public class TravelPoint : MonoBehaviour
{
    [Tooltip("Tu staje osoba, ktora przyszla. Idzie jeszcze kilka metrow tam, gdzie patrzy strzalka Z.")]
    [SerializeField] private Transform arrival;
    [Tooltip("Stad odchodzi, tez w strone strzalki Z.")]
    [SerializeField] private Transform departure;
    [SerializeField] private Transform departureCamera;

    public Transform Arrival => arrival;
    public Transform Departure => departure;
    public Transform DepartureCamera => departureCamera;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        foreach (Transform point in new[] { arrival, departure })
            if (point != null) Gizmos.DrawRay(point.position + Vector3.up * 0.2f, point.forward * 5f);
    }
}
