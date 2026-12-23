using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Combat;

public interface ICombatContext
{
    Character Player { get; }
    Character Enemy { get; }
    void Log(string message);
    int RequestPlayerAction(Hero hero);
    int RequestItemIndex(Hero hero);
}
