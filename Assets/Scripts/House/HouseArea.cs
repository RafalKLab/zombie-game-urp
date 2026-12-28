using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Umowna zasada: do domu wchodza tylko ludzie. Wnetrze ma na NavMesh wlasny obszar "House" (Navigation, Areas),
/// a zombie maja go wylaczony. W scenach bez takiego obszaru nic to nie zmienia.
/// </summary>
public static class HouseArea
{
    private const string AreaName = "House";
    // lezacy w lozku i wchodzacy po drabinie sa kawalek nad podloga
    private const float SampleRadius = 2.5f;

    public static int Mask
    {
        get
        {
            int area = NavMesh.GetAreaFromName(AreaName);
            return area < 0 ? 0 : 1 << area;
        }
    }

    public static bool IsInside(Vector3 position)
    {
        int mask = Mask;
        if (mask == 0 || !NavMesh.SamplePosition(position, out NavMeshHit inside, SampleRadius, mask)) return false;

        // na progu decyduje to, co jest blizej
        return !NavMesh.SamplePosition(position, out NavMeshHit outside, SampleRadius, ~mask) || inside.distance < outside.distance;
    }
}
