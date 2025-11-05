using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HealthComponent : MonoBehaviour
{
    //event
    public event System.Action OnDead;
    public event System.Action OnDamage;

    [SerializeField] protected float maxHealth;
    [SerializeField] protected float currentHealth;
    //get
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    protected virtual void Awake()
    {
        if (maxHealth <= 0) maxHealth = 1;
        if (currentHealth <= 0 || currentHealth > maxHealth) currentHealth = maxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        if (IsDead()) return;

        currentHealth -= damageAmount;
        OnDamage?.Invoke();

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDead?.Invoke();
        }
    }
    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }
    public bool IsDead()=>currentHealth <= 0;

}
