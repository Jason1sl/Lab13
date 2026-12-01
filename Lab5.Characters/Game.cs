using Lab5.Characters.Abilities;
using Lab5.Characters.Data;
using Lab5.Characters.Dtos;
using Lab5.Characters.Interfaces;
using Lab5.Characters.Models;

namespace Lab5.Characters;

public class Game
{
    private readonly List<Character> _characters = new();
    private readonly List<EquipmentItem> _items = new();
    private readonly List<IAbility> _abilities = new();
    private readonly Dictionary<Character, List<IAbility>> _characterAbilities = new();
    private IDisplayer _displayer;
    private int _turnNumber = 1;

    public IReadOnlyList<Character> Characters => _characters.AsReadOnly();
    public IReadOnlyList<EquipmentItem> Items => _items.AsReadOnly();
    public IReadOnlyList<IAbility> Abilities => _abilities.AsReadOnly();

    public Game(IDisplayer displayer)
    {
        _displayer = displayer;
    }

    public void SetDisplayer(IDisplayer displayer)
    {
        _displayer = displayer;
    }

    public Character CreateCharacter(string name, int health, int armor, int attackPower)
    {
        Character character = new(name, new Stats(health, armor, attackPower));
        _characters.Add(character);
        _characterAbilities[character] = new List<IAbility>();
        _displayer.Display("New character was created:");
        _displayer.Display(new CharacterDto(character, _characterAbilities[character]));
        return character;
    }

    public EquipmentItem CreateItem(string name, int health, int armor, int attackPower, IAbility? grantedAbility = null)
    {
        EquipmentItem item = new(name, new Stats(health, armor, attackPower), grantedAbility);
        _items.Add(item);
        _displayer.Display($"Item [{item.Id}] '{item.Name}' created.");
        return item;
    }

    public IAbility CreateAbility(string type, string name, int value)
    {
        IAbility ability = type.Equals("heal", StringComparison.OrdinalIgnoreCase)
            ? new HealAbility(value, name)
            : new FireballAbility(name, value);

        _abilities.Add(ability);
        _displayer.Display($"Ability [{ability.Id}] '{ability.Name}' ({ability.AbilityType}) created.");
        return ability;
    }

    public Character? FindCharacter(string key)
    {
        return _characters.FirstOrDefault(c =>
            c.Id.Equals(key, StringComparison.OrdinalIgnoreCase) ||
            c.Name.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public EquipmentItem? FindItem(string key)
    {
        return _items.FirstOrDefault(i =>
            i.Id.Equals(key, StringComparison.OrdinalIgnoreCase) ||
            i.Name.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public IAbility? FindAbility(string key)
    {
        return _abilities.FirstOrDefault(a =>
            a.Id.Equals(key, StringComparison.OrdinalIgnoreCase) ||
            a.Name.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void AssignItem(Character character, EquipmentItem item)
    {
        character.Equip(item);
        _displayer.Display($"[Turn {_turnNumber}] {character.Name} equipped '{item.Name}'.");

        if (item.GrantedAbility != null)
        {
            AssignAbility(character, item.GrantedAbility);
        }
    }

    public void AssignAbility(Character character, IAbility ability)
    {
        if (!_characterAbilities.TryGetValue(character, out List<IAbility>? list))
        {
            list = new List<IAbility>();
            _characterAbilities[character] = list;
        }

        if (!list.Contains(ability))
        {
            list.Add(ability);
            _displayer.Display($"[Turn {_turnNumber}] {character.Name} learned '{ability.Name}'.");
        }
    }

    public void PerformAttack(Character attacker, Character target)
    {
        if (!CanAct(attacker, target))
        {
            return;
        }

        attacker.SetDefending(false);
        int damage = attacker.TotalStats.AttackPower;
        _displayer.Display($"[Turn {_turnNumber}] {attacker.Name} attacks {target.Name} for {damage} raw damage.");
        int actual = target.TakeDamage(damage);
        _displayer.Display($"[Turn {_turnNumber}] {target.Name} took {actual} damage. HP: {target.CurrentHealth}/{target.TotalStats.Health}");
        _turnNumber++;
    }

    public void PerformDefend(Character character)
    {
        if (!character.IsAlive)
        {
            _displayer.Display($"{character.Name} is defeated.");
            return;
        }

        character.SetDefending(true);
        _displayer.Display($"[Turn {_turnNumber}] {character.Name} prepares to defend.");
        _turnNumber++;
    }

    public void PerformAbility(Character user, IAbility ability, Character target)
    {
        if (!CanAct(user, target))
        {
            return;
        }

        if (!_characterAbilities.TryGetValue(user, out List<IAbility>? list) || !list.Contains(ability))
        {
            _displayer.Display($"{user.Name} does not have ability '{ability.Name}'.");
            return;
        }

        user.SetDefending(false);
        _displayer.Display($"[Turn {_turnNumber}] {user.Name} activates {ability.Name}:");
        ability.Execute(user, target, _displayer);
        _turnNumber++;
    }

    public void DisplayCharacterDetails(Character character)
    {
        List<IAbility> list = _characterAbilities.TryGetValue(character, out List<IAbility>? found)
            ? found
            : new List<IAbility>();
        _displayer.Display(new CharacterDto(character, list));
    }

    public IReadOnlyList<IAbility> GetCharacterAbilities(Character character)
    {
        return _characterAbilities.TryGetValue(character, out List<IAbility>? list)
            ? list.AsReadOnly()
            : Array.Empty<IAbility>();
    }

    public GameStateData ExportState()
    {
        List<CharacterData> chars = _characters.Select(c =>
            new CharacterData(c.Id, c.Name, c.BaseStats.Health, c.CurrentHealth, c.BaseStats.Armor, c.BaseStats.AttackPower)).ToList();

        List<ItemData> items = _items.Select(i =>
            new ItemData(i.Id, i.Name, i.BonusStats.Health, i.BonusStats.Armor, i.BonusStats.AttackPower, i.GrantedAbility?.Id)).ToList();

        List<AbilityData> abilities = _abilities.Select(a =>
            new AbilityData(a.Id, a.Name, a.AbilityType, a.Value)).ToList();

        List<CharacterItemLink> charItems = new();
        foreach (Character c in _characters)
        {
            foreach (EquipmentItem item in c.EquippedItems)
            {
                charItems.Add(new CharacterItemLink(c.Id, item.Id));
            }
        }

        List<CharacterAbilityLink> charAbilities = new();
        foreach ((Character c, List<IAbility> list) in _characterAbilities)
        {
            foreach (IAbility ability in list)
            {
                charAbilities.Add(new CharacterAbilityLink(c.Id, ability.Id));
            }
        }

        return new GameStateData(_turnNumber, chars, items, abilities, charItems, charAbilities);
    }

    public void ImportState(GameStateData state)
    {
        _characters.Clear();
        _items.Clear();
        _abilities.Clear();
        _characterAbilities.Clear();
        _turnNumber = state.TurnNumber;

        foreach (AbilityData a in state.Abilities)
        {
            IAbility ability = a.AbilityType.Equals("Heal", StringComparison.OrdinalIgnoreCase)
                ? new HealAbility(a.Value, a.Name, a.Id)
                : new FireballAbility(a.Name, a.Value, a.Id);
            _abilities.Add(ability);
        }

        foreach (ItemData i in state.Items)
        {
            IAbility? granted = i.GrantedAbilityId != null ? FindAbility(i.GrantedAbilityId) : null;
            EquipmentItem item = new(i.Name, new Stats(i.HealthBonus, i.ArmorBonus, i.AttackBonus), granted, i.Id);
            _items.Add(item);
        }

        foreach (CharacterData c in state.Characters)
        {
            Character character = new(c.Name, new Stats(c.MaxHealth, c.Armor, c.AttackPower), c.Id, c.CurrentHealth);
            _characters.Add(character);
            _characterAbilities[character] = new List<IAbility>();
        }

        foreach (CharacterItemLink link in state.CharacterItems)
        {
            Character? c = FindCharacter(link.CharacterId);
            EquipmentItem? item = FindItem(link.ItemId);
            if (c != null && item != null)
            {
                c.Equip(item, adjustHealth: false);
            }
        }

        foreach (CharacterAbilityLink link in state.CharacterAbilities)
        {
            Character? c = FindCharacter(link.CharacterId);
            IAbility? ability = FindAbility(link.AbilityId);
            if (c != null && ability != null && !_characterAbilities[c].Contains(ability))
            {
                _characterAbilities[c].Add(ability);
            }
        }
    }

    private bool CanAct(Character actor, Character target)
    {
        if (!actor.IsAlive)
        {
            _displayer.Display($"{actor.Name} is defeated and cannot act.");
            return false;
        }

        if (!target.IsAlive)
        {
            _displayer.Display($"{target.Name} is already defeated.");
            return false;
        }

        return true;
    }
}
