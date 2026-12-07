using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class MenuAudioManager : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Default Volume Levels")]
    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 1f;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;

    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.5f;

    [Header("Button Sound Effects")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    [Range(0f, 1f)]
    [SerializeField] private float soundEffectVolume = 1f;

    private AudioSource musicSource;
    private AudioSource soundEffectSource;

    private const string MASTER_PREF_KEY = "MasterVolume";
    private const string MUSIC_PREF_KEY = "MusicVolume";
    private const string SFX_PREF_KEY = "SFXVolume";

    private void Awake()
    {
        // Background music AudioSource
        musicSource = GetComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;

        // Separate AudioSource for button sounds
        soundEffectSource = gameObject.AddComponent<AudioSource>();
        soundEffectSource.playOnAwake = false;
        soundEffectSource.loop = false;
        soundEffectSource.spatialBlend = 0f;
    }

    private void Start()
    {
        LoadAudioPreferences();
        InitializeSliders();
        UpdateVolumes();
        PlayBackgroundMusic();
    }

    private void LoadAudioPreferences()
    {
        // Load saved preferences, falling back to the Inspector values if none exist yet
        masterVolume = PlayerPrefs.GetFloat(MASTER_PREF_KEY, masterVolume);
        musicVolume = PlayerPrefs.GetFloat(MUSIC_PREF_KEY, musicVolume);
        soundEffectVolume = PlayerPrefs.GetFloat(SFX_PREF_KEY, soundEffectVolume);
    }

    private void InitializeSliders()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.minValue = 0f;
            masterVolumeSlider.maxValue = 1f;
            masterVolumeSlider.SetValueWithoutNotify(masterVolume);
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.minValue = 0f;
            musicVolumeSlider.maxValue = 1f;
            musicVolumeSlider.SetValueWithoutNotify(musicVolume);
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.minValue = 0f;
            sfxVolumeSlider.maxValue = 1f;
            sfxVolumeSlider.SetValueWithoutNotify(soundEffectVolume);
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MASTER_PREF_KEY, masterVolume);
        UpdateVolumes();
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MUSIC_PREF_KEY, musicVolume);
        UpdateVolumes();
    }

    public void SetSFXVolume(float value)
    {
        soundEffectVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SFX_PREF_KEY, soundEffectVolume);
    }

    private void UpdateVolumes()
    {
        // Scale music volume by master volume
        if (musicSource != null)
        {
            musicSource.volume = musicVolume * masterVolume;
        }
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic == null)
        {
            Debug.LogWarning("No background music assigned!");
            return;
        }

        if (musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlayHoverSound()
    {
        if (hoverSound != null)
        {
            soundEffectSource.PlayOneShot(hoverSound, soundEffectVolume * masterVolume);
        }
    }

    public void PlayClickSound()
    {
        if (clickSound != null)
        {
            soundEffectSource.PlayOneShot(clickSound, soundEffectVolume * masterVolume);
        }
    }

    private void OnDestroy()
    {
        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);
        PlayerPrefs.Save();
    }
}
