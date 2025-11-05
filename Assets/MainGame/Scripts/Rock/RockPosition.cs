using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RockMoveOnTouch : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float moveDistance = 3f;   // quãng đường di chuyển (đơn vị: Unity unit)
    [SerializeField] private float moveSpeed = 3f;      // tốc độ di chuyển (unit/giây)
    [SerializeField] private bool onlyOnce = true;      

    private bool isMoving = false;
    private bool hasMoved = false;
    private Vector3 startPos;
    private Vector3 targetPos;

    void Awake()
    {
        startPos = transform.position;
        targetPos = startPos + new Vector3(0f, -Mathf.Abs(moveDistance), 0f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
            TryMove();
    }

    private void TryMove()
    {
        if (isMoving) return;
        if (onlyOnce && hasMoved) return;

        StartCoroutine(MoveDown());
    }

    private IEnumerator MoveDown()
    {
        isMoving = true;

        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.position = targetPos; 
        isMoving = false;
        hasMoved = true;
    }
}
