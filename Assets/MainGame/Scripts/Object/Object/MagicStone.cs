using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class MagicStone : MonoBehaviour
{
    [Header("Scene")]
    public string sceneWithKey = "Credit";

    [Header("Options")]
    public bool consumeKey = true;

    void Awake()
    {
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ xử lý khi Player chạm
        var player = other.GetComponentInParent<PlayerHealth>();
        if (!player) return;

        // Đọc trạng thái chìa (ưu tiên cache, fallback PlayerPrefs)
        bool hasKey = Chest.KeyRing.HasKey || PlayerPrefs.GetInt("CHEST_KEY_OWNED", 0) == 1;
        if (!hasKey) return; // không có chìa -> không làm gì

        if (consumeKey)
        {
            Chest.KeyRing.Clear();
        }

        if (!string.IsNullOrEmpty(sceneWithKey))
            SceneManager.LoadScene(sceneWithKey);
        else
            Debug.LogWarning("[MagicStone] sceneWithKey chưa được cấu hình trong Inspector.");
    }
}
