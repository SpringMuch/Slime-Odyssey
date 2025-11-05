using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthDeSpawn : SkillObjDeSpawn
{
    private EarthSkill earthSkill;
    private void Awake()
    {
        earthSkill = transform.parent.GetComponent<EarthSkill>();
    }
    protected override void Start()
    {
        SetParentDespawn(earthSkill);
        base.Start();
    }
}
