using ArenaOfHeroes.Abilities;

namespace ArenaOfHeroes.Models;

public class Warrior : Hero
{
    public override string ClassName => "Воин";
    public override string Description => "Высокое здоровье и крепкая броня. Способность: Мощный удар.";

    public Warrior(string name)
        : base(name, maxHealth: 140, maxMana: 40, attackPower: 18, new PowerStrikeAbility())
    {
    }
}
