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

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    private float currentHealth;
    private bool isDead;

    public void Initialize(float newMaxHealth)
    {
        maxHealth = newMaxHealth;
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(float damage, float eventDelay = 0f, WeaponTypeSO weaponTypeSO = null)
    {
        if (isDead) return;

        damage = Mathf.Max(0f, damage);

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


    public void Heal(float amount)
    {
        if (isDead || amount <= 0f || currentHealth >= maxHealth) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealed?.Invoke(GetNormalizedHealth());
    }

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
