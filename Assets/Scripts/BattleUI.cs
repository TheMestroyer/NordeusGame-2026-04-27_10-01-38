using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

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

    [Header("Tooltip")]
    [SerializeField] private RectTransform tooltipPanel;
    [SerializeField] private TMP_Text tooltipName;
    [SerializeField] private TMP_Text tooltipDescription;
    [SerializeField] private TMP_Text tooltipManaCost;

    private readonly List<MoveButton> _buttons = new();

    private void Awake()
    {
        Instance = this;
        var cg = tooltipPanel.gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        tooltipPanel.gameObject.SetActive(false);
    }

    private void Start()
    {
        var manager = BattleManager.Instance;
        playerHUD.SetUnit(manager.Player);
        enemyHUD.SetUnit(manager.Enemy);

        if (MoveRegistry.IsReady)
            BuildButtons(FindObjectOfType<PlayerCombat>());
        else
            MoveRegistry.OnReady += () => BuildButtons(FindObjectOfType<PlayerCombat>());

        manager.OnStateChanged += RefreshButtons;
        RefreshButtons(manager.State);
    }

    private void Update()
    {
        if (tooltipPanel.gameObject.activeSelf)
        {
            Vector2 mouse = Mouse.current.position.ReadValue();
            tooltipPanel.position = new Vector3(
                mouse.x + tooltipPanel.sizeDelta.x / 2f,
                mouse.y + tooltipPanel.sizeDelta.y / 2f, 0f);
        }
    }

    private void BuildButtons(PlayerCombat combat)
    {
        if (combat == null) { Debug.LogError("BattleUI: no PlayerCombat found."); return; }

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

    public void ShowTooltip(Move move)
    {
        tooltipPanel.gameObject.SetActive(true);
        tooltipName.text = move.Name;
        tooltipDescription.text = MoveRegistry.GetDescription(move.Name);
        tooltipManaCost.text = move.ManaCost > 0 ? $"{move.ManaCost} mana" : "Free";
    }

    public void HideTooltip() => tooltipPanel.gameObject.SetActive(false);
}