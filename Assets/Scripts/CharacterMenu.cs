using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterMenu : MonoBehaviour
{
    [Header("Stats Panel")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private Image xpFill;
    [SerializeField] private TMP_Text statsText;

    [Header("Loadout - Main View")]
    [SerializeField] private Transform mainLoadoutMeleeRow;
    [SerializeField] private Transform mainLoadoutRangedRow;
    [SerializeField] private Transform mainLoadoutEffectRow;
    [SerializeField] private GameObject mainSlotPrefab;
    [SerializeField] private Button editLoadoutButton;

    [Header("Edit Page")]
    [SerializeField] private GameObject editPage;
    [SerializeField] private Transform unlockedMeleeContainer;
    [SerializeField] private Transform unlockedRangedContainer;
    [SerializeField] private Transform unlockedEffectContainer;
    [SerializeField] private Transform editLoadoutMeleeRow;
    [SerializeField] private Transform editLoadoutRangedRow;
    [SerializeField] private Transform editLoadoutEffectRow;
    [SerializeField] private GameObject draggableTilePrefab;
    [SerializeField] private GameObject editSlotPrefab;
    [SerializeField] private Button closeEditButton;

    [Header("Navigation")]
    [SerializeField] private Button backToLevelSelectButton;

    [Header("Data")]
    [SerializeField] private MoveIconMap iconMap;

    private List<string> _allUnlockedMoves = new();

    private readonly List<DraggableMoveTile> _tiles = new();
    private readonly List<LoadoutSlot> _slots = new();

    private void Start()
    {
        AudioManager.PlayMenuMusic();

        editPage.SetActive(false);

        editLoadoutButton.onClick.AddListener(OpenEditPage);
        closeEditButton.onClick.AddListener(CloseEditPage);
        backToLevelSelectButton.onClick.AddListener(() => SceneManager.LoadScene("LevelSelectScene"));

        StartCoroutine(InitializeRoutine());
    }

    private IEnumerator InitializeRoutine()
    {
        SaveSystem.Load();

        if (!MoveRegistry.IsReady)
        {
            bool done = false;
            GameServerClient.Instance.GetAllMoves(
                d => { MoveRegistry.Initialize(d); done = true; },
                err => { Debug.LogError(err); done = true; });
            yield return new WaitUntil(() => done);
        }

        bool playerDone = false;
        GameServerClient.Instance.GetPlayerStats(PlayerProfile.Xp,
            d => { PlayerProfile.ApplyServerData(d); playerDone = true; },
            err => { Debug.LogError(err); playerDone = true; });
        yield return new WaitUntil(() => playerDone);

        PlayerProgress.InitializeIfEmpty(PlayerProfile.CachedStats.startUnlockedMoves);
        _allUnlockedMoves = new List<string>(PlayerProgress.UnlockedMoves);
        PlayerLoadout.InitializeIfEmpty(_allUnlockedMoves);

        BuildStats();
        BuildMainLoadout();
    }

    private void BuildStats()
    {
        var d = PlayerProfile.CachedStats;
        nameText.text = d.name;
        levelText.text = $"Lv {d.level}";
        xpText.text = d.xpForNextLevel > 0
            ? $"{d.xp} / {d.xpForNextLevel} XP"
            : $"{d.xp} XP (max)";
        if (xpFill != null && d.xpForNextLevel > 0)
            xpFill.fillAmount = (float)d.xp / d.xpForNextLevel;

        statsText.text =
            $"HP   {d.hp}\n" +
            $"ATK  {d.damage}\n" +
            $"DEF  {d.defense}\n" +
            $"MGC  {d.magic}\n" +
            $"MNA  {d.mana}";
    }

    private void BuildMainLoadout()
    {
        ClearChildren(mainLoadoutMeleeRow);
        ClearChildren(mainLoadoutRangedRow);
        ClearChildren(mainLoadoutEffectRow);

        for (int i = 0; i < PlayerLoadout.SlotCount; i++)
        {
            string moveName = PlayerLoadout.Get(i);
            MoveType type = PlayerLoadout.GetSlotType(i);
            var parent = type switch
            {
                MoveType.Ranged => mainLoadoutRangedRow,
                MoveType.Effect => mainLoadoutEffectRow,
                _ => mainLoadoutMeleeRow,
            };
            var go = Instantiate(mainSlotPrefab, parent);
            go.GetComponent<SimpleSlotView>()?.Set(moveName, iconMap?.GetIcon(moveName));
        }
    }

    private void OpenEditPage()
    {
        editPage.SetActive(true);
        BuildEditPage();
    }

    private void CloseEditPage()
    {
        editPage.SetActive(false);
        BuildMainLoadout();
    }

    private void BuildEditPage()
    {
        ClearChildren(unlockedMeleeContainer);
        ClearChildren(unlockedRangedContainer);
        ClearChildren(unlockedEffectContainer);
        ClearChildren(editLoadoutMeleeRow);
        ClearChildren(editLoadoutRangedRow);
        ClearChildren(editLoadoutEffectRow);
        _tiles.Clear();
        _slots.Clear();

        // Top: unlocked moves grouped by category
        foreach (var move in _allUnlockedMoves)
        {
            var type = MoveRegistry.GetMoveType(move);
            var parent = type switch
            {
                MoveType.Ranged => unlockedRangedContainer,
                MoveType.Effect => unlockedEffectContainer,
                _ => unlockedMeleeContainer,
            };
            var go = Instantiate(draggableTilePrefab, parent);
            var tile = go.GetComponent<DraggableMoveTile>();
            tile.Setup(move, iconMap?.GetIcon(move), this);
            _tiles.Add(tile);
        }

        // Bottom: 12 loadout slots arranged by fixed slot-type layout
        for (int i = 0; i < PlayerLoadout.SlotCount; i++)
        {
            MoveType type = PlayerLoadout.GetSlotType(i);
            var parent = type switch
            {
                MoveType.Ranged => editLoadoutRangedRow,
                MoveType.Effect => editLoadoutEffectRow,
                _ => editLoadoutMeleeRow,
            };
            var go = Instantiate(editSlotPrefab, parent);
            var slot = go.GetComponent<LoadoutSlot>();
            slot.Setup(i, type, iconMap, this);
            _slots.Add(slot);
        }
    }

    public void RefreshAllTiles()
    {
        foreach (var t in _tiles) t.RefreshEquippedState();
    }

    public void RefreshAllSlots()
    {
        foreach (var s in _slots) s.Refresh();
    }

    private static void ClearChildren(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
    }
}