using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Boss : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float speed;
    private float speedChange;
    private Rigidbody2D rb;
    private Animator ani;
    private BossHealth bossHealth;
    private BossDamage bossDamage;

    private Vector3 dir;
    private float dis;
    //skill_2
    [SerializeField] private float bulletSpeed = 6f;
    [SerializeField] private GameObject bulletPrefab;
    private int count = 12;

    //jump - skill_1
    [Header("For JumpAttacking")]
    [SerializeField] float jumpHeight;
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Vector2 boxSize;
    [SerializeField] Transform wallArea;
    private bool isGrounded;

    [Header("For SeeingPlayer")]
    [SerializeField] Vector2 lineOfSite;
    [SerializeField] LayerMask playerLayer;
    private bool canSeePlayer;
    //get
    public BossHealth BossHealth => bossHealth;
    public BossDamage BossDamage => bossDamage;
    public Vector3 Dir => dir;
    public float Dis => dis;
    public Animator Ani => ani;
    public bool IsGrounded => isGrounded;
    public bool CanSeePlayer => canSeePlayer;
    public Rigidbody2D Rb => rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponentInChildren<Animator>();
        bossHealth = GetComponentInChildren<BossHealth>();
        bossDamage = GetComponentInChildren<BossDamage>();
    }

    void Start()
    {
        wallArea.gameObject.SetActive(false);
        speedChange = speed;
    }

    void Update()
    {
        dir = (player.transform.position - transform.position).normalized;
        dis = Vector3.Distance(transform.position, player.position);
    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, boxSize, 0, groundLayer);
        canSeePlayer = Physics2D.OverlapBox(transform.position, lineOfSite, 0, playerLayer);
    }


    #region  Action Command
    //idel
    public void Idel()
    {
        speedChange = 0;
        ani.Play("idel");
    }
    //move
    public void Move()
    {
        speedChange = speed;
        transform.position += dir * speedChange * Time.deltaTime;
        ani.Play("walk");
        if (dir.x > 0) transform.localScale = new Vector3(-1, 1, 1);
        if (dir.x < 0) transform.localScale = new Vector3(1, 1, 1);
    }
    //attack
    public void Attack()
    {
        speedChange = 0;
        ani.Play("attack");
    }
    //death
    public void Death()
    {
        ani.Play("die");
        Destroy(gameObject, 1f);
        SceneManager.LoadScene("Credit");
    }
    //hit
    public void Hit()
    {
        speedChange = 0;
        ani.Play("hit");
    }
    //skill two
    public void SkillTwoAction()
    {
        speedChange = 0;
        ani.Play("skill_2");

        float angleStep = 360f / count;
        for (int i = 0; i < count; i++)
        {
            float a = (i * angleStep) * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            SpawnBullet(dir, bulletSpeed * 0.9f);
        }
    }


    public void SpawnBullet(Vector3 dir, float speed = -1f)
    {
        if (bulletPrefab == null) return;
        if (speed <= 0f) speed = bulletSpeed;

        GameObject b = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = new Vector2(dir.x, dir.y).normalized * speed;
        }
    }
    //skill one - jump skill  
    public void SkillOne()
    {
        StartCoroutine(JumpAttack());
    }

    private IEnumerator JumpAttack()
    {
        ani.Play("idel");
        rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        yield return new WaitForSeconds(1);
        rb.gravityScale = 10;
        rb.velocity = new Vector2(rb.velocity.x, -jumpHeight);
        StartCoroutine(DamageArea());
    }

    private IEnumerator DamageArea()
    {
        wallArea.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        wallArea.gameObject.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {

        Gizmos.color = Color.green;
        Gizmos.DrawCube(groundCheck.position, boxSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, lineOfSite);

    }
    #endregion
}
