using System;
using UnityEngine;

[Serializable]
public class GameSettings
{
    public int version = 1;
    public float masterVolume = 1f;
    public float musicVolume = 0.8f;
    public float sfxVolume = 1f;
    public float ambienceVolume = 0.8f;
    public float uiVolume = 1f;
    public bool fullscreen = true;
    public bool vsync = true;
    public string language = "en";
    public float textScale = 1f;
    public bool subtitles = true;
    public void ClampValues()
    {
        masterVolume = Mathf.Clamp01(masterVolume);
        musicVolume = Mathf.Clamp01(musicVolume);
        sfxVolume = Mathf.Clamp01(sfxVolume);
        ambienceVolume = Mathf.Clamp01(ambienceVolume);
        uiVolume = Mathf.Clamp01(uiVolume);
        if (language != "ar") language = "en";
            textScale = Mathf.Clamp(textScale, 1f, 1.25f);
    }

}