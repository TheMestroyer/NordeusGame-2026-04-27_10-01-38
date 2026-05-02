using UnityEngine;

public static class PlayerProfile
{
    public static int Xp { get; private set; }
    public static int Level { get; private set; } = 1;
    public static int XpForNextLevel { get; private set; }

    public static GameServerClient.PlayerData CachedStats { get; private set; }

    public static void ApplyServerData(GameServerClient.PlayerData data)
    {
        CachedStats = data;
        Xp = data.xp;
        Level = data.level;
        XpForNextLevel = data.xpForNextLevel;
    }

    public static void AddXp(int amount) => Xp += amount;

    public static void SetXp(int amount) => Xp = Mathf.Max(0, amount);
}