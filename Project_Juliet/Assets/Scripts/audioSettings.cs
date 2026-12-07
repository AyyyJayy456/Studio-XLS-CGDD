using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioSettingsManager : MonoBehaviour
{
    [Header("Audio Mixer (Optional)")]
    [Tooltip("Assign your AudioMixer if you use Mixer Groups for Master, Music, and SFX.")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Volume Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    // Current linear volume values (0.0001 to 1.0)
    public float MasterVolume { get; private set; } = 1f;
    public float MusicVolume { get; private set; } = 1f;
    public float SFXVolume { get; private set; } = 1f;

    private const string MASTER_KEY = "MasterVolume";
    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    void Start()
    {
        // 1. Load saved slider values (defaulting to 1.0f / full volume)
        MasterVolume = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        MusicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        SFXVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        // 2. Sync UI sliders without firing duplicate events, then apply values
        if (masterSlider != null)
        {
            masterSlider.minValue = 0.0001f;
            masterSlider.maxValue = 1f;
            masterSlider.SetValueWithoutNotify(MasterVolume);
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (musicSlider != null)
        {
            musicSlider.minValue = 0.0001f;
            musicSlider.maxValue = 1f;
            musicSlider.SetValueWithoutNotify(MusicVolume);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0.0001f;
            sfxSlider.maxValue = 1f;
            sfxSlider.SetValueWithoutNotify(SFXVolume);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        ApplyAllVolumes();
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = value;
        PlayerPrefs.SetFloat(MASTER_KEY, value);

        if (audioMixer != null)
            audioMixer.SetFloat("MasterVolume", LinearToDecibels(value));
        else
            AudioListener.volume = value;
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = value;
        PlayerPrefs.SetFloat(MUSIC_KEY, value);

        if (audioMixer != null)
            audioMixer.SetFloat("MusicVolume", LinearToDecibels(value));
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = value;
        PlayerPrefs.SetFloat(SFX_KEY, value);

        if (audioMixer != null)
            audioMixer.SetFloat("SFXVolume", LinearToDecibels(value));
    }

    private void ApplyAllVolumes()
    {
        SetMasterVolume(MasterVolume);
        SetMusicVolume(MusicVolume);
        SetSFXVolume(SFXVolume);
    }

    // Converts 0.0001–1.0 slider scale to Unity AudioMixer's -80dB to 0dB logarithmic scale
    private float LinearToDecibels(float linear)
    {
        return Mathf.Log10(Mathf.Clamp(linear, 0.0001f, 1f)) * 20f;
    }

    void OnDestroy()
    {
        if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
        PlayerPrefs.Save();
    }
}
