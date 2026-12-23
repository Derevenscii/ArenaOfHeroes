using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Abilities;

public class FireballAbility : IAbility
{
    public string Name => "Огненный шар";
    public string Description => "Наносит 250% магического урона";
    public int ManaCost => 25;
    public int Cooldown => 2;
    public int CurrentCooldown { get; private set; }
    public bool IsReady => CurrentCooldown == 0;

    public bool Execute(Hero user, Character target, ICombatContext ctx)
    {
        if (!IsReady || !user.TrySpendMana(ManaCost)) return false;

        int dmg = (int)(user.AttackPower * 2.5);
        ctx.Log($"{user.Name} запускает «{Name}» и сжигает врага на {dmg} урона!");
        target.TakeDamage(dmg);
        CurrentCooldown = Cooldown;
        return true;
    }

    public void TickCooldown()
    {
        if (CurrentCooldown > 0) CurrentCooldown--;
    }
}
