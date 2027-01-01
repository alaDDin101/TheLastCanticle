using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameShell : MonoBehaviour
{
    private enum ShellScreen { Title, Playing, Paused, Settings }
    private ShellScreen screen = ShellScreen.Title;
    private bool confirmNewGame;
    private PlayerMovement movement;
    private AudioSettingsApplier audioApplier;

    private void Awake()
    {
        movement = FindAnyObjectByType<PlayerMovement>();
        audioApplier = FindAnyObjectByType<AudioSettingsApplier>();
        ApplyDisplaySettings();
        Time.timeScale = 0f;
    }

    private void Update()
    {
        bool escape = Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame;
        if (!escape) return;

        if (screen == ShellScreen.Playing) Pause();
        else if (screen == ShellScreen.Paused) Resume();
        else if (screen == ShellScreen.Settings) screen = ShellScreen.Paused;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && screen == ShellScreen.Playing)
        {
            Pause();
        }
    }

    private void Pause()
    {
        screen = ShellScreen.Paused;
        Time.timeScale = 0f;
    }

    private void Resume()
    {
        screen = ShellScreen.Playing;
        if (movement != null) movement.ClearJumpBuffer();
        Time.timeScale = 1f;
    }

    private void ApplyDisplaySettings()
    {
        GameSettings settings = SettingsService.Current;
        Screen.fullScreen = settings.fullscreen;
        QualitySettings.vSyncCount = settings.vsync ? 1 : 0;
        if (audioApplier != null) audioApplier.Apply(settings);
    }

    private void OnGUI()
    {
        if (screen == ShellScreen.Playing) return;

        GUI.Box(new Rect(0, 0, Screen.width, Screen.height), GUIContent.none);
        float w = 420f;
        float x = (Screen.width - w) * 0.5f;
        float y = Screen.height * 0.22f;

        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 42,
            fontStyle = FontStyle.Bold
        };
        title.normal.textColor = Color.white;
        GUI.Label(new Rect(x, y, w, 60f),
            screen == ShellScreen.Title ? "The Last Canticle" :
            screen == ShellScreen.Settings ? "Settings" : "Paused", title);
        y += 90f;

        if (screen == ShellScreen.Title)
        {
            if (GUI.Button(new Rect(x, y, w, 48f), "Continue")) Resume();
            y += 62f;
            string newLabel = confirmNewGame
                ? "Overwrite slot 1? Click again to confirm"
                : "New Game (slot 1)";
            if (GUI.Button(new Rect(x, y, w, 48f), newLabel))
            {
                if (!confirmNewGame) confirmNewGame = true;
                else
                {
                    SaveService.DeleteSlot(1);
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
            }
            y += 62f;
            if (GUI.Button(new Rect(x, y, w, 48f), "Quit")) Application.Quit();
        }
        else if (screen == ShellScreen.Paused)
        {
            if (GUI.Button(new Rect(x, y, w, 48f), "Resume")) Resume();
            y += 62f;
            if (GUI.Button(new Rect(x, y, w, 48f), "Settings"))
                screen = ShellScreen.Settings;
            y += 62f;
            if (GUI.Button(new Rect(x, y, w, 48f), "Quit to Title"))
            {
                screen = ShellScreen.Title;
                confirmNewGame = false;
            }
        }
        else if (screen == ShellScreen.Settings)
        {
            GameSettings s = SettingsService.Current;
            s.masterVolume = VolumeRow(x, ref y, w, "Master", s.masterVolume);
            s.musicVolume = VolumeRow(x, ref y, w, "Music", s.musicVolume);
            s.sfxVolume = VolumeRow(x, ref y, w, "SFX", s.sfxVolume);
            s.fullscreen = GUI.Toggle(new Rect(x, y, w, 32f),
                s.fullscreen, " Fullscreen"); y += 42f;
            s.vsync = GUI.Toggle(new Rect(x, y, w, 32f),
                s.vsync, " VSync"); y += 52f;
            GUI.Label(new Rect(x, y, w, 90f),
                "Controls\nMove A/D or Arrows   Jump Space\nAttack J   Heal K (hold)   Interact E   Pause Esc");
            y += 100f;
            if (GUI.Button(new Rect(x, y, w, 48f), "Save and Back"))
            {
                SettingsService.Save(s);
                ApplyDisplaySettings();
                screen = ShellScreen.Paused;
            }
        }
    }

    private float VolumeRow(float x, ref float y, float w,
        string label, float value)
    {
        GUI.Label(new Rect(x, y, 110f, 32f), label);
        float result = GUI.HorizontalSlider(
            new Rect(x + 120f, y + 8f, w - 120f, 24f), value, 0f, 1f);
        y += 44f;
        return result;
    }
}