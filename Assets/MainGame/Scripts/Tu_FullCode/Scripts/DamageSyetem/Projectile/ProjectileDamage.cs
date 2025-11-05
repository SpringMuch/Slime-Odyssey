using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileDamage : DamageSystem
{

    protected override void Start()
    {
        damageAmount = 4;
        base.Start();
    }
    void Reset()
    {
        damageAmount = 4;
    }
}
