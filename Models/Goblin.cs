using ArenaOfHeroes.Combat;

namespace ArenaOfHeroes.Models;

public class Goblin : Monster
{
    public override string Name => "Гоблин-разбойник";
    public override string Description => "Проворный мелкий монстр, бьёт быстро.";

    public Goblin() : base(maxHealth: 60, attackPower: 12, expReward: 50, new AggressiveAttackStrategy()) { }
}
