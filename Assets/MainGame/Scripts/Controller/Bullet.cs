using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private float gravity = 0f;

    private Rigidbody2D rb;
    private int dirSign = 1;
    private PlayerDamage playerDamage;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravity;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.freezeRotation = true;
        playerDamage = GetComponentInChildren<PlayerDamage>();
    }

    public void OnDamage()
    {
        playerDamage.ApplyDamage();
    }

    public void SetDirection(bool isFacingRight)
    {
        dirSign = isFacingRight ? -1 : 1;

    }

    public void Launch()
    {
        rb.velocity = new Vector2(dirSign * speed, 0f);
        if (lifeTime > 0f) Destroy(gameObject, lifeTime);
    }
    
    }
