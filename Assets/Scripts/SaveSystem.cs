using System.Collections.Generic;
using UnityEngine;

public static class SaveSystem
{
    private const string SaveKey = "save_v1";

    [System.Serializable]
    private class SaveData
    {
        public int xp;
        public List<string> defeatedEnemies = new();
        public List<string> unlockedMoves = new();
        public List<string> equippedMoves = new();
    }

    public static void Save()
    {
        var data = new SaveData
        {
            xp = PlayerProfile.Xp,
            defeatedEnemies = new List<string>(PlayerProgress.DefeatedEnemies),
            unlockedMoves = new List<string>(PlayerProgress.UnlockedMoves),
            equippedMoves = new List<string>(PlayerLoadout.Equipped),
        };
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public static bool Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return false;

        var raw = PlayerPrefs.GetString(SaveKey);
        if (string.IsNullOrEmpty(raw)) return false;

        var data = JsonUtility.FromJson<SaveData>(raw);
        if (data == null) return false;

        PlayerProfile.SetXp(data.xp);
        PlayerProgress.LoadFromSave(data.defeatedEnemies, data.unlockedMoves);
        PlayerLoadout.LoadFromSave(data.equippedMoves);
        return true;
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}