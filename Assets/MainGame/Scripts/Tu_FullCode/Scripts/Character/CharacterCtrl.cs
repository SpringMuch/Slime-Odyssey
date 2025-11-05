using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class CharacterCtrl : MonoBehaviour
{
    
    [SerializeField] protected bool isGround;
    protected Rigidbody2D rb;
    protected Animator ani;
    //Flip system
    protected int facingDir = 1;
    protected bool isFacingRight;

    //get 
    public bool IsGround => isGround;
    public Rigidbody2D Rb => rb;
    public Animator Ani => ani;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponentInChildren<Animator>();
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

    #region Idel
    public void IdelHandle()
    {
        rb.velocity = new Vector2(0, 0);
    }
    #endregion
}
