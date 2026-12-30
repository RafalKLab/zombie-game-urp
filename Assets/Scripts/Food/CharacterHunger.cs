using UnityEngine;

/// <summary>Glod jednej osoby. Zmniejsza maksymalne zdrowie i kondycje, dopoki ktos nie zje.</summary>
public class CharacterHunger : MonoBehaviour
{
    /// <summary>Ile dni z rzedu ta osoba nie jadla.</summary>
    public int MissedMeals { get; private set; }
    /// <summary>Jaka czesc zdrowia i kondycji zabral glod, 0-1.</summary>
    public float Penalty { get; private set; }

    /// <summary>Posilek kasuje caly glod i leczy podana czesc pelnego zdrowia.</summary>
    public void Eat(float healPart)
    {
        MissedMeals = 0;
        SetPenalty(0f);

        Health health = GetComponent<Health>();
        health.Heal(health.FullMaxHealth * healPart);
    }

    /// <summary>Dzien bez jedzenia. Kary ida po kolei, a gdy sie skoncza, osoba umiera. Zwraca false po smierci.</summary>
    public bool MissMeal(float[] penalties)
    {
        MissedMeals++;
        if (MissedMeals <= penalties.Length)
        {
            SetPenalty(penalties[MissedMeals - 1]);
            return true;
        }

        Health health = GetComponent<Health>();
        health.TakeDamage(health.CurrentHealth + health.MaxHealth);
        return false;
    }

    /// <summary>Glod z zapisu gry.</summary>
    public void Restore(int missedMeals, float penalty)
    {
        MissedMeals = missedMeals;
        SetPenalty(penalty);
    }

    private void SetPenalty(float penalty)
    {
        Penalty = penalty;
        GetComponent<Health>().SetMaxPart(1f - penalty);
        if (TryGetComponent(out CharacterStamina stamina)) stamina.SetMaxPart(1f - penalty);
    }
}
