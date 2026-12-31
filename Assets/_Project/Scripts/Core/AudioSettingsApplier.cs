using UnityEngine;
using UnityEngine.Audio;

public class AudioSettingsApplier : MonoBehaviour
{
    [SerializeField] private AudioMixer mainMixer;

    private void Awake()
    {
        Apply(SettingsService.Current);
    }

    public void Apply(GameSettings settings)
    {
        if (mainMixer == null || settings == null)
        {
            return;
        }

        settings.ClampValues();

        SetVolume("MasterVolume", settings.masterVolume);
        SetVolume("MusicVolume", settings.musicVolume);
        SetVolume("SFXVolume", settings.sfxVolume);
        SetVolume("AmbienceVolume", settings.ambienceVolume);
        SetVolume("UIVolume", settings.uiVolume);
    }

    private void SetVolume(string parameterName, float linearVolume)
    {
        float decibels = Mathf.Log10(Mathf.Max(0.0001f, linearVolume)) * 20f;
        mainMixer.SetFloat(parameterName, decibels);
    }
}