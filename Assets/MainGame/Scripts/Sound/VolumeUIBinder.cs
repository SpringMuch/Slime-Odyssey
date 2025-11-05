using UnityEngine;
using UnityEngine.UI;

public class VolumeUIBinder : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider slider;
    [SerializeField] private Toggle toggleMute;

    private void Awake()
    {
  
        if (slider == null) slider = GetComponentInChildren<Slider>(true);
        if (toggleMute == null) toggleMute = GetComponentInChildren<Toggle>(true);
    }

    private void Start()
    {
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;

            slider.SetValueWithoutNotify(HieuSoundManager.BgmVolume);
            slider.onValueChanged.AddListener(HieuSoundManager.SetBackgroundVolume);
        }

        if (toggleMute != null)
        {
            toggleMute.SetIsOnWithoutNotify(false);
            toggleMute.onValueChanged.AddListener(HieuSoundManager.SetMuted);
        }
    }
}
