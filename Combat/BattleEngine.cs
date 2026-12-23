using ArenaOfHeroes.Models;
using ArenaOfHeroes.UI;

namespace ArenaOfHeroes.Combat;

public class BattleEngine : ICombatContext
{
    private readonly ConsoleUI _ui;
    private readonly List<string> _combatLog = new();

    public Character Player { get; }
    public Character Enemy { get; }

    public BattleEngine(Character player, Character enemy, ConsoleUI ui)
    {
        Player = player;
        Enemy = enemy;
        _ui = ui;
    }

    public void Log(string message) => _combatLog.Add(message);

    public int RequestPlayerAction(Hero hero) => _ui.ChooseBattleAction(hero);

    public int RequestItemIndex(Hero hero) => _ui.ChooseInventoryItem(hero.Inventory);

    public bool RunBattle()
    {
        _combatLog.Clear();
        Log($"Начинается бой: {Player.Name} против {Enemy.Name}!");

        while (Player.IsAlive && Enemy.IsAlive)
        {
            _ui.RenderBattleState(Player, Enemy, _combatLog);
            Player.TakeTurn(this);
            Player.OnTurnEnd();

            if (!Enemy.IsAlive) break;

            Enemy.TakeTurn(this);
            Enemy.OnTurnEnd();
        }

        _ui.RenderBattleState(Player, Enemy, _combatLog);
        return Player.IsAlive;
    }
}
