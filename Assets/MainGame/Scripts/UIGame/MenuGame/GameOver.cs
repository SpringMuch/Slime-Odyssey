using UnityEngine;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private PlayerHealth playerHealth;   // Kéo thả từ Player
    [SerializeField] private Animator anim;               // Animator của Panel
    [SerializeField] private float freezeAfterSeconds = 1.5f; // thời gian chờ hết fade

    private bool triggered;

    void Awake()
    {
        // Nếu quên kéo thả thì cố tìm
        if (anim == null) anim = GetComponent<Animator>();
        // UI cần chạy dù timeScale = 0
        if (anim != null) anim.updateMode = AnimatorUpdateMode.UnscaledTime;

        // Nếu chưa gán PlayerHealth, thử tìm qua scene (tuỳ bạn có GameManagers hay không)
        if (playerHealth == null) playerHealth = FindObjectOfType<PlayerHealth>();
    }

    // void OnEnable()
    // {
    //     if (playerHealth != null) playerHealth.OnDeath += HandleGameOver; // nếu bạn có event
    // }

    // void OnDisable()
    // {
    //     if (playerHealth != null) playerHealth.OnDeath -= HandleGameOver;
    // }

    void Update()
    {
        // Phòng trường hợp bạn không có event OnDeath:
        if (!triggered && playerHealth != null && playerHealth.CurrentHealth <= 0)
        {
            HandleGameOver();
        }
    }

    private void HandleGameOver()
    {
        if (triggered) return;
        triggered = true;

        gameObject.SetActive(true); // đảm bảo Panel đang bật
        anim.updateMode = AnimatorUpdateMode.UnscaledTime;
        anim.SetBool("GameOver", true);
        

        
        StartCoroutine(FreezeAfterFade());
    }

    private IEnumerator FreezeAfterFade()
    {
        // đợi theo thời gian thực, không bị ảnh hưởng bởi timeScale
        yield return new WaitForSecondsRealtime(freezeAfterSeconds);
        // Bây giờ mới dừng game nếu muốn
        Time.timeScale = 0f;
        // Hiện nút Retry/Quit… (nếu có)
    }
}
