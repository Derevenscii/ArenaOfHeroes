using ArenaOfHeroes.Combat;

namespace ArenaOfHeroes.Models;

public abstract class Monster : Character
{
    private readonly IAttackStrategy _attackStrategy;
    public int ExperienceReward { get; }

    protected Monster(int maxHealth, int attackPower, int expReward, IAttackStrategy attackStrategy)
        : base(maxHealth, attackPower)
    {
        ExperienceReward = Math.Max(0, expReward);
        _attackStrategy = attackStrategy ?? throw new ArgumentNullException(nameof(attackStrategy));
    }

    public override void TakeTurn(ICombatContext ctx)
    {
        IsDefending = false;
        _attackStrategy.Attack(this, ctx.Player, ctx);
    }
}
