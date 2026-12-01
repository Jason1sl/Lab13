using Lab5.Characters.Interfaces;

namespace Lab5.Characters.Abilities;

public class FireballAbility : IAbility
{
    public string Id { get; }
    public string Name { get; }
    public string AbilityType => "Fireball";
    public int Value { get; }

    public FireballAbility(string name = "Fireball", int multiplier = 2, string? id = null)
    {
        Id = id ?? Guid.NewGuid().ToString("N")[..5];
        Name = name;
        Value = multiplier;
    }

    public void Execute(Character user, Character target, IDisplayer displayer)
    {
        int damage = user.TotalStats.AttackPower * Value;
        displayer.Display($"{user.Name} casts {Name} on {target.Name}!");
        int actualDamage = target.TakeDamage(damage, true);
        displayer.Display($"{target.Name} took {actualDamage} magic damage. HP: {target.CurrentHealth}/{target.TotalStats.Health}");
    }
}
