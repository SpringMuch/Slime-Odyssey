using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    //[SerializeField] private GameObject healthIconPrefab;
    [SerializeField] private Image image;
    //private List<HealthIcon> heartIcons = new List<HealthIcon>();

    private void Start()
    {
        DrawHealth();
        GameManagers.Instance.Player.PlayerHealth.OnDamage += DrawHealth;
    }
    private void OnDestroy()
    {
        GameManagers.Instance.Player.PlayerHealth.OnDamage -= DrawHealth;
    }

    public void DrawHealth()
    {
        //ClearHealth();
        float maxHealth = GameManagers.Instance.Player.PlayerHealth.MaxHealth;
        float currentHealth = GameManagers.Instance.Player.PlayerHealth.CurrentHealth;
        float maxHeartRemainder = currentHealth / maxHealth;
        image.fillAmount = maxHeartRemainder;
        // int heartToMake = (int)((maxHealth / 2) + maxHeartRemainder);

        // //create empty hearths
        // for(int i = 0; i < heartToMake; i++)
        // {
        //     CreateEmptyHealth();
        // }

        // //Full all haerths
        // for(int i = 0; i < heartIcons.Count; i++)
        // {
        //     int heartStatusRemainder = Mathf.Clamp(currentHealth - (i * 2), 0, 2);
        //     heartIcons[i].SetHealthIcon((HealthState)heartStatusRemainder);
        // }
    }

    // public void CreateEmptyHealth()
    // {
    //     GameObject newHeart = Instantiate(healthIconPrefab, transform);

    //     HealthIcon health = newHeart.GetComponent<HealthIcon>();
    //     health.SetHealthIcon(HealthState.Empty);
    //     heartIcons.Add(health);
    // }

    // public void ClearHealth()
    // {
    //     foreach(Transform t in transform)
    //     {
    //         Destroy(t.gameObject);
    //     }
    //     heartIcons = new List<HealthIcon>();
    // }
    
}
