using Lab5.Characters.Interfaces;

namespace Lab5.Characters.Models;

public class EquipmentItem
{
    public string Id { get; }
    public string Name { get; }
    public Stats BonusStats { get; }
    public IAbility? GrantedAbility { get; }

    public EquipmentItem(string name, Stats bonusStats, IAbility? grantedAbility = null, string? id = null)
    {
        Id = id ?? Guid.NewGuid().ToString("N")[..5];
        Name = name;
        BonusStats = bonusStats;
        GrantedAbility = grantedAbility;
    }
}
