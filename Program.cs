using ArenaOfHeroes.Services;
using ArenaOfHeroes.UI;

namespace ArenaOfHeroes;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var ui = new ConsoleUI();
        var highScoreService = new HighScoreService("highscores.txt");
        var game = new Game(ui, highScoreService);
        game.Run();
    }
}
