using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Items;

public class ManaPotion : IUsable
{
    private readonly int _manaAmount;
    public string Name => "Зелье маны";
    public string Description => $"Восстанавливает {_manaAmount} MP/энергии";
    public bool IsOffensive => false;

    public ManaPotion(int manaAmount = 30) => _manaAmount = manaAmount;

    public void Use(Character target, ICombatContext? ctx = null)
    {
        if (target is Hero hero)
        {
            hero.RestoreMana(_manaAmount);
            ctx?.Log($"{hero.Name} использует {Name} и восстанавливает {_manaAmount} маны!");
        }
    }
}
