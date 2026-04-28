using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    [SerializeField] private Transform levelContainer;
    [SerializeField] private GameObject levelButtonPrefab;
    [SerializeField] private string battleSceneName = "BattleScene";

    private void Start() =>
        GameServerClient.Instance.GetAllLevels(BuildButtons, err => Debug.LogError(err));

    private void BuildButtons(GameServerClient.LevelData[] levels)
    {
        foreach (var level in levels)
            Instantiate(levelButtonPrefab, levelContainer)
                .GetComponent<LevelButton>().Setup(level, LoadLevel);
    }

    private void LoadLevel(GameServerClient.LevelData level)
    {
        BattleContext.Level = level;
        BattleContext.StageIndex = 0;
        SceneManager.LoadScene(battleSceneName);
    }
}
