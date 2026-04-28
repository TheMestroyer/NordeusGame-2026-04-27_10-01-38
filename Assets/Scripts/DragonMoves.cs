
public class FlameBreath : RangedMove
{
    public FlameBreath() : base("Flame Breath", DamageType.Magic, manaCost: 25) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcMagicDamage(user, DamageScale.Heavy);
        target.TakeDamage(damage);
    }
}

public class ClawSwipe : MeleeMove
{
    public ClawSwipe() : base("Claw Swipe", DamageType.Physical, manaCost: 0) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Moderate);
        target.TakeDamage(damage);
    }
}

public class Intimidate : EffectMove
{
    public Intimidate() : base("Intimidate", manaCost: 10) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        target.ApplyStatModifier(StatType.Attack, 0.5f, 2);
    }
}

public class DragonScales : EffectMove
{
    public DragonScales() : base("Dragon Scales", manaCost: 10) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        user.ApplyStatModifier(StatType.Defense, 1.5f, 2);
    }
}
