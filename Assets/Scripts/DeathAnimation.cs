using System.Collections;
using UnityEngine;

public class DeathAnimation : MonoBehaviour
{
    [SerializeField] private float jumpHeight = 0.45f;
    [SerializeField] private float jumpDuration = 0.18f;
    [SerializeField] private float fallDuration = 0.32f;

    private BattleUnit _unit;
    private Vector3 _origin;

    private void Awake()
    {
        _unit = GetComponent<BattleUnit>();
        _origin = transform.position;
        _unit.OnDeath += Play;
    }

    private void OnDestroy() => _unit.OnDeath -= Play;

    private void Play() => StartCoroutine(Routine());

    private IEnumerator Routine()
    {
        Vector3 top = _origin + Vector3.up * jumpHeight;

        for (float t = 0f; t < jumpDuration; t += Time.deltaTime)
        {
            float pct = t / jumpDuration;
            transform.position = Vector3.Lerp(_origin, top, Mathf.Sin(pct * Mathf.PI * 0.5f));
            yield return null;
        }

        Vector3 land = _origin + Vector3.down * 0.06f;

        for (float t = 0f; t < fallDuration; t += Time.deltaTime)
        {
            float pct = t / fallDuration;
            float eased = pct * pct;
            transform.position = Vector3.Lerp(top, land, eased);
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, -90f, pct));
            yield return null;
        }

        transform.position = land;
        transform.rotation = Quaternion.Euler(0f, 0f, -90f);
    }
}