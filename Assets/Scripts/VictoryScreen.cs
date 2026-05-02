using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryScreen : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private CanvasGroup panel;

    [Header("Elements")]
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text clearedText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text levelLabel;
    [SerializeField] private Image xpFill;
    [SerializeField] private TMP_Text levelUpText;
    [SerializeField] private Button levelSelectButton;
    [SerializeField] private Button restartButton;

    [Header("Timing")]
    [SerializeField] private float initialDelay = 0.6f;
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float nameRevealTime = 0.7f;
    [SerializeField] private float clearedDelay = 0.4f;
    [SerializeField] private float xpDelay = 0.6f;
    [SerializeField] private float xpFillTime = 1.2f;
    [SerializeField] private float levelUpHoldTime = 0.9f;
    [SerializeField] private float buttonsDelay = 0.5f;

    [Header("Wobble")]
    [SerializeField] private float wobbleAngle = 4f;
    [SerializeField] private float wobbleSpeed = 1.4f;

    private void Start()
    {
        panel.alpha = 0f;
        panel.interactable = false;
        panel.blocksRaycasts = false;

        levelNameText.alpha = 0f;
        clearedText.alpha = 0f;
        xpText.alpha = 0f;
        if (levelLabel != null) levelLabel.alpha = 0f;
        if (levelUpText != null) levelUpText.gameObject.SetActive(false);
        if (xpFill != null) xpFill.fillAmount = 0f;

        SetButtonsVisible(false);

        BattleManager.Instance.OnVictory += () => StartCoroutine(Show());

        levelSelectButton.onClick.AddListener(() => SceneManager.LoadScene("LevelSelectScene"));
        restartButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            BattleContext.StageIndex = 0;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });
    }

    private IEnumerator Show()
    {
        // Auto-fill empty loadout slots with moves unlocked this session
        foreach (var move in PlayerProgress.NewlyUnlockedThisSession)
        {
            var type = MoveRegistry.GetMoveType(move);
            for (int i = 0; i < PlayerLoadout.SlotCount; i++)
            {
                if (PlayerLoadout.GetSlotType(i) != type) continue;
                if (string.IsNullOrEmpty(PlayerLoadout.Get(i)))
                {
                    PlayerLoadout.Set(i, move);
                    break;
                }
            }
        }
        PlayerProgress.ClearSessionUnlocks();

        // Persist XP gain — server's /player/stats endpoint will derive level + buffs from this
        int gained = BattleContext.TotalXpGained;
        PlayerProfile.AddXp(gained);

        SaveSystem.Save();

        yield return new WaitForSecondsRealtime(initialDelay);

        panel.interactable = true;
        panel.blocksRaycasts = true;
        for (float t = 0f; t < fadeInDuration; t += Time.unscaledDeltaTime)
        {
            panel.alpha = Mathf.Lerp(0f, 1f, t / fadeInDuration);
            yield return null;
        }
        panel.alpha = 1f;

        levelNameText.text = BattleContext.Level?.name ?? "Level";
        yield return RevealText(levelNameText, nameRevealTime, slideUp: true);

        yield return new WaitForSecondsRealtime(clearedDelay);

        clearedText.text = "CLEARED";
        yield return PopInText(clearedText);
        StartCoroutine(Wobble(clearedText));

        yield return new WaitForSecondsRealtime(xpDelay);

        // Fetch the new server-side level/threshold values and animate the fill
        bool fetched = false;
        GameServerClient.LevelUpResult result = default;
        GameServerClient.Instance.GetPlayerStats(PlayerProfile.Xp,
            d =>
            {
                int oldLevel = PlayerProfile.Level;
                PlayerProfile.ApplyServerData(d);
                result = new GameServerClient.LevelUpResult
                {
                    leveledUp = d.level > oldLevel,
                    newLevel = d.level,
                };
                fetched = true;
            },
            err => { Debug.LogError(err); fetched = true; });
        yield return new WaitUntil(() => fetched);

        xpText.alpha = 1f;
        if (levelLabel != null) { levelLabel.alpha = 1f; levelLabel.text = $"Lv {PlayerProfile.Level - (result.leveledUp ? 1 : 0)}"; }

        yield return AnimateXpBar(gained, result);

        yield return new WaitForSecondsRealtime(buttonsDelay);
        SetButtonsVisible(true);
    }

    private IEnumerator AnimateXpBar(int gained, GameServerClient.LevelUpResult result)
    {
        // Without server-provided per-level start XP, we approximate using PlayerProfile values.
        int finalXp = PlayerProfile.Xp;
        int xpForNextAtFinish = PlayerProfile.XpForNextLevel;

        if (!result.leveledUp)
        {
            int startXp = finalXp - gained;
            int prevThreshold = Mathf.Max(0, finalXp - (int)(xpForNextAtFinish > 0 ? xpForNextAtFinish * 0.5f : 0));
            // simpler: just animate from (start/threshold)  (end/threshold)
            float fromPct = xpForNextAtFinish > 0 ? Mathf.Clamp01((float)startXp / xpForNextAtFinish) : 0f;
            float toPct = xpForNextAtFinish > 0 ? Mathf.Clamp01((float)finalXp / xpForNextAtFinish) : 1f;

            for (float t = 0f; t < xpFillTime; t += Time.unscaledDeltaTime)
            {
                float pct = t / xpFillTime;
                float eased = 1f - Mathf.Pow(1f - pct, 2f);
                if (xpFill != null) xpFill.fillAmount = Mathf.Lerp(fromPct, toPct, eased);
                xpText.text = $"+{Mathf.RoundToInt(gained * eased)} XP";
                yield return null;
            }
            xpText.text = $"+{gained} XP";
        }
        else
        {
            // Fill to 1.0 first, flash level up, then fill remaining into new bar
            float halfTime = xpFillTime * 0.5f;
            for (float t = 0f; t < halfTime; t += Time.unscaledDeltaTime)
            {
                float eased = 1f - Mathf.Pow(1f - t / halfTime, 2f);
                if (xpFill != null) xpFill.fillAmount = eased;
                xpText.text = $"+{Mathf.RoundToInt(gained * eased * 0.5f)} XP";
                yield return null;
            }
            if (xpFill != null) xpFill.fillAmount = 1f;

            AudioManager.Play(SfxId.LevelUp);
            yield return ShowLevelUp(result.newLevel);

            if (xpFill != null) xpFill.fillAmount = 0f;
            float endPct = xpForNextAtFinish > 0 ? Mathf.Clamp01((float)finalXp / xpForNextAtFinish) : 1f;
            for (float t = 0f; t < halfTime; t += Time.unscaledDeltaTime)
            {
                float eased = 1f - Mathf.Pow(1f - t / halfTime, 2f);
                if (xpFill != null) xpFill.fillAmount = Mathf.Lerp(0f, endPct, eased);
                yield return null;
            }
            xpText.text = $"+{gained} XP";
            if (levelLabel != null) levelLabel.text = $"Lv {result.newLevel}";
        }
    }

    private IEnumerator ShowLevelUp(int newLevel)
    {
        if (levelUpText == null) yield break;
        levelUpText.text = $"LEVEL UP!  Lv {newLevel}";
        levelUpText.gameObject.SetActive(true);
        levelUpText.transform.localScale = Vector3.zero;

        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            float pct = t / 0.3f;
            float scale = pct < 0.6f
                ? Mathf.Lerp(0f, 1.4f, pct / 0.6f)
                : Mathf.Lerp(1.4f, 1f, (pct - 0.6f) / 0.4f);
            levelUpText.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        levelUpText.transform.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(levelUpHoldTime);

        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            float pct = t / 0.25f;
            levelUpText.color = new Color(levelUpText.color.r, levelUpText.color.g, levelUpText.color.b, 1f - pct);
            yield return null;
        }
        levelUpText.gameObject.SetActive(false);
        levelUpText.color = new Color(levelUpText.color.r, levelUpText.color.g, levelUpText.color.b, 1f);
    }

    private IEnumerator RevealText(TMP_Text label, float duration, bool slideUp)
    {
        Vector2 origin = label.rectTransform.anchoredPosition;
        Vector2 start = slideUp ? origin + Vector2.down * 30f : origin;

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float pct = t / duration;
            float eased = 1f - Mathf.Pow(1f - pct, 3f);
            label.alpha = eased;
            label.rectTransform.anchoredPosition = Vector2.Lerp(start, origin, eased);
            yield return null;
        }
        label.alpha = 1f;
        label.rectTransform.anchoredPosition = origin;
    }

    private IEnumerator PopInText(TMP_Text label)
    {
        float popDuration = 0.35f;
        label.alpha = 1f;
        for (float t = 0f; t < popDuration; t += Time.unscaledDeltaTime)
        {
            float pct = t / popDuration;
            float scale = pct < 0.5f
                ? Mathf.Lerp(0f, 1.25f, pct / 0.5f)
                : Mathf.Lerp(1.25f, 1f, (pct - 0.5f) / 0.5f);
            label.rectTransform.localScale = Vector3.one * scale;
            yield return null;
        }
        label.rectTransform.localScale = Vector3.one;
    }

    private IEnumerator Wobble(TMP_Text label)
    {
        while (true)
        {
            float angle = Mathf.Sin(Time.unscaledTime * wobbleSpeed * Mathf.PI) * wobbleAngle;
            label.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }
    }

    private void SetButtonsVisible(bool visible)
    {
        levelSelectButton.gameObject.SetActive(visible);
        restartButton.gameObject.SetActive(visible);
    }
}