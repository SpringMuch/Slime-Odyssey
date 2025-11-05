using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileDeSpawn : DeSapwnByTime<ProjectileBase>
{
    protected virtual void Start()
    {
        spawn = SpawnManager.Instance.ProjectileSpawn;
    }
}
