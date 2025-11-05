using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ProjectileBase : MonoBehaviour, IObjectPool
{
    [SerializeField] protected ProjectileData projectileData;
    [SerializeField] protected float speed = 5;
    private Vector3 dir;
    protected ProjectilePlayerDamage playerDamage;
    //get
    public ProjectilePlayerDamage PlayerDamage => playerDamage;
    public ProjectileData ProjectileData => projectileData;
    private void Awake()
    {
        //playerDamage = GetComponentInChildren<ProjectilePlayerDamage>();
    }
    private void Start()
    {
        playerDamage = GetComponentInChildren<ProjectilePlayerDamage>();
    }
    protected void ProjectileMoving()
    {
        transform.position += dir * speed * Time.deltaTime;
    }
    public void SetDir(Vector3 dir)
    {
        this.dir = dir;
    }
    public abstract string GetObjectName();
}
