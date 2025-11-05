using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlayerCollision : MonoBehaviour
{
    private PlayerCtrl playerCtrl;
    //get
    public PlayerCtrl PlayerCtrl => playerCtrl;
    private void Awake()
    {
        playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }
}
