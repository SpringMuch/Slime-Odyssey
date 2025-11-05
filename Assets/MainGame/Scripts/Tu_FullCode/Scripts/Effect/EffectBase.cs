using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EffectBase : MonoBehaviour
{
    [SerializeField] protected float timeEffect;
    [SerializeField] protected DamageType damageType;
    protected EffectApply effectApply;
    [SerializeField] protected float time;

    protected virtual void Start()
    {
        effectApply = new EffectApply(new WaterHanging());
    }
    void Update()
    {
        time -= Time.deltaTime;
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        Transform targets = GetTarget(collision, out Transform target);
        if (targets == null) return;
        effectApply.ApplyEffect(targets);
        if (time < 0)
        {
            effectApply.CancelEffectStrategy(targets);
            
        }
    }
    

    private Transform GetTarget(Collider2D collision, out Transform target)
    {
        target = null;
        switch (damageType)
        {
            case DamageType.player:
                var enemy = collision.GetComponent<EnemyCtrl>();
                if (enemy != null)
                    target = enemy.transform;
                break;
            case DamageType.enemy:
                var player = collision.GetComponent<PlayerCtrl>();
                if (player != null)
                    target = player.transform;
                break;
        }
        return target;
    }
    public void SetType(DamageType damageType)
    {
        this.damageType = damageType;
    }
}
