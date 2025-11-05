using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamage : DamageBases
{
    public override void ApplyDamage()
    {
        Collider2D c2D = Physics2D.OverlapCircle(transform.position, radius, layerMask);
        if (c2D == null) return;
        EnemyHealth enemyHealth = c2D.GetComponentInChildren<EnemyHealth>();
        if (enemyHealth == null) return;
        enemyHealth.TakeDamage(damage);
    }
}
