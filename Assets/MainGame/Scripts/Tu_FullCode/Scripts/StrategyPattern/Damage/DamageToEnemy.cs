using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageToEnemy : DamageToTarget
{
    public override void ApplyDamage(float damage, HealthComponent receive)
    {
        EnemyHealth enemyHealth = receive as EnemyHealth;
        base.ApplyDamage(damage, enemyHealth);
    }
}
