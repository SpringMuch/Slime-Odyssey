 using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class CharacterController2D : MonoBehaviour
{
    [Header("Move & Jump Settings")]
    [SerializeField] private float speed = 5f;        // Tốc độ chạy
    [SerializeField] private float jumpForce = 10f;   // Lực nhảy
    [SerializeField] private float jumpCooldown = 0.2f; // Thời gian giữa 2 lần nhảy
    [SerializeField] private Transform SHOOT; // Vị trí kiểm tra chạm đất
    [SerializeField] private float coldownShoot = 2f;
    [SerializeField] private UICooldownRadial coldownUI; // Add this line for coldownUI reference
    private PlayerHealth playerHealth;
    public PlayerHealth PlayerHealth => playerHealth;
    [SerializeField] private float acceleration = 10f; // tốc độ tăng tốc
    [SerializeField] GameObject bulletObj;
    [SerializeField] private Transform shootPoint;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private bool isAttacking1 = false;

    //Flip system
    protected int facingDir = 1;
    protected bool isFacingRight;

    private Vector2 movement;
    private bool isGrounded;
    private float lastHorizontalInput;
    private float nextJumpTime;
    public float JumpHeight => jumpForce;
    public int FacingDir => isFacingRight ? 1 : -1;


    void Awake()
    {
        playerHealth = GetComponentInChildren<PlayerHealth>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    void Update()
    {
        HandleInput();
        UpdateAnimation();
        Attack();
        //if (InputManager.Instance.Skill_1)
        //{
            
        //    SpawnManager.Instance.ProjectileSpawn.Spawn(Const.WATERPROJECTILE, SHOOT.position, Quaternion.identity);
        //}
    }

    void FixedUpdate()
    {
        float targetSpeed = movement.x * speed;
        float smoothSpeed = Mathf.Lerp(rb.velocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
        rb.velocity = new Vector2(smoothSpeed, rb.velocity.y);
    }

    void HandleInput()
    {
        // --- Di chuyển ngang ---
        movement.x = Input.GetAxisRaw("Horizontal"); // -1 (trái), 0 (đứng), 1 (phải)

        if (movement.x != 0)
        {
            lastHorizontalInput = movement.x;
            FlipSystem(movement.x);

            // if(movement.x > 0) transform.localScale = new Vector3(1, 1, 1);
            // else if(movement.x < 0) transform.localScale = new Vector3(-1, 1, 1);
        }

        // --- Nhảy ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && Time.time >= nextJumpTime)
        {
            Jump();

        }

    }

    public void Jump()
    {
        rb.AddForce(new Vector2(facingDir*movement.x , jumpForce), ForceMode2D.Impulse);
        isGrounded = false;
        nextJumpTime = Time.time + jumpCooldown;
    }

    void UpdateAnimation()
    {
        if (isAttacking1) return; // Nếu đang tấn công thì không đổi animation khác

        // Cập nhật trạng thái chạy/đứng/nhảy
        if (movement.x == 0 && isGrounded)
        {
            anim.SetFloat("Controller", 0); // Idle
        }
        else if (movement.x != 0 && isGrounded)
        {
            anim.SetFloat("Controller", 1); // Run
        }
        else if (!isGrounded)
        {
            anim.SetFloat("Controller", 2); // Jump
        }
    }
    void Attack()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            isAttacking1 = true;
            anim.SetBool("isAttack", true);
            rb.velocity = Vector2.zero;
            // DealDamage();
            // StartCoroutine(AutoShoot());
            // var go = Instantiate(bulletObj, shootPoint.position, Quaternion.identity);
            // var b = go.GetComponent<Bullet>();
            // b.SetDirection(isFacingRight); // đặt hướng trước
            // b.Launch();
            // b.Init(this, FacingDir, true); // Removed because Bullet does not have Init method
            // StartCoroutine(AutoShoot());

        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            anim.SetBool("isAttack", false);
            isAttacking1 = false;
        }
    }

    public void Anim_FireBullet()
    {

        var go = Instantiate(bulletObj, shootPoint.position, Quaternion.identity);
        var b = go.GetComponent<Bullet>();
        b.SetDirection(isFacingRight);
        b.Launch();
        HieuSoundManager.PlaySound(SoundTypes.Water, HieuSoundManager.SfxVolume);
        coldownUI?.Begin(coldownShoot);          
    } 
    // IEnumerator AutoShoot()

    // {

    //     while (isAttacking1)
    //     {
    //         yield return new WaitForSeconds(coldownShoot); // Chờ 2 giây rồi bắn tiếp
    //     }
    // }

    // --- Va chạm với mặt đất ---
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            rb.velocity = Vector2.zero;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            anim.SetFloat("Controller", 2); // Idle
        }
    }
    public void SetJumpHeight(float newJumpHeight)
    {
        jumpForce = newJumpHeight;
    }
    #region Flip system
    public void FlipSystem(float x)
    {
        if (x > 0 && isFacingRight)
            Flip();
        else if (x < 0 && !isFacingRight)
            Flip();
    }
    public void Flip()
    {
        facingDir *= -1;
        isFacingRight = !isFacingRight;
        transform.Rotate(0, 180, 0);
    }
    #endregion
    
    
    
}
