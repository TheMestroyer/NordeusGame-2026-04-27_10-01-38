using System;
using System.Collections;
using UnityEngine;

public class BattleAnimator : MonoBehaviour
{
    public static BattleAnimator Instance { get; private set; }

    [SerializeField] private Transform playerVisual;
    [SerializeField] private Transform enemyVisual;
    [SerializeField] private float arcHeight = 1.5f;
    [SerializeField] private float forwardDuration = 0.35f;
    [SerializeField] private float returnDuration = 0.2f;
    [SerializeField] private float impactPause = 0.08f;

    private void Awake() => Instance = this;

    public IEnumerator PlayMeleeAttack(bool playerAttacks, Action onImpact)
    {
        Transform attacker = playerAttacks ? playerVisual : enemyVisual;
        Transform target = playerAttacks ? enemyVisual : playerVisual;

        Vector3 origin = attacker.position;
        Vector3 dest = target.position;

        yield return Arc(attacker, origin, dest, forwardDuration, arcHeight);
        onImpact?.Invoke();
        yield return new WaitForSeconds(impactPause);
        yield return Arc(attacker, dest, origin, returnDuration, 0f);
        attacker.position = origin;
    }

    private IEnumerator Arc(Transform t, Vector3 from, Vector3 to, float duration, float height)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float f = Mathf.Clamp01(elapsed / duration);
            Vector3 pos = Vector3.Lerp(from, to, f);
            pos.y += height * Mathf.Sin(f * Mathf.PI);
            t.position = pos;
            yield return null;
        }
        t.position = to;
    }
}
