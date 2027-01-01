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
        if (!hasFocus && screen == ShellScreen.Playing) Pause();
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
        float y = Screen.height * 0.16f;

        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 42,
            fontStyle = FontStyle.Bold
        };
        title.normal.textColor = Color.white;
        GUI.Label(new Rect(x, y, w, 60f),
            screen == ShellScreen.Title ? "The Last Canticle" :
            screen == ShellScreen.Settings ? Loc.Get("settings") :
            Loc.Get("paused"), title);
        y += 90f;

        if (screen == ShellScreen.Title)
        {
            if (GUI.Button(new Rect(x, y, w, 48f), Loc.Get("continue")))
                Resume();
            y += 62f;
            string newLabel = confirmNewGame
                ? "Overwrite slot 1? Click again to confirm"
                : Loc.Get("new_game");
            if (GUI.Button(new Rect(x, y, w, 48f), newLabel))
            {
                if (!confirmNewGame) confirmNewGame = true;
                else
                {
                    SaveService.DeleteSlot(1);
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(
                        SceneManager.GetActiveScene().name);
                }
            }
            y += 62f;
            if (GUI.Button(new Rect(x, y, w, 48f), Loc.Get("quit")))
                Application.Quit();
        }
        else if (screen == ShellScreen.Paused)
        {
            if (GUI.Button(new Rect(x, y, w, 48f), Loc.Get("resume")))
                Resume();
            y += 62f;
            if (GUI.Button(new Rect(x, y, w, 48f), Loc.Get("settings")))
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
                s.vsync, " VSync"); y += 42f;

            bool arabic = GUI.Toggle(new Rect(x, y, w, 32f),
                s.language == "ar", " Arabic / العربية"); y += 42f;
            s.language = arabic ? "ar" : "en";

            s.subtitles = GUI.Toggle(new Rect(x, y, w, 32f),
                s.subtitles, " Subtitles"); y += 42f;

            bool bigText = GUI.Toggle(new Rect(x, y, w, 32f),
                s.textScale > 1.1f, " Large text"); y += 52f;
            s.textScale = bigText ? 1.25f : 1f;

            GUI.Label(new Rect(x, y, w, 90f),
                "Controls\nMove A/D or Arrows   Jump Space\n" +
                "Attack J   Heal K (hold)   Interact E   Pause Esc");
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