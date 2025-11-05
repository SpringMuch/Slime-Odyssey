using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderBallSkill : ProjectileBase
{
    private SkillObjDeSpawn deSpawn;
    public SkillObjDeSpawn DeSpawn => deSpawn;
    private void Awake()
    {
        deSpawn = GetComponentInChildren<SkillObjDeSpawn>();
    }
    public override string GetObjectName()
    {
        return Const.THUNDERBALLSKILL;
    }
}
