using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Combat;

public interface IAttackStrategy
{
    string StrategyName { get; }
    void Attack(Character self, Character target, ICombatContext ctx);
}
