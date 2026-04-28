
public class Firebolt : RangedMove
{
    public Firebolt() : base("Firebolt", DamageType.Magic, manaCost: 15) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcMagicDamage(user, DamageScale.Moderate);
        target.TakeDamage(damage);
    }
}
public class ArcaneSurge : EffectMove
{
    public ArcaneSurge() : base("Arcane Surge", manaCost: 10) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        user.ApplyStatModifier(StatType.Magic, 1.5f, 2);
    }
}

public class ManaDrain : MeleeMove
{
    public ManaDrain() : base("Mana Drain", DamageType.Magic, manaCost: 12) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        int damage = CalcMagicDamage(user, DamageScale.Light);
        target.TakeDamage(damage);
        target.ApplyStatModifier(StatType.Magic, 0.5f, 2);

        int stolen = damage;
        target.SpendMana(stolen);
        user.RestoreMana(stolen);
    }
}
public class HexShield : EffectMove
{
    public HexShield() : base("Hex Shield", manaCost: 10) { }

    protected override void Execute(BattleUnit user, BattleUnit target)
    {
        user.ApplyStatModifier(StatType.Defense, 1.5f, 2);
    }
}
