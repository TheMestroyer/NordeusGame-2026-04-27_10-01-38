using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text stageCountText;

    public void Setup(GameServerClient.LevelData level, Action<GameServerClient.LevelData> onClick)
    {
        levelNameText.text = level.name;
        stageCountText.text = $"{level.stages.Length} stage{(level.stages.Length != 1 ? "s" : "")}";
        GetComponent<Button>().onClick.AddListener(() => onClick(level));
    }
}