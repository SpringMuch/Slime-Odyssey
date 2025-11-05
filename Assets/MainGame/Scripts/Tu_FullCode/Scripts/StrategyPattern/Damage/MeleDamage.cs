using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleDamage : IDamageStrategy
{
    private Transform deal;
    private float rangeDamage;
    private DamageToTarget damageToTarget;

    public MeleDamage(Transform deal, float rangeDamage, DamageToTarget damageToTarget)
    {
        this.deal = deal;
        this.rangeDamage = rangeDamage;
        this.damageToTarget = damageToTarget;
    }

    public void ApplyDamage(float damage, HealthComponent health)
    {
        if (Vector2.Distance(deal.position, health.transform.position) < rangeDamage)
        {
            damageToTarget.ApplyDamage(damage, health);
        }
    }
}
