using ArenaOfHeroes.Items;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.UI;

public class ConsoleUI
{
    public int ShowMainMenu()
    {
        Console.Clear();
        Console.WriteLine("=== АРЕНА ГЕРОЕВ ===");
        Console.WriteLine("1. Новая игра");
        Console.WriteLine("2. Рекорды");
        Console.WriteLine("3. Выход");
        return ReadInt("Выберите пункт: ", 1, 3);
    }

    public string AskHeroName()
    {
        Console.Clear();
        Console.Write("Введите имя героя: ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? "Герой" : input.Trim();
    }

    public int AskHeroClass()
    {
        Console.WriteLine("\nВыберите класс героя:");
        Console.WriteLine("1. Воин (HP: 140, MP: 40, Атака: 18 — Мощный удар)");
        Console.WriteLine("2. Маг  (HP: 95, MP: 100, Атака: 15 — Огненный шар)");
        Console.WriteLine("3. Плут (HP: 110, MP: 65, Атака: 22 — Отравленный клинок)");
        return ReadInt("Ваш выбор: ", 1, 3);
    }

    public void ShowWaveIntro(int current, int total, Monster monster)
    {
        Console.Clear();
        Console.WriteLine($"--- ВОЛНА {current} ИЗ {total} ---");
        Console.WriteLine($"Противник: {monster.Name}");
        Console.WriteLine($"Описание: {monster.Description}");
        WaitForKey();
    }

    public void RenderBattleState(Character player, Character enemy, IReadOnlyList<string> log)
    {
        Console.Clear();
        Console.WriteLine("==========================================");
        Console.WriteLine($"ГЕРОЙ: {player}");
        Console.WriteLine($"ВРАГ:  {enemy}");
        Console.WriteLine("==========================================");
        Console.WriteLine("Журнал боя:");
        foreach (var entry in log.TakeLast(6))
        {
            Console.WriteLine($" • {entry}");
        }
        Console.WriteLine("==========================================");
    }

    public int ChooseBattleAction(Hero hero)
    {
        var ab = hero.SpecialAbility;
        string cdText = ab.IsReady ? "Готово" : $"Перезарядка: {ab.CurrentCooldown} ход.";
        Console.WriteLine("Ваш ход:");
        Console.WriteLine("1. Обычная атака");
        Console.WriteLine($"2. Спецспособность: {ab.Name} ({ab.ManaCost} MP | {cdText})");
        Console.WriteLine($"3. Использовать предмет ({hero.Inventory.Count}/{hero.Inventory.Capacity})");
        Console.WriteLine("4. Защита (+10 MP, снижение входящего урона на 50%)");
        return ReadInt("Действие: ", 1, 4);
    }

    public int ChooseInventoryItem(Inventory inventory)
    {
        Console.WriteLine("\nИнвентарь:");
        for (int i = 0; i < inventory.Count; i++)
        {
            var item = inventory.Items[i];
            Console.WriteLine($"{i + 1}. {item.Name} — {item.Description}");
        }
        Console.WriteLine("0. Отмена");
        return ReadInt("Выберите предмет: ", 0, inventory.Count) - 1;
    }

    public void ShowBattleVictory(int exp, bool leveledUp, int newLevel)
    {
        Console.WriteLine($"\nПобеда! Получено опыта: +{exp}.");
        if (leveledUp)
            Console.WriteLine($"ПОВЫШЕНИЕ УРОВНЯ! Теперь ваш уровень: {newLevel}!");
        WaitForKey();
    }

    public int ChoosePostBattleReward()
    {
        Console.Clear();
        Console.WriteLine("Выберите награду за победу:");
        Console.WriteLine("1. Тренировка выносливости (+25 к макс. HP)");
        Console.WriteLine("2. Заточка оружия (+6 к силе атаки)");
        Console.WriteLine("3. Зелье здоровья в инвентарь");
        Console.WriteLine("4. Огненная бомба в инвентарь");
        return ReadInt("Ваш выбор: ", 1, 4);
    }

    public bool AskUseItemBetweenBattles(Hero hero)
    {
        Console.WriteLine($"\nСостояние героя: {hero}");
        Console.WriteLine("Хотите использовать предмет из инвентаря перед следующим боем?");
        Console.WriteLine("1. Да");
        Console.WriteLine("2. Нет, идти дальше");
        return ReadInt("Выбор: ", 1, 2) == 1;
    }

    public void ShowHighScores(IReadOnlyList<string> scores)
    {
        Console.Clear();
        Console.WriteLine("=== ТАБЛИЦА РЕКОРДОВ ===");
        if (scores.Count == 0)
        {
            Console.WriteLine("Рекордов пока нет.");
        }
        else
        {
            foreach (var line in scores)
                Console.WriteLine(line);
        }
        WaitForKey();
    }

    public void ShowGameOver(Hero hero, int wave, bool victory)
    {
        Console.Clear();
        Console.WriteLine(victory
            ? "=== ПОЗДРАВЛЯЕМ! ВЫ ЧЕМПИОН АРЕНЫ! ==="
            : "=== ПОРАЖЕНИЕ! ВАШ ГЕРОЙ ПАЛ НА АРЕНЕ ===");
        Console.WriteLine($"Итог: {hero}");
        Console.WriteLine($"Пройдено волн: {wave}");
        Console.WriteLine("Результат сохранён в highscores.txt.");
        WaitForKey();
    }

    public void ShowMessage(string message) => Console.WriteLine(message);

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Ошибка ввода. Введите число от {min} до {max}.");
        }
    }

    private static void WaitForKey()
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey(true);
    }
}
