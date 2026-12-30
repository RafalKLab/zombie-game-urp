using UnityEngine;

public class AiTarget : MonoBehaviour
{
    [SerializeField] private Faction faction;
    [SerializeField] private Transform aimPoint;

    // skradanie: kucajacego widac tylko z bliska i tylko z przodu
    private const float SneakRange = 0.4f;
    private const float SneakViewAngle = 130f;

    /// <summary>Kuca i nie halasuje. Ustawia to sterowanie gracza.</summary>
    public bool IsSneaking { get; set; }
    /// <summary>Nikt go nie widzi, np. w czasie scenki.</summary>
    public bool IsHidden { get; set; }

    /// <summary>Z jakiej odleglosci widac ten cel komus, kto normalnie widzi na tyle metrow.</summary>
    public float GetNoticeRadius(float radius)
    {
        if (IsHidden) return 0f;
        return IsSneaking ? radius * SneakRange : radius;
    }

    /// <summary>Czy ktos, kto rozglada sie w tym promieniu, zauwazy ten cel.</summary>
    public bool CanBeNoticedBy(Transform observer, float radius)
    {
        if (IsHidden) return false;
        if (!IsSneaking) return true;

        Vector3 toMe = transform.position - observer.position;
        toMe.y = 0f;
        return toMe.magnitude <= GetNoticeRadius(radius) && Vector3.Angle(observer.forward, toMe) <= SneakViewAngle * 0.5f;
    }

    public Faction GetFaction()
    {
        return faction;
    }

    public Transform GetAimPoint()
    {
        return aimPoint ?? transform;
    }
    public void SetFaction(Faction faction)
    {
        this.faction = faction;
    }
}


