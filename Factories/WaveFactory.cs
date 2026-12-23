using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Factories;

public static class WaveFactory
{
    public static List<Monster> CreateArenaWaves()
    {
        return new List<Monster>
        {
            new Goblin(),
            new Orc(),
            new DarkMage(),
            new Orc(),
            new Dragon()
        };
    }
}
