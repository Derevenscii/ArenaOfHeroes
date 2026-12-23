using ArenaOfHeroes.Abilities;

namespace ArenaOfHeroes.Models;

public class Rogue : Hero
{
    public override string ClassName => "Плут";
    public override string Description => "Высокий базовый урон и смертельный яд. Способность: Отравленный клинок.";

    public Rogue(string name)
        : base(name, maxHealth: 110, maxMana: 65, attackPower: 22, new PoisonDaggerAbility())
    {
    }
}
