using System;
using System.Collections.Generic;
using UnityEngine;

public enum StatType { Attack, Defense, Magic, Mana }

public struct StatModifier
{
    public StatType Stat;
    public float Multiplier;
    public int TurnsLeft;

    public StatModifier(StatType stat, float multiplier, int duration)
    {
        Stat = stat; Multiplier = multiplier; TurnsLeft = duration;
    }
}

public class BattleUnit : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] private int baseAttack = 10;
    [SerializeField] private int baseDefense = 5;
    [SerializeField] private int baseMagic = 10;
    [SerializeField] private int maxHP = 100;

    [Header("Mana")]
    [SerializeField] private int maxMana = 50;
    [SerializeField] private int manaRegenPerTurn = 5;

    [Header("Identity")]
    [SerializeField] private bool isPlayer;

    public event Action<int> OnHit;
    public event Action OnDeath;
    public event Action<StatType, float, int> OnStatModifierApplied;

    public string UnitName { get; set; } = "Unit";
    public int MaxHP => maxHP;
    public int HP { get; private set; }
    public int MaxMana => ApplyModifiers(StatType.Mana, maxMana);
    public int Mana { get; private set; }
    public int Attack => ApplyModifiers(StatType.Attack, baseAttack);
    public int Defense => ApplyModifiers(StatType.Defense, baseDefense);
    public int Magic => ApplyModifiers(StatType.Magic, baseMagic);
    public bool IsAlive => HP > 0;

    private readonly List<StatModifier> _modifiers = new();
    public IReadOnlyList<StatModifier> Modifiers => _modifiers;

    public void Initialize(string name, int hp, int mana, int attack, int defense, int magic)
    {
        UnitName = name;
        maxHP = hp; maxMana = mana;
        baseAttack = attack; baseDefense = defense; baseMagic = magic;
        HP = maxHP; Mana = maxMana;
        _modifiers.Clear();
    }

    protected virtual void Awake()
    {
        HP = maxHP;
        Mana = maxMana;
    }

    public void TakeDamage(int amount)
    {
        int actual = Mathf.Max(0, amount);
        HP = Mathf.Max(0, HP - actual);
        BattleLog.Log($"{UnitName} takes {actual} damage.  (HP {HP}/{MaxHP})",
            isPlayer ? BattleLog.LogType.Enemy : BattleLog.LogType.Player);

        if (actual > 0) OnHit?.Invoke(actual);

        if (!IsAlive)
        {
            AudioManager.Play(isPlayer ? SfxId.PlayerDeath : SfxId.EnemyDeath);
            OnDeath?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        int actual = Mathf.Min(amount, MaxHP - HP);
        HP = Mathf.Min(MaxHP, HP + actual);
        BattleLog.Log($"{UnitName} recovers {actual} HP.  (HP {HP}/{MaxHP})", BattleLog.LogType.Heal);
        if (actual > 0) AudioManager.Play(SfxId.Heal);
    }

    public bool SpendMana(int amount)
    {
        if (amount <= 0) return true;
        if (Mana < amount)
        {
            BattleLog.Log($"{UnitName} doesn't have enough mana!", BattleLog.LogType.System);
            return false;
        }
        Mana -= amount;
        return true;
    }

    public void RestoreMana(int amount)
    {
        int actual = Mathf.Min(amount, MaxMana - Mana);
        Mana = Mathf.Min(MaxMana, Mana + actual);
    }

    public void ApplyStatModifier(StatType stat, float multiplier, int duration)
    {
        _modifiers.Add(new StatModifier(stat, multiplier, duration));
        OnStatModifierApplied?.Invoke(stat, multiplier, duration);
        AudioManager.Play(multiplier >= 1f ? SfxId.Buff : SfxId.Debuff);
    }

    public void TickModifiers()
    {
        RestoreMana(manaRegenPerTurn);
        for (int i = _modifiers.Count - 1; i >= 0; i--)
        {
            var m = _modifiers[i];
            m.TurnsLeft--;
            if (m.TurnsLeft <= 0)
            {
                BattleLog.Log($"{UnitName}'s {m.Stat} returned to normal.", BattleLog.LogType.System);
                _modifiers.RemoveAt(i);
            }
            else _modifiers[i] = m;
        }
    }

    private int ApplyModifiers(StatType stat, int baseStat)
    {
        float result = baseStat;
        foreach (var m in _modifiers)
            if (m.Stat == stat) result *= m.Multiplier;
        return Mathf.Max(0, Mathf.RoundToInt(result));
    }
}