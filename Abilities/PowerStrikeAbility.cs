using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Abilities;

public class PowerStrikeAbility : IAbility
{
    public string Name => "Мощный удар";
    public string Description => "Наносит 200% физического урона";
    public int ManaCost => 15;
    public int Cooldown => 2;
    public int CurrentCooldown { get; private set; }
    public bool IsReady => CurrentCooldown == 0;

    public bool Execute(Hero user, Character target, ICombatContext ctx)
    {
        if (!IsReady || !user.TrySpendMana(ManaCost)) return false;

        int dmg = user.AttackPower * 2;
        ctx.Log($"{user.Name} использует «{Name}» и наносит {dmg} урона!");
        target.TakeDamage(dmg);
        CurrentCooldown = Cooldown;
        return true;
    }

    public void TickCooldown()
    {
        if (CurrentCooldown > 0) CurrentCooldown--;
    }
}
