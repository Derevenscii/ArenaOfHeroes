using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Combat;

public class DarkDrainStrategy : IAttackStrategy
{
    public string StrategyName => "Похищение жизни";

    public void Attack(Character self, Character target, ICombatContext ctx)
    {
        int dmg = self.AttackPower;
        int heal = dmg / 2;
        ctx.Log($"{self.Name} применяет «{StrategyName}»: {dmg} урона и восстанавливает себе {heal} HP.");
        target.TakeDamage(dmg);
        self.Heal(heal);
    }
}
