using System.Collections.Generic;

public static class PlayerProgress
{
    private static readonly HashSet<string> _defeated = new();
    private static readonly List<string> _unlocked = new();
    private static readonly List<string> _newlyUnlockedThisSession = new();

    public static IReadOnlyCollection<string> DefeatedEnemies => _defeated;
    public static IReadOnlyList<string> UnlockedMoves => _unlocked;
    public static IReadOnlyList<string> NewlyUnlockedThisSession => _newlyUnlockedThisSession;
    public static bool Initialized { get; private set; }

    public static void LoadFromSave(IEnumerable<string> defeated, IEnumerable<string> unlocked)
    {
        _defeated.Clear();
        _unlocked.Clear();
        if (defeated != null) foreach (var d in defeated) if (!string.IsNullOrEmpty(d)) _defeated.Add(d);
        if (unlocked != null) foreach (var u in unlocked) if (!string.IsNullOrEmpty(u) && !_unlocked.Contains(u)) _unlocked.Add(u);
        Initialized = true;
    }

    public static void InitializeIfEmpty(string[] startingMoves)
    {
        if (Initialized) return;
        if (startingMoves != null)
            foreach (var m in startingMoves)
                if (!string.IsNullOrEmpty(m) && !_unlocked.Contains(m))
                    _unlocked.Add(m);
        Initialized = true;
    }

    public static List<string> RecordKill(string enemyId, string[] enemyMoves)
    {
        var newly = new List<string>();
        if (string.IsNullOrEmpty(enemyId)) return newly;
        if (_defeated.Contains(enemyId)) return newly;
        _defeated.Add(enemyId);

        if (enemyMoves == null) return newly;
        foreach (var m in enemyMoves)
        {
            if (string.IsNullOrEmpty(m)) continue;
            if (_unlocked.Contains(m)) continue;
            _unlocked.Add(m);
            _newlyUnlockedThisSession.Add(m);
            newly.Add(m);
        }
        return newly;
    }

    public static void ClearSessionUnlocks() => _newlyUnlockedThisSession.Clear();
}