using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Combat;

public class HeavySmashStrategy : IAttackStrategy
{
    private readonly Random _rng = new();
    public string StrategyName => "Сокрушительный удар";

    public void Attack(Character self, Character target, ICombatContext ctx)
    {
        bool crit = _rng.Next(100) < 30;
        int dmg = crit ? (int)(self.AttackPower * 1.5) : self.AttackPower;
        ctx.Log(crit
            ? $"{self.Name} впадает в ярость! КРИТИЧЕСКИЙ {StrategyName} на {dmg} урона!"
            : $"{self.Name} наносит {StrategyName} на {dmg} урона.");
        target.TakeDamage(dmg);
    }
}
