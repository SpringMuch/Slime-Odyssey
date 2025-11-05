using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Path : MonoBehaviour
{
    [SerializeField] protected Point[] points;
    //get
    public Point[] Points=>points;
    private void Start()
    {
        points = GetComponentsInChildren<Point>();
    }
    private void Reset()
    {
        points = GetComponentsInChildren<Point>();
    }
    private void OnDrawGizmos()
    {
        if (points == null || points.Length < 2) return;

        Gizmos.color = Color.red;

        for (int i = 0; i < points.Length - 1; i++)
        {
            Gizmos.DrawLine(points[i].transform.position, points[i + 1].transform.position);
        }
    }
    public abstract string GetPathName();
}
