
public class Bite : MeleeMove
{
    public Bite() : base("Bite", DamageType.Physical, manaCost: 0) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Moderate);
        target.TakeDamage(damage);
    }
}

public class WebThrow : RangedMove
{
    public WebThrow() : base("Web Throw", DamageType.Physical, manaCost: 8) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Light);
        target.TakeDamage(damage);
        target.ApplyStatModifier(StatType.Defense, 0.5f, 2);
    }
}

public class Pounce : MeleeMove
{
    public Pounce() : base("Pounce", DamageType.Physical, manaCost: 10) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Heavy);
        target.TakeDamage(damage);
    }
}
public class Skitter : EffectMove
{
    public Skitter() : base("Skitter", manaCost: 8) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        user.ApplyStatModifier(StatType.Defense, 1.5f, 2);
    }
}
