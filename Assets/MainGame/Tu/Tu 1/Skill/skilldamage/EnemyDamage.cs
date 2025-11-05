using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : DamageBases
{
    public override void ApplyDamage()
    {
        Collider2D c2D = Physics2D.OverlapCircle(transform.position, radius, layerMask);
        if (c2D == null) return;
        PlayerHealth playerHealth = c2D.GetComponentInChildren<PlayerHealth>();
        if (playerHealth == null) return;
        playerHealth.TakeDamage(damage);
    }
}
