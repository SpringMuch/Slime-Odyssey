using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public enum SoundTypes
{
    Attack,
    Hitted,
    Die,
    Background,
    Thunder,
    Rain,
    Earth,
    Water
}
[RequireComponent(typeof(AudioSource)), ExecuteInEditMode]
public class HieuSoundManager : MonoBehaviour
{
    [SerializeField] private SoundList[] soundList;
    private static HieuSoundManager instance;
    public static float BgmVolume { get; private set; } = 0.5f;
    public static float SfxVolume { get; private set; } = 1f;
    private static bool muted = false;

    private AudioSource audioSource;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        HieuSoundManager.SetBackgroundVolume(BgmVolume);
        HieuSoundManager.PlaySound(SoundTypes.Background, BgmVolume);
    }

    public static void SetBackgroundVolume(float v)
    {
        BgmVolume = Mathf.Clamp01(v);
        if (instance?.audioSource != null)
            instance.audioSource.volume = muted ? 0f : BgmVolume;
    }

    public static void SetSfxVolume(float v)
    {
        SfxVolume = Mathf.Clamp01(v);
    }

    public static void SetMuted(bool on)
    {
        muted = on;
        if (instance?.audioSource != null)
            instance.audioSource.mute = muted;
    }

    public static void StopBackground()
    {
        if (instance?.audioSource != null) instance.audioSource.Stop();
    }

    public static void PlaySound(SoundTypes sound, float volume = 1)
    {
        AudioClip[] clips = instance.soundList[(int)sound].Sounds;
        if (clips == null || clips.Length == 0) return;

        if (sound == SoundTypes.Background)
        {
            instance.audioSource.clip = clips[0];
            instance.audioSource.volume = volume;
            instance.audioSource.loop = true;
            instance.audioSource.Play();
        }
        else
        {
            AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
            instance.audioSource.PlayOneShot(randomClip, volume);
        }
    }

#if UNITY_EDITOR
    private void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(SoundTypes));
        Array.Resize(ref soundList, names.Length);
        for (int i = 0; i < soundList.Length; i++)
           soundList[i].name = names[i];
    }
#endif
}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [HideInInspector] public string name;
    [SerializeField] private AudioClip[] sounds;
}
