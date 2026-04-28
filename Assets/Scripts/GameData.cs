using System.Collections.Generic;

[System.Serializable]
public enum MoveType
{
    Ranged,
    Melee,
    Effect
}

[System.Serializable]
public enum RangedMoves
{
    ShadowBolt,
    WebThrow,
    FlameBreath,
    FireBolt,
}

[System.Serializable]
public enum MeleeMoves
{
   Slash,
   Bite,
   Pounce,
   ClawSwipe,
   RustyBlade,
   DirtyKick,
   Headbutt
}

[System.Serializable]
public enum EffectMoves
{
    ShieldUp,
    BattleCry,
    SecondWind,
    DrainLife,
    Curse,
    DarkPact,
    Skitter,
    Intimidate,
    DragonScales,
    Frenzy,
    ArcaneSurge,
    HexShield,
    ManaDrain
}


public class Stats
{
    public int hp;
    public int mana;
    public float shield;
    public float damageBuff;
    public float magicBuff;
}

[System.Serializable]
public class EnemyData
{
    public string id;
    public Stats stats;
}

[System.Serializable]
public class PlayerBaseStats
{
    public int maxHp;
    public int baseDamage;
    public float moveSpeed;
    public float attackRate;
}

[System.Serializable]
public class Wave
{
    public List<string> enemies;
    public float spawnInterval;
}

[System.Serializable]
public class LevelData
{
    public int id;
    public string name;
    public List<Wave> waves;
}

[System.Serializable] public class EnemyList { public List<EnemyData> items; }
[System.Serializable] public class LevelList { public List<LevelData> items; }
