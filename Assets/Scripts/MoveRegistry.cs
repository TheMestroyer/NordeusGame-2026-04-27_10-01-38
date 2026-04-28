using System;
using System.Collections.Generic;

public static class MoveRegistry
{
    public struct MoveInfo
    {
        public MoveType Type;
        public string Description;
        public int Duration;
    }

    public static bool IsReady { get; private set; }
    public static event Action OnReady;

    private static readonly Dictionary<string, MoveInfo> _data = new();

    public static void Initialize(GameServerClient.MoveData[] moves)
    {
        _data.Clear();
        foreach (var m in moves)
        {
            _data[m.name] = new MoveInfo
            {
                Type = m.type switch
                {
                    "Ranged" => MoveType.Ranged,
                    "Effect" => MoveType.Effect,
                    _ => MoveType.Melee,
                },
                Description = m.description ?? "",
                Duration = m.duration,
            };
        }
        IsReady = true;
        OnReady?.Invoke();
        OnReady = null;
    }

    public static bool TryGet(string moveName, out MoveInfo info) => _data.TryGetValue(moveName, out info);
    public static string GetDescription(string moveName) => _data.TryGetValue(moveName, out var i) ? i.Description : "";
    public static MoveType GetMoveType(string moveName) => _data.TryGetValue(moveName, out var i) ? i.Type : MoveType.Melee;
    public static int GetDuration(string moveName) => _data.TryGetValue(moveName, out var i) ? i.Duration : 0;
}