
public abstract class RangedMove : Move
{
    protected RangedMove(string name, DamageType damageType, int manaCost = 0)
        : base(name, damageType, manaCost) { }
}
