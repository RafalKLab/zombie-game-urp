using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    public event EventHandler<OnDiedEventArgs> OnDied;
    public class OnDiedEventArgs : EventArgs
    {
        public WeaponTypeSO killedByWeaponTypeSO;
    }

    public event EventHandler<OnDamagedEventArgs> OnDamaged;
    public class OnDamagedEventArgs : EventArgs
    {
        public float currentHealthNormalized;
    }

    /// <summary>Po leczeniu, z nowym zdrowiem 0-1.</summary>
    public event Action<float> OnHealed;

    private float maxHealth;
    private float fullMaxHealth;

    /// <summary>Najwiecej zdrowia, ile postac moze miec teraz (glod to zmniejsza).</summary>
    public float MaxHealth => maxHealth;
    /// <summary>Najwiecej zdrowia u najedzonej postaci.</summary>
    public float FullMaxHealth => fullMaxHealth;
    /// <summary>Suma otrzymanych obrazen. Glod jej nie zmienia, bo tylko obniza maksimum.</summary>
    public float DamageTaken { get; private set; }
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    private float currentHealth;
    private bool isDead;

    public void Initialize(float newMaxHealth)
    {
        maxHealth = newMaxHealth;
        fullMaxHealth = newMaxHealth;
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(float damage, float eventDelay = 0f, WeaponTypeSO weaponTypeSO = null)
    {
        if (isDead) return;

        damage = Mathf.Max(0f, damage);

        DamageTaken += damage;
        currentHealth -= damage;
        if (currentHealth < 0f) currentHealth = 0f;

        bool justDied = false;
        WeaponTypeSO killedByWeaponTypeSO = null;
        if (currentHealth <= 0f)
        {
            isDead = true;
            justDied = true;
            killedByWeaponTypeSO = weaponTypeSO;
        }

        if (eventDelay <= 0f)
        {
            OnDamaged?.Invoke(this, new OnDamagedEventArgs
            {
                currentHealthNormalized = currentHealth / maxHealth
            });

            if (justDied)
            {
                OnDied?.Invoke(this, new OnDiedEventArgs { killedByWeaponTypeSO = killedByWeaponTypeSO});
            }
        }
        else
        {
            StartCoroutine(InvokeEventsWithDelay(eventDelay, justDied, killedByWeaponTypeSO));
        }
    }


    /// <summary>Zmienia maksimum zdrowia: 1 = pelne, 0.3 = o 70% mniejsze. Nadmiar zdrowia przepada.</summary>
    public void SetMaxPart(float part)
    {
        if (isDead) return;

        maxHealth = Mathf.Max(1f, fullMaxHealth * Mathf.Clamp01(part));
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f || currentHealth >= maxHealth) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealed?.Invoke(GetNormalizedHealth());
    }

    /// <summary>Zdrowie z zapisu gry, bez zadnych zdarzen. Glod trzeba ustawic wczesniej.</summary>
    public void Restore(float health) => currentHealth = Mathf.Clamp(health, 1f, maxHealth);

    private IEnumerator InvokeEventsWithDelay(float delay, bool died, WeaponTypeSO weaponTypeSO)
    {
        yield return new WaitForSeconds(delay);

        OnDamaged?.Invoke(this, new OnDamagedEventArgs { currentHealthNormalized = currentHealth / maxHealth });

        if (died)
        {
            OnDied?.Invoke(this, new OnDiedEventArgs { killedByWeaponTypeSO = weaponTypeSO });
        }
    }

    public float GetNormalizedHealth()
    {
        return currentHealth / maxHealth;
    }
}
