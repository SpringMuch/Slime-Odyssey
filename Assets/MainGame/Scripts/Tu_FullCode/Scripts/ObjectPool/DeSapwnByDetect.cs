using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeSapwnByDetect<T> : DeSapwns<T> where T : MonoBehaviour, IObjectPool
{
    [SerializeField] private LayerMask detectLayer;
    [SerializeField] private float detectDistance = 0.1f;

    private void Update()
    {
        if(IsDetect())
        {
            DeSpawn();
        }
    }
    public bool IsDetect()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, detectDistance, detectLayer);
        return hit.collider != null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * detectDistance);
    }
}
