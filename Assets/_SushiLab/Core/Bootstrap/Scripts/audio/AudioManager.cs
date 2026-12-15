using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    private const string MasterVolumeKey = "SushiLab_Audio_Master";
    private const string MusicVolumeKey = "SushiLab_Audio_Music";
    private const string SfxVolumeKey = "SushiLab_Audio_SFX";
    private const string MusicEnabledKey = "SushiLab_Audio_MusicEnabled";
    private const string SfxEnabledKey = "SushiLab_Audio_SFXEnabled";

    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip restaurantMusic;
    [SerializeField] private AudioClip minigameMusic;

    [Header("SFX")]
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip buttonClip;
    [SerializeField] private AudioClip errorClip;

    private EconomyManager subscribedEconomyManager;
    private float masterVolume = 1f;
    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private bool musicEnabled = true;
    private bool sfxEnabled = true;

    public float MasterVolume => masterVolume;
    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;
    public bool MusicEnabled => musicEnabled;
    public bool SfxEnabled => sfxEnabled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
        musicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) == 1;
        sfxEnabled = PlayerPrefs.GetInt(SfxEnabledKey, 1) == 1;
        ApplyAudioSettings();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return; // no reiniciar la misma

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, volume);
    }

    public void PlayCoin() => PlaySFX(coinClip);
    public void PlayButton() => PlaySFX(buttonClip);
    public void PlayError() => PlaySFX(errorClip, 0.7f);

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterVolumeKey, masterVolume);
        ApplyAudioSettings();
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
        ApplyAudioSettings();
    }

    public void SetSfxVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
        ApplyAudioSettings();
    }

    public void SetMusicEnabled(bool enabled)
    {
        musicEnabled = enabled;
        PlayerPrefs.SetInt(MusicEnabledKey, enabled ? 1 : 0);
        ApplyAudioSettings();
    }

    public void SetSfxEnabled(bool enabled)
    {
        sfxEnabled = enabled;
        PlayerPrefs.SetInt(SfxEnabledKey, enabled ? 1 : 0);
        ApplyAudioSettings();
    }

    private void ApplyAudioSettings()
    {
        AudioListener.volume = masterVolume;

        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
            musicSource.mute = !musicEnabled;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
            sfxSource.mute = !sfxEnabled;
        }
    }

    // Llamar desde los botones de cambio de escena o desde un SceneLoader
    public void PlayMenuMusic() => PlayMusic(menuMusic);
    public void PlayRestaurantMusic() => PlayMusic(restaurantMusic);
    public void PlayMinigameMusic() => PlayMusic(minigameMusic);

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case "SC_MainMenu":
                PlayMenuMusic();
                break;
            case "SC_Restaurant":
            case "SC_Customers_Test":
            case "SC_CustomerPreparation_Test":
            case "SC_Decorator":
                PlayRestaurantMusic();
                break;
            case "SC_Arcade":
            case "MG_Memory":
            case "MG_SushiFlappy":
            case "MG_SushiTower":
            case "MG_TicTacToe":
                PlayMinigameMusic();
                break;
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void Start()
    {
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);

        subscribedEconomyManager = EconomyManager.Instance;

        if (subscribedEconomyManager == null)
        {
            Debug.LogWarning(
                "AudioManager: no se encontro EconomyManager; no se reproducira el sonido al ganar dinero.",
                this
            );
            return;
        }

        subscribedEconomyManager.OnMoneyEarned += OnMoneyEarned;
    }

    private void OnDestroy()
    {
        if (subscribedEconomyManager != null)
            subscribedEconomyManager.OnMoneyEarned -= OnMoneyEarned;
    }

    private void OnMoneyEarned(int amount)
    {
        if (amount > 0)
            PlayCoin();
    }
}