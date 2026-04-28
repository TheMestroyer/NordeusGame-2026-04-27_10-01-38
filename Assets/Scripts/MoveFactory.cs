public static class MoveFactory
{
    public static Move Create(string name) => name switch
    {
        "Slash" => new Slash(),
        "Bite" => new Bite(),
        "Claw Swipe" => new ClawSwipe(),
        "Rusty Blade" => new RustyBlade(),
        "Dirty Kick" => new DirtyKick(),
        "Headbutt" => new Headbutt(),
        "Pounce" => new Pounce(),
        "Drain Life" => new DrainLife(),
        "Mana Drain" => new ManaDrain(),
        "Shadow Bolt" => new ShadowBolt(),
        "Web Throw" => new WebThrow(),
        "Flame Breath" => new FlameBreath(),
        "Firebolt" => new Firebolt(),
        "Shield Up" => new ShieldUp(),
        "Battle Cry" => new BattleCry(),
        "Second Wind" => new SecondWind(),
        "Curse" => new Curse(),
        "Dark Pact" => new DarkPact(),
        "Skitter" => new Skitter(),
        "Intimidate" => new Intimidate(),
        "Dragon Scales" => new DragonScales(),
        "Frenzy" => new Frenzy(),
        "Arcane Surge" => new ArcaneSurge(),
        "Hex Shield" => new HexShield(),
        _ => null,
    };
}
