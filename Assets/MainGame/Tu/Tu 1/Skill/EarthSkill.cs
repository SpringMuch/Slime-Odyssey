using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthSkill : ProjectileBase
{
    private SkillObjDeSpawn deSpawn;
    public SkillObjDeSpawn DeSpawn => deSpawn;
    private void Awake()
    {
        deSpawn = GetComponentInChildren<SkillObjDeSpawn>();
    }
    public void FlipSystem(int x)
    {
        if (x > 0) transform.localScale = new Vector3(1, 1, 1);
        if (x < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    public override string GetObjectName()
    {
        return Const.EARTHSKILL;
    }

}
