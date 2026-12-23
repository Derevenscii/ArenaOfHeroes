using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Factories;
using ArenaOfHeroes.Items;
using ArenaOfHeroes.Models;
using ArenaOfHeroes.UI;

namespace ArenaOfHeroes.Services;

public class Game
{
    private readonly ConsoleUI _ui;
    private readonly HighScoreService _highScoreService;

    public Game(ConsoleUI ui, HighScoreService highScoreService)
    {
        _ui = ui;
        _highScoreService = highScoreService;
    }

    public void Run()
    {
        bool isRunning = true;
        while (isRunning)
        {
            int menuChoice = _ui.ShowMainMenu();
            switch (menuChoice)
            {
                case 1:
                    StartNewGame();
                    break;
                case 2:
                    _ui.ShowHighScores(_highScoreService.LoadScores());
                    break;
                case 3:
                    isRunning = false;
                    break;
            }
        }
    }

    private void StartNewGame()
    {
        string name = _ui.AskHeroName();
        int classChoice = _ui.AskHeroClass();
        Hero hero = HeroFactory.CreateHero(classChoice, name);
        List<Monster> waves = WaveFactory.CreateArenaWaves();

        int waveNumber = 0;
        foreach (var monster in waves)
        {
            waveNumber++;
            _ui.ShowWaveIntro(waveNumber, waves.Count, monster);

            var engine = new BattleEngine(hero, monster, _ui);
            bool won = engine.RunBattle();

            if (!won)
            {
                _ui.ShowGameOver(hero, waveNumber, victory: false);
                _highScoreService.SaveScore(hero, waveNumber);
                return;
            }

            bool leveledUp = hero.GainExperience(monster.ExperienceReward);
            _ui.ShowBattleVictory(monster.ExperienceReward, leveledUp, hero.Level);

            if (waveNumber < waves.Count)
            {
                HandleBetweenWaves(hero);
            }
        }

        _ui.ShowGameOver(hero, waveNumber, victory: true);
        _highScoreService.SaveScore(hero, waveNumber);
    }

    private void HandleBetweenWaves(Hero hero)
    {
        int rewardChoice = _ui.ChoosePostBattleReward();
        switch (rewardChoice)
        {
            case 1:
                hero.IncreaseStats(25, 0, 0);
                _ui.ShowMessage("Максимальное здоровье увеличено на +25!");
                break;
            case 2:
                hero.IncreaseStats(0, 0, 6);
                _ui.ShowMessage("Сила атаки увеличена на +6!");
                break;
            case 3:
                if (!hero.Inventory.TryAdd(new HealingPotion()))
                    _ui.ShowMessage("Инвентарь переполнен!");
                else
                    _ui.ShowMessage("Получено Зелье здоровья.");
                break;
            case 4:
                if (!hero.Inventory.TryAdd(new FireBomb()))
                    _ui.ShowMessage("Инвентарь переполнен!");
                else
                    _ui.ShowMessage("Получена Огненная бомба.");
                break;
        }

        while (hero.Inventory.Count > 0 && _ui.AskUseItemBetweenBattles(hero))
        {
            int idx = _ui.ChooseInventoryItem(hero.Inventory);
            var item = hero.Inventory.TakeAt(idx);
            if (item == null) continue;

            if (item.IsOffensive)
            {
                _ui.ShowMessage("Бомбу можно бросить только в бою! Предмет возвращён в сумку.");
                hero.Inventory.TryAdd(item);
            }
            else
            {
                item.Use(hero);
                _ui.ShowMessage($"Использовано: {item.Name}. Текущее HP: {hero.Health}/{hero.MaxHealth}, MP: {hero.Mana}/{hero.MaxMana}");
            }
        }
    }
}
