using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class BulletDamage : MonoBehaviour
{
    [Header("Damage")]
    public float damage = 5f;

    [Header("Filter")]
    public LayerMask targetLayer;

    [Header("Link")]
    public Transform owner;

    private Collider2D _myCol;
    private Collider2D[] _ownerCols;

    void Awake()
    {
        _myCol = GetComponent<Collider2D>();
        if (_myCol) _myCol.isTrigger = true;
    }

    void OnEnable()
    {
        CacheOwnerColliders();
        ApplyIgnoreOwner(true);
    }

    void OnDisable()
    {
        ApplyIgnoreOwner(false);
    }

    public void Configure(Transform newOwner, LayerMask targets, float newDamage)
    {
        // gỡ ignore cũ
        ApplyIgnoreOwner(false);

        owner = newOwner;
        targetLayer = targets;
        damage = newDamage;

        CacheOwnerColliders();
        ApplyIgnoreOwner(true);
    }

    private void CacheOwnerColliders()
    {
        if (owner == null)
        {
            _ownerCols = null;
            return;
        }
        _ownerCols = owner.GetComponentsInChildren<Collider2D>(includeInactive: true);
    }

    private void ApplyIgnoreOwner(bool ignore)
    {
        if (_myCol == null || _ownerCols == null) return;
        foreach (var oc in _ownerCols)
        {
            if (oc && _myCol) Physics2D.IgnoreCollision(_myCol, oc, ignore);
        }
    }

    private bool IsOwnerCollider(Collider2D other)
    {
        if (owner == null || other == null) return false;
        // so khớp theo Transform gốc
        return other.transform == owner || other.transform.IsChildOf(owner);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //Bỏ qua owner
        if (IsOwnerCollider(other)) return;

        //Ggây damage cho target
        bool isTarget = ((1 << other.gameObject.layer) & targetLayer) != 0;
        if (isTarget)
        {
            var health = other.GetComponentInParent<HealthComponent>();
            if (health != null)
            {
                var mi = health.GetType().GetMethod("TakeDamage");
                if (mi != null)
                {
                    try { mi.Invoke(health, new object[] { damage }); }
                    catch { }
                }
                else
                {
                    Debug.Log($"[BulletDamage] Hit {other.name} nhưng không tìm thấy TakeDamage(...) trên {health.GetType().Name}.");
                }
            }
        }
        Destroy(gameObject);
    }
}
