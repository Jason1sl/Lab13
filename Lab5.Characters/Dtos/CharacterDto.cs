using System.Text;
using Lab5.Characters.Interfaces;

namespace Lab5.Characters.Dtos;

public class CharacterDto : IDisplayable
{
    public string Id { get; }
    public string Name { get; }
    public int CurrentHealth { get; }
    public int MaxHealth { get; }
    public int Armor { get; }
    public int AttackPower { get; }
    public List<(string Id, string Name)> ItemNames { get; }
    public List<(string Id, string Name)> AbilityNames { get; }

    public CharacterDto(Character character, IEnumerable<IAbility> abilities)
    {
        Id = character.Id;
        Name = character.Name;
        CurrentHealth = character.CurrentHealth;
        MaxHealth = character.TotalStats.Health;
        Armor = character.TotalStats.Armor;
        AttackPower = character.TotalStats.AttackPower;
        ItemNames = character.EquippedItems.Select(i => (i.Id, i.Name)).ToList();
        AbilityNames = abilities.Select(a => (a.Id, a.Name)).ToList();
    }

    public string Render()
    {
        if (CurrentHealth <= 0)
        {
            return $"Character [{Id}] {Name} is defeated.";
        }

        StringBuilder sb = new();
        sb.AppendLine($"Character [{Id}] {Name} | HP: {CurrentHealth}/{MaxHealth} | ARM: {Armor} | ATK: {AttackPower}");
        sb.AppendLine("  Equipped items:");
        if (ItemNames.Count == 0)
        {
            sb.AppendLine("    (none)");
        }
        else
        {
            foreach ((string id, string name) in ItemNames)
            {
                sb.AppendLine($"    - [{id}] {name}");
            }
        }

        sb.AppendLine("  Available abilities:");
        if (AbilityNames.Count == 0)
        {
            sb.AppendLine("    (none)");
        }
        else
        {
            foreach ((string id, string name) in AbilityNames)
            {
                sb.AppendLine($"    - [{id}] {name}");
            }
        }

        return sb.ToString().TrimEnd();
    }
}
