using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Items;

public interface IUsable
{
    string Name { get; }
    string Description { get; }
    bool IsOffensive { get; }
    void Use(Character target, ICombatContext? ctx = null);
}
