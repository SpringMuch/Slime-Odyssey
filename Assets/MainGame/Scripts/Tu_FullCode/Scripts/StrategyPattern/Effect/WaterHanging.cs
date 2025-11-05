using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterHanging : IEffectStrategy
{
    public void Apply(Transform target)
    {
        target.position = new Vector3(target.position.x+0.3f, target.position.y + 0.5f);
        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        if (rb == null) return;
        rb.bodyType = RigidbodyType2D.Static;

        
    }
    public void Cancel(Transform target)
    {
        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        if (rb == null) return;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}
