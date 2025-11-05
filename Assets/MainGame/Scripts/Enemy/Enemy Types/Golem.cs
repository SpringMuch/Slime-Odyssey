using UnityEngine;

public class Golem : Enemy
{
    [Header("Attack Range (Own)")]
    public Vector2 attackRangeSize = new(1.2f, 1.0f);
    public Vector2 attackRangeOffset = new(0.75f, 0f);
    public float damage = 2f;

    float _lastAttackTime = -999f;

    public override void PerformAttack()
    {
        if (!IsTargetInAttackRange()) return;
        if (Time.time - _lastAttackTime < attackCooldown) return;

        _lastAttackTime = Time.time;

        float dir = isFacingRight ? 1f : -1f;
        var center = (Vector2)transform.position + new Vector2(attackRangeOffset.x * dir, attackRangeOffset.y);
        var hits = Physics2D.OverlapBoxAll(center, attackRangeSize, 0f, targetLayer);

        foreach (var h in hits)
        {
            var health = h.GetComponentInParent<HealthComponent>();
            if (health == null) continue;

            // Kẻ địch => DamageType.enemy => đánh vào PlayerHealth
            var tmp = gameObject.AddComponent<TransientDamage>(); // component tạm để tái dùng DamageSystem sẵn có
            tmp.Configure(damage, DamageType.enemy);
            tmp.Hit(health);
            Destroy(tmp);
        }
    }

    bool IsTargetInAttackRange()
    {
        float dir = isFacingRight ? 1f : -1f;
        var center = (Vector2)transform.position + new Vector2(attackRangeOffset.x * dir, attackRangeOffset.y);
        return Physics2D.OverlapBox(center, attackRangeSize, 0f, targetLayer) != null;
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        float d = isFacingRight ? 1f : -1f;
        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.9f);
        Gizmos.DrawWireCube(transform.position + new Vector3(attackRangeOffset.x * d, attackRangeOffset.y, 0f),
                            new Vector3(attackRangeSize.x, attackRangeSize.y, 0.01f));
    }
}

public class TransientDamage : DamageSystem
{
    public void Hit(HealthComponent target)
    {
        if (damageStrategyPattern == null) SetDamageType();
        damageStrategyPattern.ApplyDamage(damageAmount, target);
    }

    protected override void Start() { }
}
