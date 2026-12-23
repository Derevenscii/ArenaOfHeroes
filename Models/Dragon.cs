using ArenaOfHeroes.Combat;

namespace ArenaOfHeroes.Models;

public class Dragon : Monster
{
    public override string Name => "Древний Дракон (БОСС)";
    public override string Description => "Финальный босс арены. Каждый второй ход дышит пламенем.";

    public Dragon() : base(maxHealth: 180, attackPower: 22, expReward: 300, new DragonBreathStrategy()) { }
}
