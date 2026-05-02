using System.Text;
using TMPro;
using UnityEngine;

public class ActiveModifiersDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private BattleUnit unit;

    private static readonly string BuffHex = "#7BFF8F";
    private static readonly string DebuffHex = "#FF7B7B";
    private static readonly StringBuilder _sb = new();

    private void LateUpdate()
    {
        if (unit == null || label == null) return;

        _sb.Clear();
        var mods = unit.Modifiers;
        for (int i = 0; i < mods.Count; i++)
        {
            var m = mods[i];
            if (i > 0) _sb.Append("   ");
            bool buff = m.Multiplier >= 1f;
            int pct = Mathf.RoundToInt(Mathf.Abs(m.Multiplier - 1f) * 100f);
            string abbr = StatAbbr(m.Stat);
            string sign = buff ? "+" : "-";
            string color = buff ? BuffHex : DebuffHex;
            _sb.Append("<color=").Append(color).Append('>')
               .Append(abbr).Append(' ').Append(sign).Append(pct).Append("%")
               .Append(" (").Append(m.TurnsLeft).Append(')')
               .Append("</color>");
        }
        label.text = _sb.ToString();
    }

    private static string StatAbbr(StatType s) => s switch
    {
        StatType.Attack => "ATK",
        StatType.Defense => "DEF",
        StatType.Magic => "MGC",
        StatType.Mana => "MNA",
        _ => s.ToString(),
    };
}