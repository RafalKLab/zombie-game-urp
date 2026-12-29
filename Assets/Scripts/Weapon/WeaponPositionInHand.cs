using UnityEngine;

/// <summary>Poprawka polozenia broni w dloni: przesuniecie i obrot wzgledem gniazda w rece.</summary>
public class WeaponPositionInHand : MonoBehaviour
{
    /// <summary>Wklada bron do gniazda w dloni razem z jej poprawka.</summary>
    public static void PlaceInHand(Transform weapon, Transform socket)
    {
        weapon.SetParent(socket, false);
        weapon.localPosition = Vector3.zero;
        weapon.localRotation = Quaternion.identity;

        WeaponPositionInHand correction = weapon.GetComponentInChildren<WeaponPositionInHand>();
        if (correction == null) return;

        weapon.localPosition = correction.transform.localPosition;
        weapon.localRotation = Quaternion.Inverse(correction.transform.localRotation);
    }
}
