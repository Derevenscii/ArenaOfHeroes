using ArenaOfHeroes.Abilities;
using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Items;

namespace ArenaOfHeroes.Models;

public abstract class Hero : Character
{
    private readonly string _heroName;
    private int _mana;
    private int _maxMana;
    private int _level = 1;
    private int _experience;

    public override string Name => _heroName;
    public abstract string ClassName { get; }
    public IAbility SpecialAbility { get; }
    public Inventory Inventory { get; }

    public int MaxMana
    {
        get => _maxMana;
        protected set => _maxMana = Math.Max(0, value);
    }

    public int Mana
    {
        get => _mana;
        protected set => _mana = Math.Clamp(value, 0, MaxMana);
    }

    public int Level => _level;
    public int Experience => _experience;
    public int ExpToNextLevel => _level * 100;

    protected Hero(string name, int maxHealth, int maxMana, int attackPower, IAbility ability)
        : base(maxHealth, attackPower)
    {
        _heroName = string.IsNullOrWhiteSpace(name) ? "Безымянный" : name.Trim();
        MaxMana = maxMana;
        Mana = maxMana;
        SpecialAbility = ability;
        Inventory = new Inventory(6);
    }

    public bool TrySpendMana(int cost)
    {
        if (cost < 0 || Mana < cost) return false;
        Mana -= cost;
        return true;
    }

    public void RestoreMana(int amount)
    {
        if (amount > 0) Mana += amount;
    }

    public void IncreaseStats(int bonusHp, int bonusMana, int bonusAtk)
    {
        MaxHealth += bonusHp;
        Health += bonusHp;
        MaxMana += bonusMana;
        Mana += bonusMana;
        AttackPower += bonusAtk;
    }

    public bool GainExperience(int amount)
    {
        if (amount <= 0) return false;
        _experience += amount;
        bool leveledUp = false;

        while (_experience >= ExpToNextLevel)
        {
            _experience -= ExpToNextLevel;
            _level++;
            IncreaseStats(20, 10, 5);
            Health = MaxHealth;
            Mana = MaxMana;
            leveledUp = true;
        }
        return leveledUp;
    }

    public override void TakeTurn(ICombatContext ctx)
    {
        IsDefending = false;
        bool turnCompleted = false;

        while (!turnCompleted)
        {
            int action = ctx.RequestPlayerAction(this);
            switch (action)
            {
                case 1:
                    ctx.Log($"{Name} атакует {ctx.Enemy.Name} на {AttackPower} урона!");
                    ctx.Enemy.TakeDamage(AttackPower);
                    turnCompleted = true;
                    break;
                case 2:
                    if (SpecialAbility.Execute(this, ctx.Enemy, ctx))
                        turnCompleted = true;
                    else
                        ctx.Log("Недостаточно маны или способность перезаряжается!");
                    break;
                case 3:
                    turnCompleted = UseInventoryItem(ctx);
                    break;
                case 4:
                    IsDefending = true;
                    RestoreMana(10);
                    ctx.Log($"{Name} встаёт в защитную стойку (урон снижен вдвое, +10 маны).");
                    turnCompleted = true;
                    break;
            }
        }
    }

    private bool UseInventoryItem(ICombatContext ctx)
    {
        if (Inventory.Count == 0)
        {
            ctx.Log("Инвентарь пуст!");
            return false;
        }

        int idx = ctx.RequestItemIndex(this);
        var item = Inventory.TakeAt(idx);
        if (item == null) return false;

        Character target = item.IsOffensive ? ctx.Enemy : this;
        item.Use(target, ctx);
        return true;
    }

    public override void OnTurnEnd()
    {
        base.OnTurnEnd();
        SpecialAbility.TickCooldown();
    }

    public override string ToString() =>
        $"{Name} ({ClassName}, Ур.{Level}) [HP: {Health}/{MaxHealth} | MP: {Mana}/{MaxMana} | Атака: {AttackPower}]";
}
