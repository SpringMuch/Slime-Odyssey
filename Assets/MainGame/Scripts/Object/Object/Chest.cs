using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class Chest : DamageSystem
{
    public enum ChestType { WithKey, Explosive }

    [Header("Type")]
    public ChestType chestType = ChestType.WithKey;

    [Header("Animation")]
    public Animator animator;
    public string openTrigger = "Open";
    public string openStateName = "Open";
    public string explodeTrigger = "Explode";
    public string explodeStateName = "Explode";

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip keyClip;
    public AudioClip explosionClip;

    [Header("Lifecycle")]
    public bool autoDestroy = true;
    public float fallbackDelay = 0.2f;

    [Header("Dame Timing")]
    [Range(0f, 1f)] public float explodeHitTime = 0.5f;

    private bool _consumed;

    protected override void Start()
    {
        base.Start();
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;

        if (chestType == ChestType.Explosive)
        {
            SetType(DamageType.enemy);
            SetDamageType();
        }
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (_consumed) return;

        var playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (!playerHealth) return;

        _consumed = true;

        if (chestType == ChestType.WithKey)
            StartCoroutine(OpenFlow());
        else
            StartCoroutine(ExplodeFlow(playerHealth));
    }

    private IEnumerator OpenFlow()
    {
        if (animator) animator.SetTrigger(openTrigger);

        // phát âm thanh ngay đầu
        if (keyClip && audioSource) audioSource.PlayOneShot(keyClip);

        // đợi anim open kết thúc
        yield return WaitForStateEnd(openStateName);

        KeyRing.HasKey = true;
        KeyRing.Save();

        if (autoDestroy) Destroy(gameObject);
    }

    private IEnumerator ExplodeFlow(PlayerHealth playerHealth)
    {
        if (animator) animator.SetTrigger(explodeTrigger);

        // phát âm thanh ngay đầu + VFX
        if (explosionClip && audioSource) audioSource.PlayOneShot(explosionClip);
        // chờ tới giữa clip để gây damage
        yield return WaitForStateTime(explodeStateName, explodeHitTime);

        if (damageStrategyPattern == null) SetDamageType();
        damageStrategyPattern.ApplyDamage(damageAmount, playerHealth);

        // chờ hết clip
        yield return WaitForStateEnd(explodeStateName);

        if (autoDestroy) Destroy(gameObject);
    }

    private IEnumerator WaitForStateEnd(string stateName, int layer = 0)
    {
        yield return WaitForStateTime(stateName, 1f, layer);
    }

    // Đợi anim tới thời điểm (0–1)
    private IEnumerator WaitForStateTime(string stateName, float targetTime, int layer = 0)
    {
        if (animator == null) { yield return new WaitForSeconds(fallbackDelay); yield break; }

        // đợi state vào đúng
        yield return null;
        var info = animator.GetCurrentAnimatorStateInfo(layer);
        float safety = 0f;
        while (!info.IsName(stateName))
        {
            yield return null;
            info = animator.GetCurrentAnimatorStateInfo(layer);
            safety += Time.deltaTime;
            if (safety > 2f) yield break;
        }

        safety = 0f;
        while (info.IsName(stateName) && info.normalizedTime < targetTime)
        {
            yield return null;
            info = animator.GetCurrentAnimatorStateInfo(layer);
            safety += Time.deltaTime;
            if (safety > 10f) yield break;
        }
    }

    internal static class KeyRing
    {
        private const string KEY_PREF = "CHEST_KEY_OWNED";
        private static bool _loaded;
        private static bool _hasKey;

        public static bool HasKey { get { if (!_loaded) Load(); return _hasKey; } set { _hasKey = value; _loaded = true; } }

        public static void Save() { PlayerPrefs.SetInt(KEY_PREF, HasKey ? 1 : 0); PlayerPrefs.Save(); }
        public static void Load() { _hasKey = PlayerPrefs.GetInt(KEY_PREF, 0) == 1; _loaded = true; }
        public static void Clear() { _hasKey = false; PlayerPrefs.SetInt(KEY_PREF, 0); PlayerPrefs.Save(); }
    }
}
