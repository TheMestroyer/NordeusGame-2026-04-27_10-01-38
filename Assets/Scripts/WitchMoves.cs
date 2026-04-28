using UnityEngine;


public class ShadowBolt : RangedMove
{
    public ShadowBolt() : base("Shadow Bolt", DamageType.Magic, manaCost: 20) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcMagicDamage(user, DamageScale.Heavy);
        target.TakeDamage(damage);
    }
}


public class DrainLife : MeleeMove
{
    public DrainLife() : base("Drain Life", DamageType.Magic, manaCost: 12) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcMagicDamage(user, DamageScale.Light);
        target.TakeDamage(damage);
        user.Heal(damage); // heals exactly what was dealt (pre-clamp)
    }
}


public class Curse : EffectMove
{
    public Curse() : base("Curse", manaCost: 10) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        target.ApplyStatModifier(StatType.Attack, 0.5f, 2);
    }
}


public class DarkPact : EffectMove
{
    private const float HpCostPercent = 0.15f;

    public DarkPact() : base("Dark Pact", manaCost: 0) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int hpCost = Mathf.Max(1, Mathf.FloorToInt(user.MaxHP * HpCostPercent));
        user.TakeDamage(hpCost);
        user.ApplyStatModifier(StatType.Magic, 1.5f, 2);
    }
}
