using ArenaOfHeroes.Combat;

namespace ArenaOfHeroes.Models;

public abstract class Character : IDamageable
{
    private int _health;
    private int _maxHealth;
    private int _attackPower;
    private int _poisonDamage;
    private int _poisonTurns;

    public abstract string Name { get; }
    public abstract string Description { get; }

    public int MaxHealth
    {
        get => _maxHealth;
        protected set => _maxHealth = Math.Max(1, value);
    }

    public int Health
    {
        get => _health;
        protected set => _health = Math.Clamp(value, 0, MaxHealth);
    }

    public int AttackPower
    {
        get => _attackPower;
        protected set => _attackPower = Math.Max(1, value);
    }

    public bool IsDefending { get; protected set; }
    public bool IsAlive => Health > 0;

    protected Character(int maxHealth, int attackPower)
    {
        MaxHealth = maxHealth;
        Health = maxHealth;
        AttackPower = attackPower;
    }

    public abstract void TakeTurn(ICombatContext ctx);

    public virtual void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        int finalDamage = IsDefending ? Math.Max(1, amount / 2) : amount;
        Health -= finalDamage;
    }

    public virtual void Heal(int amount)
    {
        if (amount <= 0) return;
        Health += amount;
    }

    public void ApplyPoison(int damagePerTurn, int turns)
    {
        _poisonDamage = Math.Max(0, damagePerTurn);
        _poisonTurns = Math.Max(0, turns);
    }

    public virtual void OnTurnEnd()
    {
        if (_poisonTurns > 0)
        {
            Health -= _poisonDamage;
            _poisonTurns--;
        }
    }

    public override string ToString() => $"{Name} [HP: {Health}/{MaxHealth} | Атака: {AttackPower}]";
}
