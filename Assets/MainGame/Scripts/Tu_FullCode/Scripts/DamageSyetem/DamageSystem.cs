using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum DamageType
{
    player = 0,
    enemy = 1,
}
public abstract class DamageSystem : MonoBehaviour
{
    [SerializeField] protected float damageAmount;
    [SerializeField] protected DamageType damageType;
    protected DamageStrategyPattern damageStrategyPattern;

    protected virtual void Start()
    {
        SetDamageType();
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        HealthComponent health = collision.GetComponent<HealthComponent>();
        damageStrategyPattern.ApplyDamage(damageAmount, health);
    }
    public void SetDamageType()
    {
        switch (damageType)
        {
            case DamageType.player:
                damageStrategyPattern = new DamageStrategyPattern(new DamageToEnemy());
                break;
            case DamageType.enemy:
                damageStrategyPattern = new DamageStrategyPattern(new DamageToPlayer());
                break;
            default:
                break;
        }
    }
    public void SetType(DamageType damageType)
    {
        this.damageType = damageType;
    }
    public void Configure(float dmg, DamageType type)
    {
        
        damageAmount = dmg;
        damageType = type;
        SetDamageType();
    }
}
