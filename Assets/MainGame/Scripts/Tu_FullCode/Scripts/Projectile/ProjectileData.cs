using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName =" New Projectile ",menuName ="Data/New Projectile")]
public class ProjectileData : ObjectPoolData<ProjectileBase>
{
    public float damage;
    public float speed;
}
