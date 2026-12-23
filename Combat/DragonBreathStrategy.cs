using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Combat;

public class DragonBreathStrategy : IAttackStrategy
{
    private int _turnCounter;
    public string StrategyName => "Огненное дыхание";

    public void Attack(Character self, Character target, ICombatContext ctx)
    {
        _turnCounter++;
        if (_turnCounter % 2 == 0)
        {
            int dmg = (int)(self.AttackPower * 1.6);
            ctx.Log($"{self.Name} извергает {StrategyName}! Огромный урон: {dmg}!");
            target.TakeDamage(dmg);
        }
        else
        {
            int dmg = self.AttackPower;
            ctx.Log($"{self.Name} бьёт когтями на {dmg} урона и набирает воздух...");
            target.TakeDamage(dmg);
        }
    }
}
