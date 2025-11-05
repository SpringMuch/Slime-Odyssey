using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UICooldownRadial : MonoBehaviour
{
    [SerializeField] private Image overlay;
    [SerializeField] private bool useUnscaledTime = true;

    public bool IsCoolingDown { get; private set; }
    public float Remaining01 => (_duration <= 0f) ? 0f : Mathf.Clamp01(1f - (_elapsed / _duration));

    private float _duration;
    private float _elapsed;

    private Action _onDamagedCached;

    private void Start()
    {
        if (overlay != null) overlay.fillAmount = 0f;
    }

    private void OnDestroy()
    {
        if (_onDamagedCached != null && GameManagers.Instance != null &&
            GameManagers.Instance.Player != null && GameManagers.Instance.Player.PlayerHealth != null)
        {
            GameManagers.Instance.Player.PlayerHealth.OnDamage -= _onDamagedCached;
        }
    }

    public void Begin(float duration)
    {
        if (overlay == null) return;

        StopAllCoroutines();
        StartCoroutine(Co(duration));
    }

    private IEnumerator Co(float d)
    {
        IsCoolingDown = true;

        _duration = Mathf.Max(0.0001f, d);
        _elapsed = 0f;

        overlay.fillAmount = 1f;

        while (_elapsed < _duration)
        {
            _elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            overlay.fillAmount = 1f - Mathf.Clamp01(_elapsed / _duration);
            yield return null;
        }

        overlay.fillAmount = 0f; // hết hồi
        IsCoolingDown = false;
    }
}
