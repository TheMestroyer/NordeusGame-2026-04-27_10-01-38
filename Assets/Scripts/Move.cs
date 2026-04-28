using UnityEngine;

public enum DamageType
{
    Physical,
    Magic,
    None
}

//In percent of base stat 60 <=> 60% of base
public enum DamageScale
{
    Light = 60,
    Moderate = 100,
    Heavy = 150
}
public abstract class Move
{
    public string Name { get; private set; }
    public DamageType DamageType { get; protected set; }

    public int ManaCost { get; protected set; }

    protected Move(string name, DamageType damageType = DamageType.None, int manaCost = 0)
    {
        Name = name;
        DamageType = damageType;
        ManaCost = manaCost;
    }

    public bool CanExecute(BattleUnit user) => user.Mana >= ManaCost;

    public bool TryExecute(BattleUnit user, BattleUnit target)
    {
        if (!user.SpendMana(ManaCost))
            return false;

        Execute(user, target);
        return true;
    }

    protected abstract void Execute(BattleUnit user, BattleUnit target);

    protected int CalcPhysicalDamage(BattleUnit user, BattleUnit target, DamageScale scale)
    {
        float raw = user.Attack * ((int)scale / 100f);
        return Mathf.Max(1, Mathf.FloorToInt(raw - target.Defense));
    }

    protected int CalcMagicDamage(BattleUnit user, DamageScale scale)
    {
        float raw = user.Magic * ((int)scale / 100f);
        return Mathf.Max(1, Mathf.FloorToInt(raw));
    }
    protected int CalcMagicHeal(BattleUnit user, DamageScale scale)
    {
        return Mathf.Max(1, Mathf.FloorToInt(user.Magic * ((int)scale / 100f)));
    }

    public override string ToString() => Name;
}