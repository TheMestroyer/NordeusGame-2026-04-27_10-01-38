using System.Collections.Generic;
using UnityEngine;

public class BattleUI : MonoBehaviour
{
    public static BattleUI Instance { get; private set; }

    [Header("Move Grids")]
    [SerializeField] private Transform meleeGrid;
    [SerializeField] private Transform rangedGrid;
    [SerializeField] private Transform effectGrid;
    [SerializeField] private GameObject moveButtonPrefab;
    [SerializeField] private MoveIconMap iconMap;

    [Header("HUDs")]
    [SerializeField] private UnitHUD playerHUD;
    [SerializeField] private UnitHUD enemyHUD;

    private readonly List<MoveButton> _buttons = new();

    private void Awake() => Instance = this;

    private void Start()
    {
        var manager = BattleManager.Instance;
        playerHUD.SetUnit(manager.Player);
        enemyHUD.SetUnit(manager.Enemy);

        var combat = FindObjectOfType<PlayerCombat>();
        if (combat == null) { Debug.LogError("BattleUI: no PlayerCombat found."); return; }

        if (combat.UnlockedMoves.Count > 0)
            BuildButtons(combat);
        else
            combat.OnMovesReady += () => BuildButtons(combat);

        manager.OnStateChanged += RefreshButtons;
        RefreshButtons(manager.State);
    }

    private void BuildButtons(PlayerCombat combat)
    {
        foreach (var move in combat.UnlockedMoves)
        {
            Transform parent = MoveRegistry.GetMoveType(move.Name) switch
            {
                MoveType.Ranged => rangedGrid,
                MoveType.Effect => effectGrid,
                _ => meleeGrid,
            };

            var go = Instantiate(moveButtonPrefab, parent);
            var btn = go.GetComponent<MoveButton>();
            if (btn == null) { Debug.LogError("BattleUI: moveButtonPrefab missing MoveButton."); continue; }
            btn.Setup(move, iconMap ? iconMap.GetIcon(move.Name) : null);
            _buttons.Add(btn);
        }
    }

    private void RefreshButtons(BattleState state)
    {
        bool playerTurn = state == BattleState.PlayerTurn;
        foreach (var btn in _buttons)
            btn.SetInteractable(playerTurn);
    }
}