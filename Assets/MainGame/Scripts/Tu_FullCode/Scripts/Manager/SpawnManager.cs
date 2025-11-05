using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : Singleton<SpawnManager>
{
    private ProjectileSpawn projectileSpawn;
    private RainSpawn rainSpawn;

    //get
    public ProjectileSpawn ProjectileSpawn => projectileSpawn;
    public RainSpawn RainSpawn => rainSpawn;

    protected override void Awake()
    {
        base.Awake();
        projectileSpawn = GetComponentInChildren<ProjectileSpawn>();
        rainSpawn = GetComponentInChildren<RainSpawn>();
    }
}
