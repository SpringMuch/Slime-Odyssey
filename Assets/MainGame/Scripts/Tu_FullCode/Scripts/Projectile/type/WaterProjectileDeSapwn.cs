using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterProjectileDeSapwn : ProjectileDeSpawn
{
    private WaterProjectile waterProjectile;
    
    private void Awake() {
        waterProjectile = transform.parent.GetComponent<WaterProjectile>();
    }

    protected override void Start()
    {
        SetParentDespawn(waterProjectile);
        base.Start();
    }
}
