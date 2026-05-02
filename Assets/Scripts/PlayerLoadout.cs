using System.Collections.Generic;

public static class PlayerLoadout
{
    public const int SlotCount = 12;
    public const int SlotsPerType = 4;

    private static readonly string[] _equipped = new string[SlotCount];
    public static IReadOnlyList<string> Equipped => _equipped;

    public static bool Initialized { get; private set; }

    public static void InitializeIfEmpty(IEnumerable<string> defaults)
    {
        if (Initialized) return;

        if (defaults != null)
            foreach (var name in defaults)
            {
                if (string.IsNullOrEmpty(name)) continue;
                int slot = FirstOpenSlotForType(MoveRegistry.GetMoveType(name));
                if (slot >= 0) _equipped[slot] = name;
            }
        Initialized = true;
    }

    public static string Get(int slot) => _equipped[slot];

    public static void Set(int slot, string moveName) => _equipped[slot] = moveName;

    public static void Swap(int slot, string moveName)
    {
        int existing = IndexOf(moveName);
        if (existing >= 0) _equipped[existing] = _equipped[slot];
        _equipped[slot] = moveName;
    }

    public static int IndexOf(string moveName)
    {
        for (int i = 0; i < SlotCount; i++)
            if (_equipped[i] == moveName) return i;
        return -1;
    }

    public static bool IsEquipped(string moveName) => IndexOf(moveName) >= 0;

    public static MoveType GetSlotType(int slot)
    {
        if (slot < 4) return MoveType.Melee;
        if (slot < 8) return MoveType.Ranged;
        return MoveType.Effect;
    }

    public static void LoadFromSave(IList<string> equipped)
    {
        for (int i = 0; i < SlotCount; i++)
            _equipped[i] = (equipped != null && i < equipped.Count) ? equipped[i] : null;
        Initialized = true;
    }

    private static int FirstOpenSlotForType(MoveType type)
    {
        int start = type switch
        {
            MoveType.Ranged => 4,
            MoveType.Effect => 8,
            _ => 0,
        };
        for (int i = start; i < start + SlotsPerType; i++)
            if (string.IsNullOrEmpty(_equipped[i])) return i;
        return -1;
    }
}