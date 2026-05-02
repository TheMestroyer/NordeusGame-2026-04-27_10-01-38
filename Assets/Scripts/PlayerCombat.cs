using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public BattleUnit Unit { get; private set; }
    public IReadOnlyList<Move> UnlockedMoves => _moves;
    public event Action OnMovesReady;

    private readonly List<Move> _moves = new();

    private void Awake() => Unit = GetComponent<BattleUnit>();

    public void RebuildMovesFromLoadout()
    {
        _moves.Clear();
        for (int i = 0; i < PlayerLoadout.SlotCount; i++)
        {
            string name = PlayerLoadout.Get(i);
            if (string.IsNullOrEmpty(name)) continue;
            var move = MoveFactory.Create(name);
            if (move != null) _moves.Add(move);
        }
        OnMovesReady?.Invoke();
    }

    public void UseMove(Move move) => BattleManager.Instance.PlayerUsedMove(move);
}