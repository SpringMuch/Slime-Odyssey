using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainDamage : DamageSystem
{
    protected override void Start()
    {
        damageAmount = 2;
        damageType = DamageType.player;
        base.Start();
    }
    void Reset()
    {
        damageAmount = 2;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();
        if (enemyHealth == null) return;
        enemyHealth.TakeDamage(damageAmount);
    }
}
