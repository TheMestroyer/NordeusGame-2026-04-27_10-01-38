using System.Collections;
using TMPro;
using UnityEngine;

public class EffectLabel : MonoBehaviour
{
    [SerializeField] private TextMeshPro label;
    [SerializeField] private float riseSpeed = 1.4f;
    [SerializeField] private float lifetime = 1.1f;

    public void Setup(string text, Color color)
    {
        if (label == null) label = GetComponent<TextMeshPro>();
        label.text = text;
        label.color = color;
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        Color baseColor = label.color;

        for (float t = 0f; t < lifetime; t += Time.deltaTime)
        {
            float pct = t / lifetime;

            float scale = pct < 0.12f
                ? Mathf.Lerp(0f, 1.3f, pct / 0.12f)
                : Mathf.Lerp(1.3f, 1.0f, (pct - 0.12f) / 0.18f);
            transform.localScale = Vector3.one * Mathf.Clamp(scale, 0f, 1.3f);

            transform.position += Vector3.up * riseSpeed * Time.deltaTime;

            float alpha = pct < 0.55f ? 1f : 1f - ((pct - 0.55f) / 0.45f);
            label.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }

        Destroy(gameObject);
    }
}