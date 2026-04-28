using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UnitHUD : MonoBehaviour
{
    [SerializeField] private Image hpFill;
    [SerializeField] private Image manaFill;
    [SerializeField] private RectTransform hpBarRoot;

    private BattleUnit _unit;
    private Vector2 _hpBarOrigin;

    public void SetUnit(BattleUnit unit)
    {
        if (_unit != null) _unit.OnHit -= OnHit;
        _unit = unit;
        _unit.OnHit += OnHit;
        if (hpBarRoot != null) _hpBarOrigin = hpBarRoot.anchoredPosition;
    }

    private void Update()
    {
        if (_unit == null) return;
        hpFill.fillAmount = (float)_unit.HP / _unit.MaxHP;
        manaFill.fillAmount = (float)_unit.Mana / _unit.MaxMana;
    }

    private void OnDestroy()
    {
        if (_unit != null) _unit.OnHit -= OnHit;
    }

    private void OnHit(int _) => StartCoroutine(ShakeBar());

    private IEnumerator ShakeBar()
    {
        if (hpBarRoot == null) yield break;

        float duration = 0.28f;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float intensity = Mathf.Lerp(5f, 0f, t / duration);
            hpBarRoot.anchoredPosition = _hpBarOrigin + Vector2.right * (Random.Range(-1f, 1f) * intensity);
            yield return null;
        }
        hpBarRoot.anchoredPosition = _hpBarOrigin;
    }
}