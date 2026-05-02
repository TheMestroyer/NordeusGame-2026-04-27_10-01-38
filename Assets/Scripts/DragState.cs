using System;

public static class DragState
{
    public static string MoveName { get; private set; }
    public static MoveType MoveType { get; private set; }
    public static bool IsDragging => !string.IsNullOrEmpty(MoveName);

    public static event Action OnDragStart;
    public static event Action OnDragEnd;

    public static void Begin(string moveName, MoveType type)
    {
        MoveName = moveName;
        MoveType = type;
        OnDragStart?.Invoke();
    }

    public static void End()
    {
        MoveName = null;
        OnDragEnd?.Invoke();
    }
}