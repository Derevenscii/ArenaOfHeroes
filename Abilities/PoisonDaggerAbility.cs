using ArenaOfHeroes.Combat;
using ArenaOfHeroes.Models;

namespace ArenaOfHeroes.Abilities;

public class PoisonDaggerAbility : IAbility
{
    public string Name => "Отравленный клинок";
    public string Description => "Наносит 180% урона и накладывает яд на 2 хода";
    public int ManaCost => 20;
    public int Cooldown => 3;
    public int CurrentCooldown { get; private set; }
    public bool IsReady => CurrentCooldown == 0;

    public bool Execute(Hero user, Character target, ICombatContext ctx)
    {
        if (!IsReady || !user.TrySpendMana(ManaCost)) return false;

        int dmg = (int)(user.AttackPower * 1.8);
        ctx.Log($"{user.Name} применяет «{Name}»: {dmg} урона + отравление!");
        target.TakeDamage(dmg);
        target.ApplyPoison(8, 2);
        CurrentCooldown = Cooldown;
        return true;
    }

    public void TickCooldown()
    {
        if (CurrentCooldown > 0) CurrentCooldown--;
    }
}
