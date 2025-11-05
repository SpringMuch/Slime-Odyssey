using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class PlayerCtrl : CharacterCtrl
{
    #region State
    private StateMachine<PlayerCtrl> stateMachine;
    private PlayerIdelState idelState;
    private PlayerJumpSate jumpSate;
    private PlayerDashState dashState;
    private PlayerFallState fallState;
    private PlayerMoveState moveState;

    //get
    public StateMachine<PlayerCtrl> StateMachine => stateMachine;
    public PlayerIdelState IdelState => idelState;
    public PlayerJumpSate JumpSate => jumpSate;
    public PlayerDashState DashState => dashState;
    public PlayerFallState FallState => fallState;
    public PlayerMoveState MoveState => moveState;
    #endregion

    [Header("Move Action")]
    [SerializeField] private float moveSpeed = 200f;
    private Vector3 moveDir;
    [Space]
    [Header("Jump Action")]
    [SerializeField] private float jumpHeight = 20f;
    [SerializeField] private float gravityScale = 5f;
    [SerializeField] private float fallGravityScale = 10f;
    [SerializeField] private float fallHorizontalSpeed = 4f;
    [Space]
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.5f;
    [SerializeField] private float dashCooldown = 1f;
    private float lastDashTime;

    [Space]
    [Header("Component")]
    private PlayerHealth playerHealth;
    private GroundDetect groundDetect;
    //get
    public PlayerHealth PlayerHealth => playerHealth;
    public Vector3 MoveDir => moveDir;
    public float JumpHeight => jumpHeight;
    public float MoveSpeed => moveSpeed;
    public float DashDuration => dashDuration;

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new StateMachine<PlayerCtrl>();
        idelState = new PlayerIdelState(this,Const.IDEL);
        jumpSate = new PlayerJumpSate(this,Const.JUMP);
        dashState = new PlayerDashState(this,Const.DASH);
        fallState = new PlayerFallState(this,Const.FALL);
        moveState = new PlayerMoveState(this,Const.MOVE);

        playerHealth = GetComponentInChildren<PlayerHealth>();  
        groundDetect = GetComponentInChildren<GroundDetect>();
    }
    //start
    private void Start()
    {
        stateMachine.InitState(idelState);
    }

    private void Update()
    {
        isGround = groundDetect.IsGround();
        stateMachine.UpdateLogic();
    }
    private void FixedUpdate()
    {
        moveDir = new Vector3(InputManager.Instance.XInput, rb.velocity.y).normalized;
        stateMachine.UpdatePhysic();
    }
    #region Move
    public void MoveHandle()
    {
        rb.velocity = moveDir * moveSpeed * Time.fixedDeltaTime;

        FlipSystem(moveDir.x);
    }
    public void SetMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }
    #endregion

    #region Fall 

    public void FallHandle()
    {
        float horizontal = facingDir * fallHorizontalSpeed;
        rb.velocity = new Vector2(horizontal, rb.velocity.y);
        rb.gravityScale = fallGravityScale;
    }

    #endregion

    #region Jump

    public void JumpHandle()
    {
        Debug.Log("Jump handle");
        rb.velocity = new Vector2(rb.velocity.x, JumpHeight);
        rb.gravityScale = gravityScale;
    }
    public void SetJumpHeight(float jumpHeight)
    {
        this.jumpHeight = jumpHeight;
    }
    #endregion

    #region Dash
    public void DashHandle()
    {
        lastDashTime = Time.time;
        Vector2 dashDir = moveDir == Vector3.zero ? new Vector3(facingDir, 0) : moveDir;
        Rb.velocity = dashDir * dashSpeed;
    }
    public bool CanDash()
    {
        return Time.time >= lastDashTime + dashCooldown;
    }
    #endregion
}


