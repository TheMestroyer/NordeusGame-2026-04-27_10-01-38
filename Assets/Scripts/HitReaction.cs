using System.Collections;
using UnityEngine;

public class HitReaction : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject damageNumberPrefab;
    [SerializeField] private float knockbackDistance = 0.35f;
    [SerializeField] private float knockbackDuration = 0.14f;
    [SerializeField] private float flashDuration = 0.12f;
    [SerializeField] private float hitStopDuration = 0.07f;
    [SerializeField] private int knockbackDirection = 1;

    private BattleUnit _unit;
    private Vector3 _origin;

    private static Coroutine _activeHitStop;
    private static HitReaction _hitStopOwner;

    private void Awake()
    {
        _unit = GetComponent<BattleUnit>();
        _origin = transform.position;
        _unit.OnHit += React;
    }

    private void OnDestroy() => _unit.OnHit -= React;

    private void React(int damage)
    {
        StopAllCoroutines();
        transform.position = _origin;

        StartCoroutine(Flash());
        StartCoroutine(Knockback());
        TriggerHitStop();
        ScreenShake.Shake(0.18f, 0.22f);
        SpawnDamageNumber(damage);
    }

    private void TriggerHitStop()
    {
        if (_activeHitStop != null && _hitStopOwner != null)
            _hitStopOwner.StopCoroutine(_activeHitStop);
        _hitStopOwner = this;
        _activeHitStop = StartCoroutine(HitStopRoutine());
    }

    private IEnumerator HitStopRoutine()
    {
        Time.timeScale = 0.04f;
        yield return new WaitForSecondsRealtime(hitStopDuration);
        Time.timeScale = 1f;
    }

    private IEnumerator Flash()
    {
        if (spriteRenderer == null) yield break;
        spriteRenderer.color = Color.white;
        float t = 0f;
        while (t < flashDuration)
        {
            float pct = t / flashDuration;
            spriteRenderer.color = Color.Lerp(Color.white, Color.red, pct * 0.6f);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        spriteRenderer.color = Color.white;
    }

    private IEnumerator Knockback()
    {
        Vector3 pushed = _origin + Vector3.right * (knockbackDirection * knockbackDistance);
        float half = knockbackDuration * 0.5f;

        for (float t = 0f; t < half; t += Time.unscaledDeltaTime)
        {
            transform.position = Vector3.Lerp(_origin, pushed, t / half);
            yield return null;
        }
        for (float t = 0f; t < half; t += Time.unscaledDeltaTime)
        {
            transform.position = Vector3.Lerp(pushed, _origin, t / half);
            yield return null;
        }
        transform.position = _origin;
    }

    private void SpawnDamageNumber(int damage)
    {
        if (damageNumberPrefab == null) return;
        Vector3 spawnPos = transform.position + Vector3.up * 0.7f
                         + Vector3.right * Random.Range(-0.25f, 0.25f);
        var go = Instantiate(damageNumberPrefab, spawnPos, Quaternion.identity);
        go.GetComponent<DamageNumber>()?.Setup(damage);
    }
}