using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthProjectileDeSapwn : ProjectileDeSpawn
{
     private EarthProjectile waterProjectile;
    
    private void Awake() {
        waterProjectile = transform.parent.GetComponent<EarthProjectile>();
    }

    protected override void Start()
    {
        SetParentDespawn(waterProjectile);
        base.Start();
    }
}
