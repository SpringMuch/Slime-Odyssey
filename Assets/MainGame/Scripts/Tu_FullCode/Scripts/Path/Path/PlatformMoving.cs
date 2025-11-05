using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformMoving : Platform
{
    [SerializeField] private float speed;
    private int currentIndex;

    private void Update()
    {
        transform.position += GetDirMove() * speed * Time.deltaTime;
    }

    public Vector3 GetDirMove()
    {
        PlatformPath path = PathManager.Instance.GetPathByName(Const.PLATFORMPATH) as PlatformPath;

        if (Vector3.Distance(transform.position, path.Points[currentIndex].transform.position) < 0.1f)
        {
            if (currentIndex < path.Points.Length - 1)
            {
                currentIndex++;
            }
            else
            {
                currentIndex = 0;
            }
        }
        return (path.Points[currentIndex].transform.position - transform.position).normalized;
    }

    
    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerCtrl player = collision.gameObject.GetComponent<PlayerCtrl>();
        if (player == null) return;
        player.transform.SetParent(transform);
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        PlayerCtrl player = collision.gameObject.GetComponent<PlayerCtrl>();
        if (player == null) return;
        player.transform.SetParent(null);
    }
}
