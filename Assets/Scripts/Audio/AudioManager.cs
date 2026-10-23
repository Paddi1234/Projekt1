using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource voiceSource;
    public AudioSource sfxSource;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;

    [Range(0f, 1f)]
    public float musicVolume = 1f;

    [Range(0f, 1f)]
    public float voiceVolume = 1f;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    [Header("Music Fade")]
    public float fadeDuration = 1f;

    private Coroutine musicFadeCoroutine;

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string VoiceVolumeKey = "VoiceVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadVolumeSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateVolumes();
    }

    // =========================
    // VOICE
    // =========================

    public void PlayVoice(AudioClip clip)
    {
        if (clip == null)
            return;

        voiceSource.Stop();
        voiceSource.PlayOneShot(clip);
    }

    public void StopVoice()
    {
        voiceSource.Stop();
    }

    // =========================
    // SFX
    // =========================

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    // =========================
    // MUSIC
    // =========================

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null)
            return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        if (musicFadeCoroutine != null)
        {
            StopCoroutine(musicFadeCoroutine);
        }

        musicFadeCoroutine = StartCoroutine(ChangeMusic(clip));
    }

    private IEnumerator ChangeMusic(AudioClip newClip)
    {
        float startVolume = musicSource.volume;

        // Alte Musik ausblenden
        if (musicSource.isPlaying)
        {
            float timer = 0f;

            while (timer < fadeDuration)
            {
                timer += Time.unscaledDeltaTime;

                float progress = timer / fadeDuration;

                musicSource.volume = Mathf.Lerp(
                    startVolume,
                    0f,
                    progress
                );

                yield return null;
            }
        }

        musicSource.Stop();
        musicSource.clip = newClip;
        musicSource.loop = true;

        // Neue Musik starten
        musicSource.Play();

        float targetVolume = masterVolume * musicVolume;

        float fadeTimer = 0f;

        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.unscaledDeltaTime;

            float progress = fadeTimer / fadeDuration;

            musicSource.volume = Mathf.Lerp(
                0f,
                targetVolume,
                progress
            );

            yield return null;
        }

        musicSource.volume = targetVolume;

        musicFadeCoroutine = null;
    }

    public void StopMusic()
    {
        if (musicFadeCoroutine != null)
        {
            StopCoroutine(musicFadeCoroutine);
            musicFadeCoroutine = null;
        }

        musicSource.Stop();
        musicSource.clip = null;
    }

    // =========================
    // VOLUME
    // =========================

    public void UpdateVolumes()
    {
        musicSource.volume = masterVolume * musicVolume;
        voiceSource.volume = masterVolume * voiceVolume;
        sfxSource.volume = masterVolume * sfxVolume;
    }

    // =========================
    // SAVE SETTINGS
    // =========================

    public void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, masterVolume);
        PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
        PlayerPrefs.SetFloat(VoiceVolumeKey, voiceVolume);
        PlayerPrefs.SetFloat(SFXVolumeKey, sfxVolume);

        PlayerPrefs.Save();
    }

    public void LoadVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        voiceVolume = PlayerPrefs.GetFloat(VoiceVolumeKey, 1f);
        sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);
    }

    // =========================
    // PAUSE AUDIO
    // =========================

    public void PauseAudio()
    {
        if (musicSource != null)
            musicSource.Pause();

        if (voiceSource != null)
            voiceSource.Pause();

        if (sfxSource != null)
            sfxSource.Pause();
    }

    public void ResumeAudio()
    {
        if (musicSource != null)
            musicSource.UnPause();

        if (voiceSource != null)
            voiceSource.UnPause();

        if (sfxSource != null)
            sfxSource.UnPause();
    }
}