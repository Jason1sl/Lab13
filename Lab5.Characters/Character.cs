using Lab5.Characters.Models;

namespace Lab5.Characters;

public class Character
{
    private readonly List<EquipmentItem> _items = new();
    private readonly Stats _baseStats;
    private int _currentHealth;
    private bool _isDefending;

    public string Id { get; }
    public string Name { get; }
    public Stats BaseStats => _baseStats;
    public int CurrentHealth => _currentHealth;
    public bool IsAlive => _currentHealth > 0;
    public IReadOnlyList<EquipmentItem> EquippedItems => _items.AsReadOnly();

    public Stats TotalStats
    {
        get
        {
            Stats result = _baseStats;
            foreach (EquipmentItem item in _items)
            {
                result += item.BonusStats;
            }
            return result;
        }
    }

    public Character(string name, Stats baseStats, string? id = null, int? currentHealth = null)
    {
        Id = id ?? Guid.NewGuid().ToString("N")[..5];
        Name = name;
        _baseStats = baseStats;
        _currentHealth = currentHealth ?? baseStats.Health;
    }

    public void Equip(EquipmentItem item, bool adjustHealth = true)
    {
        if (item == null || _items.Contains(item))
        {
            return;
        }

        _items.Add(item);
        if (adjustHealth)
        {
            _currentHealth += item.BonusStats.Health;
        }
    }

    public void SetDefending(bool state)
    {
        _isDefending = state;
    }

    public int Heal(int amount)
    {
        int maxHealth = TotalStats.Health;
        int previous = _currentHealth;
        _currentHealth = Math.Min(maxHealth, _currentHealth + Math.Max(0, amount));
        return _currentHealth - previous;
    }

    public int TakeDamage(int rawDamage, bool ignoreArmor = false)
    {
        int armor = ignoreArmor ? 0 : TotalStats.Armor;
        if (_isDefending)
        {
            armor *= 2;
            _isDefending = false;
        }

        int finalDamage = Math.Max(1, rawDamage - armor);
        _currentHealth = Math.Max(0, _currentHealth - finalDamage);
        return finalDamage;
    }
}
