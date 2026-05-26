using UnityEngine;
using System;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    float currentHealth;
    public event Action OnDeath;
    bool dead = false;

    void Start() 
    { 
    }

    public void TakeDamage(float amount)
    {
        if (dead) 
            return;
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            dead = true;
            OnDeath?.Invoke();
            Destroy(gameObject);
        }
    }
}
