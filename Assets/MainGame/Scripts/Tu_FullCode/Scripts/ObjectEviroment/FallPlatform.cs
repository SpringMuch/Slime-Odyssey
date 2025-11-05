using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FallPlatform : Platform
{
    [SerializeField] private float timeToDestroy = 3f;
    [SerializeField] private float timeToFall = 0f;
    private Rigidbody2D rb;
    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
    }
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);
        Invoke(nameof(Falling), timeToFall);
    }
    public void Falling()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        Destroy(gameObject, timeToDestroy);
    }
}
