using ArenaOfHeroes.Items;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Factories;

public static class HeroFactory
{
    public static Hero CreateHero(int classChoice, string name)
    {
        Hero hero = classChoice switch
        {
            1 => new Warrior(name),
            2 => new Mage(name),
            3 => new Rogue(name),
            _ => new Warrior(name)
        };

        hero.Inventory.TryAdd(new HealingPotion());
        hero.Inventory.TryAdd(new ManaPotion());
        hero.Inventory.TryAdd(new FireBomb());
        return hero;
    }
}
