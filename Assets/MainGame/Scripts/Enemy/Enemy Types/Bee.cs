using UnityEngine;

public class Bee : Enemy
{
    [Header("Projectile (assign a prefab)")]
    [Tooltip("Prefab projectile phải có Rigidbody2D + Collider2D(isTrigger).")]
    public GameObject projectilePrefab;

    [Tooltip("Điểm bắn (child). Nếu trống sẽ dùng vị trí của Bee.")]
    public Transform firePoint;

    [Header("Projectile Settings")]
    public float projectileSpeed = 6f;
    public float projectileDamage = 5f;
    public float projectileLifeTime = 6f;

    [Header("Firing")]
    [Tooltip("Khoảng thời gian giữa các lần bắn (giây).")]
    public float fireCooldown = 1.0f;

    [Tooltip("Ngắm thẳng vào target khi bắn.")]
    public bool aimAtTarget = true;

    private float _lastFireTime = -999f;

    void Reset()
    {
        if (firePoint == null)
        {
            var fp = transform.Find("FirePoint");
            if (fp) firePoint = fp;
        }
    }

    void OnEnable()
    {
        // Giữ Bee đứng yên để chạy Idle
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.gravityScale = 0f;
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        }
    }
    public override void PerformAttack()
    {
        if (!projectilePrefab) return;

        // Nếu chưa có target thì dùng DetectTargetBox() có sẵn trong Enemy
        if (target == null && !DetectTargetBox()) return;

        // Cooldown
        if (Time.time - _lastFireTime < fireCooldown) return;
        _lastFireTime = Time.time;

        // Xác định hướng bắn
        Vector3 spawnPos = (firePoint ? firePoint.position : transform.position);
        Vector2 dir;

        if (aimAtTarget && target != null)
        {
            dir = ((Vector2)(target.position - spawnPos)).normalized;
            bool faceRight = (target.position.x >= transform.position.x);
            var e = transform.eulerAngles;
            e.y = faceRight ? 0f : 180f;
            transform.eulerAngles = e;
            isFacingRight = faceRight;
        }
        else
        {
            dir = isFacingRight ? Vector2.right : Vector2.left;
        }

        // Tạo projectile
        var projGO = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

        // Đẩy projectile bay
        var prb = projGO.GetComponent<Rigidbody2D>();
        if (prb)
        {
            prb.gravityScale = 0f;
            prb.velocity = dir * projectileSpeed;
            prb.angularVelocity = 0f;
        }

        // Cấu hình BulletDamage nếu có
        var dmg = projGO.GetComponent<BulletDamage>();
        if (dmg)
        {
            dmg.Configure(this.transform, targetLayer, projectileDamage);
        }

        // Tự hủy sau lifetime
        if (projectileLifeTime > 0f) Destroy(projGO, projectileLifeTime);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = new Color(1f, 0.85f, 0.15f, 0.9f);
        Vector3 p = (firePoint != null) ? firePoint.position : transform.position;
        Vector3 d = (isFacingRight ? Vector3.right : Vector3.left);
        Gizmos.DrawLine(p, p + d * 1.5f);
        Gizmos.DrawWireSphere(p, 0.06f);
    }
}
