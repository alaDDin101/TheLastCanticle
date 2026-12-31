using System;
using System.IO;
using UnityEngine;

public static class SettingsService
{
    private const string FileName = "settings.json";
    private const int CurrentVersion = 1;

    private static GameSettings current;

    public static GameSettings Current
    {
        get
        {
            if (current == null)
            {
                current = Load();
            }

            return current;
        }
    }

    private static string FilePath =>
        Path.Combine(Application.persistentDataPath, FileName);

    public static GameSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                current = new GameSettings();
                Save(current);
                return current;
            }

            string json = File.ReadAllText(FilePath);
            GameSettings loaded = JsonUtility.FromJson<GameSettings>(json);

            if (loaded == null)
            {
                throw new InvalidDataException("Settings file was empty or invalid.");
            }

            if (loaded.version < 1)
            {
                loaded.version = CurrentVersion;
            }

            loaded.ClampValues();
            current = loaded;
            return current;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                $"Could not load settings, using defaults. {exception.Message}"
            );

            current = new GameSettings();
            return current;
        }
    }

    public static void Save(GameSettings settings = null)
    {
        try
        {
            current = settings ?? Current;
            current.version = CurrentVersion;
            current.ClampValues();

            string json = JsonUtility.ToJson(current, true);
            File.WriteAllText(FilePath, json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not save settings. {exception.Message}");
        }
    }

    public static GameSettings ResetToDefaults()
    {
        current = new GameSettings();
        Save(current);
        return current;
    }
}