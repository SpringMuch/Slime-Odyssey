using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum HealthState
{
    Empty = 0,
    Half = 1,
    Full = 2,
}

public class HealthIcon : MonoBehaviour
{
    [SerializeField] private Sprite emptyHealth,halfHealth,fullHealth;
    private Image icon;
    private void Awake()
    {
        icon = GetComponent<Image>();
    }
    public void SetHealthIcon(HealthState healthState)
    {
        switch (healthState) {
            case HealthState.Empty:
                icon.sprite = emptyHealth;
                break;
            case HealthState.Half:
                icon.sprite = halfHealth;
                break;
            case HealthState.Full:
                icon.sprite = fullHealth;
                break;
            default:
                break;
        }
    }

}
