
public abstract class EffectMove : Move
{
    protected EffectMove(string name, int manaCost = 0)
        : base(name, DamageType.None, manaCost) { }
}
