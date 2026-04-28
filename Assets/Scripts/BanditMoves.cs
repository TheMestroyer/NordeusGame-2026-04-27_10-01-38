
public class RustyBlade : MeleeMove
{
    public RustyBlade() : base("Rusty Blade", DamageType.Physical, manaCost: 0) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Moderate);
        target.TakeDamage(damage);
    }
}
public class DirtyKick : MeleeMove
{
    public DirtyKick() : base("Dirty Kick", DamageType.Physical, manaCost: 6) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Light);
        target.TakeDamage(damage);
        target.ApplyStatModifier(StatType.Defense, 0.5f, 2);
    }
}
public class Frenzy : EffectMove
{
    public Frenzy() : base("Frenzy", manaCost: 8) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        user.ApplyStatModifier(StatType.Attack, 1.5f, 2);
    }
}
public class Headbutt : MeleeMove
{
    public Headbutt() : base("Headbutt", DamageType.Physical, manaCost: 10) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Heavy);
        target.TakeDamage(damage);
    }
}
