using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance { get; private set; }

    private Vector3 _origin;
    private Coroutine _active;

    private void Awake()
    {
        Instance = this;
        _origin = transform.localPosition;
    }

    public static void Shake(float intensity, float duration)
    {
        if (Instance == null) return;
        if (Instance._active != null) Instance.StopCoroutine(Instance._active);
        Instance._active = Instance.StartCoroutine(Instance.DoShake(intensity, duration));
    }

    private IEnumerator DoShake(float intensity, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float strength = intensity * (1f - t / duration);
            transform.localPosition = _origin + (Vector3)(Random.insideUnitCircle * strength);
            yield return null;
        }
        transform.localPosition = _origin;
        _active = null;
    }
}