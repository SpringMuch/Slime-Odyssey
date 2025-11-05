using UnityEngine;
using System.Collections;

public class Boar : Enemy
{
    [Header("Explode Settings")]
    public float explodeRadius = 1.2f;
    public float explodeDamage = 20f;
    public LayerMask damageLayer;
    public bool explodeOnAnyContact = true;
    public bool explodeOnEnterStopBox = true;

    public bool startFacingRight = true;

    private bool _dying;
    private bool _exploded;
    private Coroutine _stopBoxWatcher;

    static readonly int HashChase = Animator.StringToHash("Chase");

    private void OnEnable()
    {
        _dying = false;
        _exploded = false;

        if (isFacingRight != startFacingRight)
            Flip();

        if (explodeOnEnterStopBox)
            _stopBoxWatcher = StartCoroutine(StopBoxWatcher());
    }

    private void OnDisable()
    {
        if (_stopBoxWatcher != null)
        {
            StopCoroutine(_stopBoxWatcher);
            _stopBoxWatcher = null;
        }
    }

    public override void PerformAttack()
    {
        if (_dying || _exploded) return;
        if (IsTouchingTarget()) StartDieSequence();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_dying || _exploded || !explodeOnAnyContact) return;
        if (IsInLayer(other.gameObject.layer, EffectiveTargetMask())) StartDieSequence();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_dying || _exploded || !explodeOnAnyContact) return;
        if (IsInLayer(collision.gameObject.layer, EffectiveTargetMask())) StartDieSequence();
    }

    private IEnumerator StopBoxWatcher()
    {

        while (!_dying && !_exploded && isActiveAndEnabled)
        {
            if (!target)
            {
                DetectTargetBox();
                yield return null;
                continue;
            }

            if (InStopBox())
            {
                StartDieSequence();
                yield break;
            }
            yield return null;
        }
    }

    private void StartDieSequence()
    {
        if (_dying || _exploded) return;
        _dying = true;

        if (rb) rb.velocity = new Vector2(0f, rb.velocity.y);

        try { AnimTriggerDie(); } catch { }
        // chỉ Animation Event gọi nổ
    }

    // GẮN Event này vào clip Die ở frame nổ
    public void AnimEvent_Explode() => Explode();

    private bool IsTouchingTarget()
    {
        int layerMask = EffectiveTargetMask().value;
        var hits = Physics2D.OverlapCircleAll(transform.position, 0.25f, layerMask);
        return hits != null && hits.Length > 0;
    }

    private LayerMask EffectiveTargetMask()
    {
        if (damageLayer.value != 0) return damageLayer;
        if (targetLayer.value != 0) return targetLayer;
        return LayerMask.GetMask("Player");
    }

    private void Explode()
    {
        if (_exploded) return;
        _exploded = true;

        var myCols = GetComponentsInChildren<Collider2D>();
        foreach (var c in myCols) c.enabled = false;

        int dmgMask = EffectiveTargetMask().value;
        var hits = Physics2D.OverlapCircleAll(transform.position, explodeRadius, dmgMask);
        if (hits != null)
        {
            foreach (var h in hits)
            {
                var health = h.GetComponentInParent<HealthComponent>();
                if (!health) continue;

                var tmp = gameObject.AddComponent<TransientDamage>();
                tmp.Configure(explodeDamage, DamageType.enemy);
                tmp.Hit(health);
                Destroy(tmp);
            }
        }

        Destroy(gameObject, 0.03f);
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 ls = transform.localScale;
        ls.x *= -1;
        transform.localScale = ls;
    }

    private bool IsInLayer(int objLayer, LayerMask mask) => (mask.value & (1 << objLayer)) != 0;

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = new Color(1f, 0.5f, 0.1f, 0.9f);
        Gizmos.DrawWireSphere(transform.position, explodeRadius);
    }

    private void LateUpdate()
    {
        var ani = Ani;
        if (ani != null)
        {
            bool inChase = StateMachine != null && StateMachine.currentEnemyState == ChaseState;
            try { ani.SetBool(HashChase, inChase); } catch { }
        }
    }

    public class TransientDamage : DamageSystem
    {
        protected override void Start() { }
        public void Hit(HealthComponent target)
        {
            if (damageStrategyPattern == null) SetDamageType();
            damageStrategyPattern.ApplyDamage(damageAmount, target);
        }
    }
}
