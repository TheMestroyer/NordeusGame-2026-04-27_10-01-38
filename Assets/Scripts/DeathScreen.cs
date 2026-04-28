using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private Button levelSelectButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private float showDelay = 1.1f;
    [SerializeField] private float fadeInDuration = 0.4f;

    private void Start()
    {
        panel.alpha = 0f;
        panel.interactable = false;
        panel.blocksRaycasts = false;

        BattleManager.Instance.OnStateChanged += OnStateChanged;
        levelSelectButton.onClick.AddListener(() => SceneManager.LoadScene("LevelSelectScene"));
        restartButton.onClick.AddListener(Restart);
    }

    private void OnStateChanged(BattleState state)
    {
        if (state == BattleState.BattleOver && !BattleManager.Instance.Player.IsAlive)
            StartCoroutine(ShowSequence());
    }

    private IEnumerator ShowSequence()
    {
        yield return new WaitForSecondsRealtime(showDelay);

        int reached = (BattleContext.Level != null ? BattleContext.StageIndex : 0) + 1;
        int total = BattleContext.Level?.stages?.Length ?? 1;
        levelNameText.text = BattleContext.Level?.name ?? "";
        stageText.text = $"Defeated on Stage {reached} of {total}";

        panel.interactable = true;
        panel.blocksRaycasts = true;

        for (float t = 0f; t < fadeInDuration; t += Time.unscaledDeltaTime)
        {
            panel.alpha = t / fadeInDuration;
            yield return null;
        }
        panel.alpha = 1f;
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        BattleContext.StageIndex = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}