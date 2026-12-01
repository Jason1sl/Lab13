using Lab5.Characters.Interfaces;

namespace Lab5.Characters.Abilities;

public class HealAbility : IAbility
{
    public string Id { get; }
    public string Name { get; }
    public string AbilityType => "Heal";
    public int Value { get; }

    public HealAbility(int amount, string name = "Heal", string? id = null)
    {
        Id = id ?? Guid.NewGuid().ToString("N")[..5];
        Name = name;
        Value = amount;
    }

    public void Execute(Character user, Character target, IDisplayer displayer)
    {
        displayer.Display($"{user.Name} uses {Name} on {target.Name}!");
        int restored = target.Heal(Value);
        displayer.Display($"{target.Name} healed for {restored}. HP: {target.CurrentHealth}/{target.TotalStats.Health}");
    }
}
