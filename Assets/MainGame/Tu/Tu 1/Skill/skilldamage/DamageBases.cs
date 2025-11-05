using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DamageBases : MonoBehaviour 
{
    [SerializeField] protected float radius;
    [SerializeField]protected float damage;
    [SerializeField] protected LayerMask layerMask;

    public abstract void ApplyDamage();

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, radius);   
    }

}
