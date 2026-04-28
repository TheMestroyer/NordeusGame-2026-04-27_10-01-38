using System.Collections;
using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] private TextMeshPro label;
    [SerializeField] private float riseSpeed = 1.8f;
    [SerializeField] private float lifetime = 0.75f;

    public void Setup(int damage)
    {
        if (label == null) label = GetComponent<TextMeshPro>();
        label.text = damage.ToString();
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        Color baseColor = label.color;

        for (float t = 0f; t < lifetime; t += Time.deltaTime)
        {
            float pct = t / lifetime;

            transform.position += Vector3.up * riseSpeed * Time.deltaTime;

            float scalePop = pct < 0.15f
                ? Mathf.Lerp(0.4f, 1.4f, pct / 0.15f)
                : Mathf.Lerp(1.4f, 0.9f, (pct - 0.15f) / 0.85f);
            transform.localScale = Vector3.one * scalePop;

            float alpha = pct < 0.5f ? 1f : 1f - ((pct - 0.5f) / 0.5f);
            label.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }
        Destroy(gameObject);
    }
}