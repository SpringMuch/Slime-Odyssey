using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterHangEffect : EffectBase
{
    protected override void Start()
    {
        base.Start();
        //damageType = DamageType.player;
        timeEffect = 3f;
    }
    void Reset()
    {
        timeEffect = 3f;
    }
}
