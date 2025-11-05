using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageStrategyPattern
{
    private IDamageStrategy damage;

    public DamageStrategyPattern(IDamageStrategy damage)
    {
        this.damage = damage;
    }
     public void SetDamageStrategy(IDamageStrategy damage)
    {
        this.damage = damage;
    }
    public void ApplyDamage(float damageAmount ,HealthComponent target)
    {
        damage.ApplyDamage(damageAmount, target);
    }
}
