using System;
using System.IO;
using UnityEngine;

public static class SaveService
{
    private const int CurrentVersion = 1;
    public const int SlotCount = 3;

    public static int ActiveSlot { get; set; } = 1;
    private static GameSaveData current;

    public static GameSaveData Current
    {
        get
        {
            if (current == null)
            {
                current = Load(ActiveSlot);
            }
            return current;
        }
    }

    private static string SlotPath(int slot) =>
        Path.Combine(Application.persistentDataPath, $"save{slot}.json");

    private static string BackupPath(int slot) =>
        Path.Combine(Application.persistentDataPath, $"save{slot}.backup.json");

    public static GameSaveData Load(int slot)
    {
        slot = Mathf.Clamp(slot, 1, SlotCount);
        GameSaveData loaded = TryLoadFile(SlotPath(slot))
            ?? TryLoadFile(BackupPath(slot))
            ?? new GameSaveData();

        loaded.version = CurrentVersion;
        loaded.sprintUnlocked = false;
        loaded.wallJumpUnlocked = false;
        current = loaded;
        return current;
    }

    private static GameSaveData TryLoadFile(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return null;
            }

            GameSaveData loaded =
                JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
            return loaded;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not load save {path}: {exception.Message}");
            return null;
        }
    }

    public static void Save()
    {
        try
        {
            GameSaveData data = Current;
            data.version = CurrentVersion;
            data.sprintUnlocked = false;
            data.wallJumpUnlocked = false;

            string path = SlotPath(ActiveSlot);
            if (File.Exists(path))
            {
                File.Copy(path, BackupPath(ActiveSlot), true);
            }

            File.WriteAllText(path, JsonUtility.ToJson(data, true));
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not save game: {exception.Message}");
        }
    }

    public static void DeleteSlot(int slot)
    {
        slot = Mathf.Clamp(slot, 1, SlotCount);
        if (File.Exists(SlotPath(slot))) File.Delete(SlotPath(slot));
        if (File.Exists(BackupPath(slot))) File.Delete(BackupPath(slot));
        if (slot == ActiveSlot) current = new GameSaveData();
    }
}