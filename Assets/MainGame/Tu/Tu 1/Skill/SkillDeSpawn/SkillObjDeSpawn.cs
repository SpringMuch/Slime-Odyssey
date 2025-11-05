using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillObjDeSpawn : DeSapwns<ProjectileBase>
{
    protected virtual void Start()
    {
        spawn = SpawnManager.Instance.ProjectileSpawn;
    }
}
