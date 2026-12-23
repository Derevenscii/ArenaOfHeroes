using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Services;

public class HighScoreService
{
    private readonly string _filePath;

    public HighScoreService(string filePath)
    {
        _filePath = filePath;
    }

    public void SaveScore(Hero hero, int waveReached)
    {
        try
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | Имя: {hero.Name} | Класс: {hero.ClassName} | Уровень: {hero.Level} | Волна: {waveReached}";
            File.AppendAllLines(_filePath, new[] { line });
        }
        catch (Exception)
        {
        }
    }

    public List<string> LoadScores()
    {
        try
        {
            if (!File.Exists(_filePath)) return new List<string>();
            return File.ReadAllLines(_filePath).ToList();
        }
        catch (Exception)
        {
            return new List<string>();
        }
    }
}
