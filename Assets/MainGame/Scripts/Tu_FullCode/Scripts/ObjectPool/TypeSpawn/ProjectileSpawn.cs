using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileSpawn : Spawns<ProjectileBase>
{
    public override string GetSpawnType()
    {
        return Const.PROJECTILE;
    }
}
