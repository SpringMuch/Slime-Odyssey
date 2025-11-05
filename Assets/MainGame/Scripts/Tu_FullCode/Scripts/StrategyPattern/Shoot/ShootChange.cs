using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootChange
{
    private IShootStrategy shootStrategy;

    public ShootChange(IShootStrategy shootStrategy)
    {
        this.shootStrategy = shootStrategy;
    }
    public void SetShootStrategy(IShootStrategy shootStrategy)
    {
        this.shootStrategy = shootStrategy;
    }
    public void Shooting(Transform shooter)
    {
        shootStrategy.Shoot(shooter);
    }
}
