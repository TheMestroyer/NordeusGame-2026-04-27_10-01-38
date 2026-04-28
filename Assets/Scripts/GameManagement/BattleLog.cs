using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleLog : MonoBehaviour
{
    public static BattleLog Instance { get; private set; }

    public enum LogType { Default, Player, Enemy, Heal, Buff, Debuff, System }

    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Transform messageContainer;
    [SerializeField] private GameObject messagePrefab;
    [SerializeField] private int maxMessages = 40;
    [SerializeField] private float normalFontSize = 13f;
    [SerializeField] private float popFontSize = 22f;
    [SerializeField] private float popDuration = 0.35f;

    private readonly Queue<GameObject> _pool = new();

    private void Awake() => Instance = this;

    public static void Log(string text, LogType type = LogType.Default)
        => Instance?.AddEntry(text, type);

    private void AddEntry(string text, LogType type)
    {
        if (_pool.Count >= maxMessages)
            Destroy(_pool.Dequeue());

        var go = Instantiate(messagePrefab, messageContainer);
        var label = go.GetComponent<TMP_Text>();
        label.text = text;
        label.color = ColorFor(type);
        label.fontSize = popFontSize;
        _pool.Enqueue(go);

        StartCoroutine(ShrinkFont(label));
        StartCoroutine(ScrollToBottom());
    }

    private IEnumerator ShrinkFont(TMP_Text label)
    {
        for (float t = 0f; t < popDuration; t += Time.unscaledDeltaTime)
        {
            float pct = t / popDuration;
            float eased = 1f - (1f - pct) * (1f - pct);
            label.fontSize = Mathf.Lerp(popFontSize, normalFontSize, eased);
            yield return null;
        }
        label.fontSize = normalFontSize;
    }

    private IEnumerator ScrollToBottom()
    {
        yield return new WaitForEndOfFrame();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    private static Color ColorFor(LogType type) => type switch
    {
        LogType.Player => new Color(0.5f, 0.85f, 1f),
        LogType.Enemy => new Color(1f, 0.5f, 0.45f),
        LogType.Heal => new Color(0.5f, 1f, 0.6f),
        LogType.Buff => new Color(1f, 0.9f, 0.4f),
        LogType.Debuff => new Color(0.9f, 0.5f, 1f),
        LogType.System => new Color(0.75f, 0.75f, 0.75f),
        _ => Color.white,
    };
}