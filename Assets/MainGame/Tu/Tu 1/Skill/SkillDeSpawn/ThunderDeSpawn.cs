using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderDeSpawn : SkillObjDeSpawn
{
    private ThunderBallSkill thunderBallSkill;
    private void Awake()
    {
        thunderBallSkill = GetComponentInParent<ThunderBallSkill>();
    }
    protected override void Start()
    {
        SetParentDespawn(thunderBallSkill);
        base.Start();
    }
}
