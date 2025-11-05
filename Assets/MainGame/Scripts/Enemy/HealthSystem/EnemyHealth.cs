using System.Collections;
using UnityEngine;

public class EnemyHealth : HealthComponent
{
    [Header("Animation / Destroy")]
    [SerializeField] private Animator animator;
    [SerializeField] private bool destroyRoot = true;
    [SerializeField] private float fallbackDestroyDelay = 1.0f;

    private bool _hooked;

    protected override void Awake()
    {
        base.Awake();
        if (!animator) animator = GetComponentInParent<Animator>();

        if (maxHealth <= 0f) maxHealth = 10f;
        if (CurrentHealth <= 0f || CurrentHealth > MaxHealth) ResetHealth();
    }

    private void OnEnable()
    {
        HookEvents(true);
    }

    private void OnDisable()
    {
        HookEvents(false);
    }

    private void HookEvents(bool subscribe)
    {
        if (subscribe && !_hooked)
        {
            OnDamage += HandleHurt;
            OnDead += HandleDead;
            _hooked = true;
        }
        else if (!subscribe && _hooked)
        {
            OnDamage -= HandleHurt;
            OnDead -= HandleDead;
            _hooked = false;
        }
    }

    private void HandleHurt()
    {
        if (!animator) return;
        animator.ResetTrigger("Attack");
        animator.SetTrigger("Hitted"); 
    }

    private void HandleDead()
    {
        if (animator)
        {
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("Hitted");
            animator.SetTrigger("Die");
            StartCoroutine(DestroyAfterDeadAnim());
        }
        else
        {
            DoDestroy();
        }
    }

    private IEnumerator DestroyAfterDeadAnim()
    {
        // đợi 1 frame để animator chuyển state sang "dead"
        yield return null;

        float wait = fallbackDestroyDelay;
        if (animator && animator.runtimeAnimatorController)
        {
            // Lấy state info hiện tại của layer 0
            var info = animator.GetCurrentAnimatorStateInfo(0);
            if (info.length > 0.01f) wait = info.length;
        }

        yield return new WaitForSeconds(wait);
        DoDestroy();
    }

    private void DoDestroy()
    {
        var go = destroyRoot ? transform.root.gameObject : gameObject;
        Destroy(go);
    }
}
