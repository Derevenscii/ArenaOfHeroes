using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Abilities;

public interface IAbility
{
    string Name { get; }
    string Description { get; }
    int ManaCost { get; }
    int Cooldown { get; }
    int CurrentCooldown { get; }
    bool IsReady { get; }
    bool Execute(Hero user, Character target, ICombatContext ctx);
    void TickCooldown();
}
