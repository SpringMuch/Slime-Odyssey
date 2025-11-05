using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageToPlayer : DamageToTarget
{
    public override void ApplyDamage(float damage, HealthComponent receive)
    {
        PlayerHealth playerHealth = receive as PlayerHealth;
        base.ApplyDamage(damage,playerHealth);
    }
}
