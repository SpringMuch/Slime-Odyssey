
using UnityEngine;

public class MushroomBounce : MonoBehaviour
{
    [Header("Bounce Settings")]
    [SerializeField] private float bounceForce = 10f;        // lực bật lên theo trục Y
    [SerializeField] private float horizontalBoost = 5f;     // lực đẩy ngang
    [SerializeField] private float cooldown = 1.3f;          // thời gian anim trước khi bật
    private Animator anim;

    [Header("Sense Settings")]
    [Tooltip("Điểm tâm vùng kiểm tra ngay trên đỉnh nấm")]
    [SerializeField] private Transform senseOrigin;
    [Tooltip("Kích thước hộp kiểm tra (rộng x cao)")]
    [SerializeField] private Vector2 senseSize = new Vector2(1.2f, 0.4f);
    [Tooltip("Layer của Player để lọc va chạm")]
    [SerializeField] private LayerMask playerMask;

    private bool isBouncing = false;
    private float lastBounceTime;
    private Rigidbody2D rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        // nếu chưa gán, dùng chính transform nấm làm gốc
        if (senseOrigin == null) senseOrigin = transform;
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (isBouncing) return;

        // Chỉ cho phép khởi động chu trình mới sau khi hết anim trước
        if (Time.time < lastBounceTime + cooldown) return;

        StartCoroutine(BounceRoutine(collision.gameObject));
    }

    // Thay thế đoạn code cũ trong BounceRoutine()
private System.Collections.IEnumerator BounceRoutine(GameObject playerObject)
{
     isBouncing = true;
        anim.SetBool("isMushroom", true);

        // Đợi hết animation
        yield return new WaitForSeconds(cooldown);
        
        if (rb != null)
        {
            // Reset vận tốc Y để lực bật luôn ổn định
            rb.velocity = new Vector2(rb.velocity.x, 0f);

            // Lấy hướng di chuyển ngang của người chơi
            float horizontalDir = Mathf.Sign(rb.velocity.x);

            // Nếu người chơi đứng yên, áp dụng lực đẩy ngang theo hướng mặc định (sang phải)
            if (Mathf.Approximately(rb.velocity.x, 0f))
            {
                horizontalDir = 1f;
            }

            // Tạo vector lực mới kết hợp cả lực ngang và lực dọc
            Vector2 combinedForce = new Vector2(horizontalDir * horizontalBoost, bounceForce);

            // Áp dụng lực bật
            rb.AddForce(combinedForce, ForceMode2D.Impulse);
        }

        lastBounceTime = Time.time;
        anim.SetBool("isMushroom", false);
        isBouncing = false;
    }


    // Vẽ gizmo để canh vùng sense
    private void OnDrawGizmosSelected()
    {
        if (senseOrigin == null) senseOrigin = transform;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(senseOrigin.position, senseSize);
    }
}
