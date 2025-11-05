using UnityEngine;

public abstract class Enemy : MonoBehaviour, IEnemyMoveable
{
    public Rigidbody2D rb { get; set; }
    public bool isFacingRight { get; set; } = true;

    public EnemyStateMachine StateMachine;
    public EnemyPatrolState PatrolState;
    public EnemyChaseState ChaseState;
    public EnemyAttackState AttackState;

    [Header("Speeds")] public float patrolSpeed = 1.5f, chaseSpeed = 2.8f;

    [Header("Detect / Leash")]
    public Transform target;
    public LayerMask targetLayer;
    public float leashMaxDistance = 8f;

    [Header("Detection (Box)")]
    public Vector2 chaseBoxSize = new(3f, 1.6f), chaseBoxOffset = new(1.5f, 0.2f);
    public Vector2 stopBoxSize = new(0.9f, 0.9f), stopBoxOffset = new(0.55f, 0f);

    [Header("Home Bounds (X)")]
    public bool useHomeBounds = true;
    public float homeMinX, homeMaxX;
    float homeCenterX;

    [Header("Attack")]
    public float attackCooldown = 0.8f;
    [SerializeField, Range(0f, 1f)] private float attackVolume = 0.7f;

    private EnemyDamage enemyDamage;
    public EnemyDamage EnemyDamage => enemyDamage;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    static readonly int HashMove = Animator.StringToHash("Move");
    static readonly int HashAttack = Animator.StringToHash("Attack");
    static readonly int HashHitted = Animator.StringToHash("Hitted");
    static readonly int HashDie = Animator.StringToHash("Die");
    public Animator Ani => animator;

    void Awake()
    {
        StateMachine = new EnemyStateMachine();
        PatrolState = new EnemyPatrolState(this, StateMachine);
        ChaseState = new EnemyChaseState(this, StateMachine);
        AttackState = new EnemyAttackState(this, StateMachine);

        if (!animator) animator = GetComponentInChildren<Animator>(true);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        homeCenterX = transform.position.x;
        if (homeMinX > homeMaxX) (homeMinX, homeMaxX) = (homeMaxX, homeMinX);
        StateMachine.Initialize(PatrolState);
    }
    #region Animation
    public enum AnimationTriggersType
    {
        Attack_Impact,
        Attack_End,

        Hit_Start,
        Hit_End,

        Die_Start,
        Die_End
    }

    private void AnimationTriggerEvent(AnimationTriggersType triggerType)
    {
        StateMachine.currentEnemyState.AnimationTriggerEvent(triggerType);
    }

    public void PlayAttackSFX()
    {
        HieuSoundManager.PlaySound(SoundTypes.Attack, attackVolume);
    }

    public void PlayHittedSFX()
    {
        HieuSoundManager.PlaySound(SoundTypes.Hitted, 0.6f);
    }
    public void PlayDieSFX()
    {
        HieuSoundManager.PlaySound(SoundTypes.Die, 0.8f);
    }
    public void AnimSetMove(bool moving)
    {
        if (!animator) return;
        animator.SetBool(HashMove, moving);
    }

    public void AnimTriggerAttack()
    {
        if (!animator) return;
        animator.ResetTrigger(HashHitted);
        animator.SetTrigger(HashAttack);
    }

    public void AnimTriggerHitted()
    {
        if (!animator) return;
        animator.ResetTrigger(HashAttack);
        animator.SetTrigger(HashHitted);
    }

    public void AnimTriggerDie()
    {
        if (!animator) return;
        animator.ResetTrigger(HashAttack);
        animator.ResetTrigger(HashHitted);
        animator.SetTrigger(HashDie);
    }

    public void AnimSetIdle()
    {
        if (!animator) return;
        animator.SetBool(HashMove, false);
    }

    #endregion

    void Update() => StateMachine.currentEnemyState.FrameUpdate();
    void FixedUpdate() => StateMachine.currentEnemyState.PhysicsUpdate();

    public void MoveEnemy(Vector2 velocity)
    {
        rb.velocity = velocity;
        CheckForLeftOrRightFacing(velocity);
        AnimSetMove(Mathf.Abs(velocity.x) > 0.05f);
    }

    public void CheckForLeftOrRightFacing(Vector2 v)
    {
        if (Mathf.Abs(v.x) <= 0.01f) return;
        bool right = v.x > 0f; if (right == isFacingRight) return;
        var e = transform.eulerAngles; e.y = right ? 0f : 180f; transform.eulerAngles = e; isFacingRight = right;
    }

    public bool InHomeBounds(float nextX) => !useHomeBounds || (nextX >= homeMinX && nextX <= homeMaxX);
    public bool ExceedLeash() => Mathf.Abs(transform.position.x - homeCenterX) > leashMaxDistance;

    public bool DetectTargetBox()
    {
        float dir = isFacingRight ? 1f : -1f;
        var center = (Vector2)transform.position + new Vector2(chaseBoxOffset.x * dir, chaseBoxOffset.y);
        var hit = Physics2D.OverlapBox(center, chaseBoxSize, 0f, targetLayer);
        if (hit) target = hit.transform;
        return hit;
    }

    public bool InStopBox()
    {
        float dir = isFacingRight ? 1f : -1f;
        var center = (Vector2)transform.position + new Vector2(stopBoxOffset.x * dir, stopBoxOffset.y);
        return Physics2D.OverlapBox(center, stopBoxSize, 0f, targetLayer);
    }

    public abstract void PerformAttack();

    protected virtual void OnDrawGizmosSelected()
    {
        float d = isFacingRight ? 1f : -1f;

        Gizmos.color = new Color(0.3f, 0.6f, 1f, 0.8f);
        Gizmos.DrawWireCube(transform.position + new Vector3(chaseBoxOffset.x * d, chaseBoxOffset.y, 0f),
                            new Vector3(chaseBoxSize.x, chaseBoxSize.y, 0.01f));

        Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.9f);
        Gizmos.DrawWireCube(transform.position + new Vector3(stopBoxOffset.x * d, stopBoxOffset.y, 0f),
                            new Vector3(stopBoxSize.x, stopBoxSize.y, 0.01f));

        if (useHomeBounds)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(new Vector3(homeMinX, transform.position.y - .5f), new Vector3(homeMinX, transform.position.y + 1.5f));
            Gizmos.DrawLine(new Vector3(homeMaxX, transform.position.y - .5f), new Vector3(homeMaxX, transform.position.y + 1.5f));
        }
    }
}