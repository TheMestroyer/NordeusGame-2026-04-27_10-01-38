using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public BattleUnit Unit { get; private set; }
    public IReadOnlyList<Move> UnlockedMoves => _moves;

    private readonly List<Move> _moves = new();

    private void Awake()
    {
        Unit = GetComponent<BattleUnit>();

        UnlockMove(new Slash());
        UnlockMove(new ShieldUp());
        UnlockMove(new BattleCry());
        UnlockMove(new SecondWind());
        UnlockMove(new ShadowBolt());
        UnlockMove(new DrainLife());
    }

    public void UnlockMove(Move move)
    {
        if (!_moves.Exists(m => m.Name == move.Name))
            _moves.Add(move);
    }

    public void UseMove(Move move)
    {
        BattleManager.Instance.PlayerUsedMove(move);
    }
}
