using UnityEngine;

public class EffectReaction : MonoBehaviour
{
    [SerializeField] private GameObject effectLabelPrefab;

    private static readonly Color BuffColor = new(0.35f, 1f, 0.45f);
    private static readonly Color DebuffColor = new(1f, 0.35f, 0.35f);

    private BattleUnit _unit;
    private EffectParticles _particles;

    private void Awake()
    {
        _unit = GetComponent<BattleUnit>();
        _particles = GetComponentInChildren<EffectParticles>();
        _unit.OnStatModifierApplied += React;
    }

    private void OnDestroy() => _unit.OnStatModifierApplied -= React;

    private void React(StatType stat, float multiplier, int duration)
    {
        bool isBuff = multiplier >= 1f;

        if (_particles != null)
        {
            if (isBuff) _particles.PlayBuff(stat);
            else _particles.PlayDebuff(stat);
        }

        SpawnLabel(stat, multiplier, isBuff);
    }

    private void SpawnLabel(StatType stat, float multiplier, bool isBuff)
    {
        if (effectLabelPrefab == null) return;

        string statAbbr = stat switch
        {
            StatType.Attack => "ATK",
            StatType.Defense => "DEF",
            StatType.Magic => "MGC",
            StatType.Mana => "MNA",
            _ => stat.ToString(),
        };

        int pct = Mathf.RoundToInt(Mathf.Abs(multiplier - 1f) * 100f);
        string text = $"{statAbbr} {(isBuff ? "+" : "-")}{pct}%";

        Vector3 pos = transform.position
            + Vector3.up * 1.1f
            + Vector3.right * Random.Range(-0.3f, 0.3f);

        var go = Instantiate(effectLabelPrefab, pos, Quaternion.identity);
        go.GetComponent<EffectLabel>()?.Setup(text, isBuff ? BuffColor : DebuffColor);
    }
}