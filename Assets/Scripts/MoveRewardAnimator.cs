using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveRewardAnimator : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform iconContainer;
    [SerializeField] private RectTransform destinationTarget;
    [SerializeField] private GameObject iconPrefab;
    [SerializeField] private MoveIconMap iconMap;
    [SerializeField] private Camera worldCamera;

    [Header("Timing")]
    [SerializeField] private float popOutDuration = 0.35f;
    [SerializeField] private float hoverDuration = 0.18f;
    [SerializeField] private float flyDuration = 0.85f;
    [SerializeField] private float fadeDuration = 0.18f;
    [SerializeField] private float staggerDelay = 0.18f;
    [SerializeField] private float arcHeight = 120f;

    public IEnumerator PlayReward(Vector3 worldOrigin, List<string> moveNames)
    {
        if (moveNames == null || moveNames.Count == 0) yield break;

        Camera utilCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        Vector2 originScreen = worldCamera.WorldToScreenPoint(worldOrigin);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            iconContainer, originScreen, utilCam, out Vector2 originLocal);

        Vector2 destScreen = RectTransformUtility.WorldToScreenPoint(utilCam, destinationTarget.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            iconContainer, destScreen, utilCam, out Vector2 destLocal);

        var coroutines = new List<Coroutine>();
        for (int i = 0; i < moveNames.Count; i++)
        {
            coroutines.Add(StartCoroutine(AnimateIcon(moveNames[i], originLocal, destLocal, i)));
            yield return new WaitForSeconds(staggerDelay);
        }
        foreach (var c in coroutines) yield return c;
    }

    private IEnumerator AnimateIcon(string moveName, Vector2 origin, Vector2 destination, int index)
    {
        var go = Instantiate(iconPrefab, iconContainer);
        var rect = (RectTransform)go.transform;
        var view = go.GetComponent<RewardIconView>();
        var cg = go.GetComponent<CanvasGroup>();
        if (view != null) view.SetIcon(iconMap?.GetIcon(moveName));

        rect.anchoredPosition = origin;
        rect.localScale = Vector3.zero;

        Vector2 sideOffset = new Vector2((index % 2 == 0 ? -1 : 1) * (40f + index * 12f), 30f + index * 8f);
        Vector2 popPos = origin + sideOffset;

        for (float t = 0f; t < popOutDuration; t += Time.deltaTime)
        {
            float pct = t / popOutDuration;
            float eased = 1f - Mathf.Pow(1f - pct, 3f);
            rect.anchoredPosition = Vector2.Lerp(origin, popPos, eased);
            rect.localScale = Vector3.one * Mathf.Lerp(0f, 1.3f, eased);
            yield return null;
        }
        rect.anchoredPosition = popPos;
        rect.localScale = Vector3.one * 1.3f;

        yield return new WaitForSeconds(hoverDuration);

        Vector2 mid = Vector2.Lerp(popPos, destination, 0.5f) + Vector2.up * arcHeight;
        for (float t = 0f; t < flyDuration; t += Time.deltaTime)
        {
            float pct = t / flyDuration;
            float eased = pct * pct;
            rect.anchoredPosition = QuadBezier(popPos, mid, destination, eased);
            rect.localScale = Vector3.one * Mathf.Lerp(1.3f, 0.6f, eased);
            rect.localRotation = Quaternion.Euler(0f, 0f, eased * 360f);
            yield return null;
        }

        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            float pct = t / fadeDuration;
            rect.localScale = Vector3.one * Mathf.Lerp(0.6f, 0f, pct);
            if (cg != null) cg.alpha = 1f - pct;
            yield return null;
        }
        Destroy(go);
    }

    private static Vector2 QuadBezier(Vector2 a, Vector2 b, Vector2 c, float t)
        => Vector2.Lerp(Vector2.Lerp(a, b, t), Vector2.Lerp(b, c, t), t);
}