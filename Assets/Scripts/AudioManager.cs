using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;  // Background music
    public AudioSource sfxSource;    // Sound effects

    [Header("Music Clips")]
    public AudioClip backgroundMusic;

    [Header("SFX Clips")]
    public AudioClip jumpSound;
    public AudioClip slideSound;
    public AudioClip switchSound;
    public AudioClip gameOverSound;
    public AudioClip coinCollectSound;
    public AudioClip obstacleHitSound;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;
    [Range(0f, 1f)]
    public float sfxVolume = 0.8f;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Set volumes
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;

        // Play background music on loop
        PlayMusic(backgroundMusic);
    }

    // Play background music
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    // Stop music
    public void StopMusic()
    {
        musicSource.Stop();
    }

    // Pause music
    public void PauseMusic()
    {
        musicSource.Pause();
    }

    // Resume music
    public void ResumeMusic()
    {
        musicSource.UnPause();
    }

    // Play sound effect
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.PlayOneShot(clip);
    }

    // Specific sound methods
    public void PlayJumpSound()
    {
        PlaySFX(jumpSound);
    }

    public void PlaySlideSound()
    {
        PlaySFX(slideSound);
    }

    public void PlaySwitchSound()
    {
        PlaySFX(switchSound);
    }

    public void PlayGameOverSound()
    {
        PlaySFX(gameOverSound);
    }

    public void PlayCoinCollectSound()
    {
        PlaySFX(coinCollectSound);
    }

    public void PlayObstacleHitSound()
    {
        PlaySFX(obstacleHitSound);
    }

    // Volume controls
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;
    }

    // Mute/Unmute
    public void MuteMusic(bool mute)
    {
        musicSource.mute = mute;
    }

    public void MuteSFX(bool mute)
    {
        sfxSource.mute = mute;
    }
}
