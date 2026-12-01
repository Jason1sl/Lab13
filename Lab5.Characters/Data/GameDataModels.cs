namespace Lab5.Characters.Data;

public record CharacterData(
    string Id,
    string Name,
    int MaxHealth,
    int CurrentHealth,
    int Armor,
    int AttackPower);

public record ItemData(
    string Id,
    string Name,
    int HealthBonus,
    int ArmorBonus,
    int AttackBonus,
    string? GrantedAbilityId);

public record AbilityData(
    string Id,
    string Name,
    string AbilityType,
    int Value);

public record CharacterItemLink(
    string CharacterId,
    string ItemId);

public record CharacterAbilityLink(
    string CharacterId,
    string AbilityId);

public record GameStateData(
    int TurnNumber,
    List<CharacterData> Characters,
    List<ItemData> Items,
    List<AbilityData> Abilities,
    List<CharacterItemLink> CharacterItems,
    List<CharacterAbilityLink> CharacterAbilities);
