using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Items;

public class HealingPotion : IUsable
{
    private readonly int _healAmount;
    public string Name => "Зелье здоровья";
    public string Description => $"Восстанавливает {_healAmount} HP";
    public bool IsOffensive => false;

    public HealingPotion(int healAmount = 40) => _healAmount = healAmount;

    public void Use(Character target, ICombatContext? ctx = null)
    {
        target.Heal(_healAmount);
        ctx?.Log($"{target.Name} выпивает {Name} и восстанавливает {_healAmount} HP!");
    }
}
