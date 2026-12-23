using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Items;

public class FireBomb : IUsable
{
    private readonly int _damage;
    public string Name => "Огненная бомба";
    public string Description => $"Наносит врагу {_damage} ед. урона";
    public bool IsOffensive => true;

    public FireBomb(int damage = 35) => _damage = damage;

    public void Use(Character target, ICombatContext? ctx = null)
    {
        ctx?.Log($"В {target.Name} летит {Name} и взрывается на {_damage} урона!");
        target.TakeDamage(_damage);
    }
}
