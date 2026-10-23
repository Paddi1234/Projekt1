using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Sliders")]
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider voiceSlider;
    public Slider sfxSlider;

    private void Start()
    {
        if (AudioManager.Instance == null)
            return;

        masterSlider.SetValueWithoutNotify(AudioManager.Instance.masterVolume);
        musicSlider.SetValueWithoutNotify(AudioManager.Instance.musicVolume);
        voiceSlider.SetValueWithoutNotify(AudioManager.Instance.voiceVolume);
        sfxSlider.SetValueWithoutNotify(AudioManager.Instance.sfxVolume);
    }

    public void SetMasterVolume(float value)
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.masterVolume = value;
        AudioManager.Instance.UpdateVolumes();
        AudioManager.Instance.SaveVolumeSettings();
    }

    public void SetMusicVolume(float value)
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.musicVolume = value;
        AudioManager.Instance.UpdateVolumes();
        AudioManager.Instance.SaveVolumeSettings();
    }

    public void SetVoiceVolume(float value)
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.voiceVolume = value;
        AudioManager.Instance.UpdateVolumes();
        AudioManager.Instance.SaveVolumeSettings();
    }

    public void SetSFXVolume(float value)
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.sfxVolume = value;
        AudioManager.Instance.UpdateVolumes();
        AudioManager.Instance.SaveVolumeSettings();
    }
}