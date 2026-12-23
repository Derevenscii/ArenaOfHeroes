using ArenaOfHeroes.Combat;

namespace ArenaOfHeroes.Models;

public class Orc : Monster
{
    public override string Name => "Орк-берсерк";
    public override string Description => "Свирепый воин с шансом нанести критический удар.";

    public Orc() : base(maxHealth: 95, attackPower: 16, expReward: 80, new HeavySmashStrategy()) { }
}
