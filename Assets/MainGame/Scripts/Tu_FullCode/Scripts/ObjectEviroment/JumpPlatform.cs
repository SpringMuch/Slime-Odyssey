using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class JumpPlatform : Platform
{
    [SerializeField] private float jumpBoostMore;
    
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        ani.Play("off");
        PlayerCollision playerCollision = collision.GetComponent<PlayerCollision>();
        if(playerCollision == null) return;
        float jumpBoost = GameManagers.Instance.Player.JumpHeight + jumpBoostMore;
        GameManagers.Instance.Player.SetJumpHeight(jumpBoost);
    }
    protected override void OnTriggerStay2D(Collider2D collision)
    {
        base.OnTriggerStay2D(collision);
        PlayerCollision playerCollision = collision.GetComponent<PlayerCollision>();
        if(playerCollision == null) return;
        ani.Play("on");
        GameManagers.Instance.Player.Jump();

    }
    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        PlayerCollision playerCollision = collision.GetComponent<PlayerCollision>();
        if(playerCollision == null) return;
        ani.Play("idel");
        float jumpBoost = GameManagers.Instance.Player.JumpHeight - jumpBoostMore;
        GameManagers.Instance.Player.SetJumpHeight(jumpBoost);
    }
}

