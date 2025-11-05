using UnityEngine;

public class GroundDetect : MonoBehaviour
{
    [SerializeField] private float radius = 0.2f;      // nửa cạnh hình vuông
    [SerializeField] private LayerMask groundLayer;

    public bool IsGround()
    {
        // Kích thước hình vuông = 2*radius cho cả chiều ngang & dọc
        Vector2 size = Vector2.one * (radius * 2f);
        return Physics2D.OverlapBox((Vector2)transform.position, size, 0f, groundLayer);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Vector3 size3 = Vector3.one * (radius * 2f);
        Gizmos.DrawWireCube(transform.position, size3);
    }
}
