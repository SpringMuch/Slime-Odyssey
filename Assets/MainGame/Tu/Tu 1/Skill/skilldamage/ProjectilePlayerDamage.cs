using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilePlayerDamage : PlayerDamage
{
    protected ProjectileBase projectile;
    private void Awake()
    {
        projectile = GetComponentInParent<ProjectileBase>();
    }

    private void Start()
    {
        damage = projectile.ProjectileData.damage;
    }
}
