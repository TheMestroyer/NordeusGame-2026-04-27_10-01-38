
public class Slash : MeleeMove
{
    public Slash() : base("Slash", DamageType.Physical, manaCost: 0) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcPhysicalDamage(user, target, DamageScale.Moderate);
        target.TakeDamage(damage);
    }
}

public class ShieldUp : EffectMove
{
    public ShieldUp() : base("Shield Up", manaCost: 8) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        user.ApplyStatModifier(StatType.Defense, 1.5f, 2);
    }
}

public class BattleCry : EffectMove
{
    public BattleCry() : base("Battle Cry", manaCost: 8) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        user.ApplyStatModifier(StatType.Attack, 1.5f, 2);
    }
}

public class SecondWind : EffectMove
{
    public SecondWind() : base("Second Wind", manaCost: 15) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int heal = CalcMagicHeal(user, DamageScale.Moderate);
        user.Heal(heal);
    }
}
