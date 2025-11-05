using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DamageToTarget : IDamageStrategy
{
    public virtual void ApplyDamage(float damage,HealthComponent receive)
    {
        if (receive == null || damage == 0) return;
        receive.TakeDamage(damage);
    }
}
