using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Respawn : MonoBehaviour
{
    [Header("Reload")]
    [SerializeField] private float reloadDelay = 0.8f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI deathLabel;

    private static int deathCount = 0;
    public static Respawn I;

    private void Awake()
    {
        if (I == null) I = this;
        else Destroy(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (I == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        UpdateDeathUI();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateDeathUI();
    }

    public static void PlayerDied(float? delayOverride = null)
    {
        deathCount++;
        I.UpdateDeathUI();
        I.StartCoroutine(I.ReloadRoutine(delayOverride));
    }

    private IEnumerator ReloadRoutine(float? delayOverride)
    {
        Time.timeScale = 1f;
        float t = delayOverride.HasValue ? delayOverride.Value : reloadDelay;
        if (t > 0f) yield return new WaitForSeconds(t);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateDeathUI()
    {
        if (deathLabel != null)
            deathLabel.text = $"Deaths: {deathCount}";
    }
}
