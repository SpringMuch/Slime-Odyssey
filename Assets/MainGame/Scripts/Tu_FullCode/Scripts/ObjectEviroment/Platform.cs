using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Platform : MonoBehaviour
{
    protected Animator ani;
    protected virtual void Awake()
    {
        ani = GetComponent<Animator>();
    }
    
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerCollision playerCollision = collision.gameObject.GetComponent<PlayerCollision>();
        if (playerCollision == null) return;
    }
    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        PlayerCollision playerCollision = collision.gameObject.GetComponent<PlayerCollision>();
        if (playerCollision == null) return;
    }
    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        PlayerCollision playerCollision = collision.gameObject.GetComponent<PlayerCollision>();
        if (playerCollision == null) return;
    }
}
