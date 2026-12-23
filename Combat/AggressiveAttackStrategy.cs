using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Combat;

public class AggressiveAttackStrategy : IAttackStrategy
{
    public string StrategyName => "Быстрый выпад";

    public void Attack(Character self, Character target, ICombatContext ctx)
    {
        int dmg = Math.Max(1, self.AttackPower);
        ctx.Log($"{self.Name} совершает {StrategyName} и наносит {dmg} ед. урона!");
        target.TakeDamage(dmg);
    }
}
