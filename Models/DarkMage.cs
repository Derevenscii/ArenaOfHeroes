using ArenaOfHeroes.Combat;

namespace ArenaOfHeroes.Models;

public class DarkMage : Monster
{
    public override string Name => "Тёмный чернокнижник";
    public override string Description => "Вытягивает жизненную силу из героя.";

    public DarkMage() : base(maxHealth: 85, attackPower: 18, expReward: 100, new DarkDrainStrategy()) { }
}
