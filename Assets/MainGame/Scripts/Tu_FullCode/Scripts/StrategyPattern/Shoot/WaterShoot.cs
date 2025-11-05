using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterShoot : IShootStrategy
{
    private DamageType damageType;

    public WaterShoot(DamageType damageType)
    {
        this.damageType = damageType;
    }

    public void Shoot(Transform shooter)
    {
        WaterProjectile waterProjectile = SpawnManager.Instance.ProjectileSpawn.Spawn(Const.WATERPROJECTILE, shooter.position, shooter.rotation) as WaterProjectile;
        //waterProjectile.ProjectileDamage.SetType(damageType);
        //waterProjectile.EffectBase.SetType(damageType);
    }
}
