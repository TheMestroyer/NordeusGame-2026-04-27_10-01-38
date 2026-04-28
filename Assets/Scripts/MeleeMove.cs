
public abstract class MeleeMove : Move
{
    protected MeleeMove(string name, DamageType damageType, int manaCost = 0)
        : base(name, damageType, manaCost) { }
}
