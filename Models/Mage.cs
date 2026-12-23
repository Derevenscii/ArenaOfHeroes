using ArenaOfHeroes.Abilities;

namespace ArenaOfHeroes.Models;

public class Mage : Hero
{
    public override string ClassName => "Маг";
    public override string Description => "Большой запас маны и сокрушительная магия. Способность: Огненный шар.";

    public Mage(string name)
        : base(name, maxHealth: 95, maxMana: 100, attackPower: 15, new FireballAbility())
    {
    }
}
