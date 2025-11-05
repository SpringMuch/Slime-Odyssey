using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireDamage : DamageSystem
{
    protected override void Start()
    {
        damageAmount = 2;
        damageType = DamageType.enemy;
        base.Start();
    }
}
