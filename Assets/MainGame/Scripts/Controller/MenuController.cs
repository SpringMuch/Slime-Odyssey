using UnityEngine;

public class MenuController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject backGroundSettings;

    public void OpenSettings()
    {
        if (backGroundSettings != null)
        {
            backGroundSettings.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (backGroundSettings != null)
        {
            backGroundSettings.SetActive(false);
        }
    }
}
