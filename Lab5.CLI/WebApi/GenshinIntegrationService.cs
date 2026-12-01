using Lab5.Characters;
using Lab5.Characters.Interfaces;
using Lab5.Characters.Models;
using Lab5.Text;

namespace Lab5.CLI.WebApi;

public class GenshinIntegrationService
{
    private readonly IGenshinApiClient _apiClient;
    private readonly Random _random;

    public GenshinIntegrationService(IGenshinApiClient apiClient, Random? random = null)
    {
        _apiClient = apiClient;
        _random = random ?? new Random();
    }

    public async Task<(Character Character, GenshinCharacterResponse Raw)> ImportCharacterAsync(Game game, string apiId)
    {
        GenshinCharacterResponse data = await _apiClient.GetCharacterAsync(apiId)
            ?? throw new InvalidOperationException($"Character '{apiId}' not found in API.");

        int rarity = Math.Clamp(data.Rarity, 4, 5);
        int hp = rarity == 5 ? _random.Next(120, 161) : _random.Next(90, 121);
        int armor = rarity == 5 ? _random.Next(10, 19) : _random.Next(5, 12);
        int atk = rarity == 5 ? _random.Next(20, 31) : _random.Next(12, 21);

        Character character = game.CreateCharacter(data.Name, hp, armor, atk);

        foreach (GenshinSkillTalent skill in data.SkillTalents.Take(3))
        {
            if (string.IsNullOrWhiteSpace(skill.Name))
            {
                continue;
            }

            bool isHeal = skill.Description.Contains("heal", StringComparison.OrdinalIgnoreCase)
                || skill.Description.Contains("restore", StringComparison.OrdinalIgnoreCase)
                || skill.Description.Contains("regenerat", StringComparison.OrdinalIgnoreCase);

            IAbility ability = isHeal
                ? game.CreateAbility("heal", skill.Name, rarity == 5 ? 30 : 20)
                : game.CreateAbility("fireball", skill.Name, rarity == 5 ? 3 : 2);

            game.AssignAbility(character, ability);
        }

        return (character, data);
    }

    public async Task<EquipmentItem> ImportWeaponAsync(Game game, string apiId)
    {
        GenshinWeaponResponse data = await _apiClient.GetWeaponAsync(apiId)
            ?? throw new InvalidOperationException($"Weapon '{apiId}' not found in API.");

        int bonusAtk = Math.Max(5, data.BaseAttack / 2);
        int bonusArmor = data.Rarity >= 5 ? 5 : 2;
        int bonusHp = data.Rarity >= 5 ? 25 : 10;

        return game.CreateItem(data.Name, bonusHp, bonusArmor, bonusAtk);
    }

    public string RenderCharacterSheet(Game game, Character character, GenshinCharacterResponse? meta = null)
    {
        TextFactory doc = new($"Character Profile: {character.Name}");

        if (meta != null)
        {
            doc.AddHeading("Lore & Origin", 0);
            if (!string.IsNullOrWhiteSpace(meta.Title))
            {
                doc.AddParagraph($"Title: {meta.Title}");
            }
            doc.AddParagraph($"Rarity: {meta.Rarity}-Star | Vision: {meta.Vision} | Weapon Type: {meta.Weapon}");
            if (!string.IsNullOrWhiteSpace(meta.Description))
            {
                doc.AddParagraph(meta.Description);
            }
            doc.Up();
        }

        doc.AddHeading("Combat Characteristics", 0);
        doc.AddParagraph($"ID: {character.Id}");
        doc.AddParagraph($"Health: {character.CurrentHealth} / {character.TotalStats.Health}");
        doc.AddParagraph($"Armor: {character.TotalStats.Armor}");
        doc.AddParagraph($"Attack Power: {character.TotalStats.AttackPower}");
        doc.Up();

        doc.AddHeading("Equipped Items", 0);
        if (character.EquippedItems.Count == 0)
        {
            doc.AddParagraph("No equipment.");
        }
        else
        {
            foreach (EquipmentItem item in character.EquippedItems)
            {
                doc.AddParagraph($"{item.Name} (+{item.BonusStats.Health} HP, +{item.BonusStats.Armor} ARM, +{item.BonusStats.AttackPower} ATK)");
            }
        }
        doc.Up();

        doc.AddHeading("Abilities", 0);
        IReadOnlyList<IAbility> abilities = game.GetCharacterAbilities(character);
        if (abilities.Count == 0)
        {
            doc.AddParagraph("No abilities unlocked.");
        }
        else
        {
            foreach (IAbility ability in abilities)
            {
                string skillDesc = meta?.SkillTalents
                    .FirstOrDefault(s => s.Name.Equals(ability.Name, StringComparison.OrdinalIgnoreCase))?.Description ?? string.Empty;

                if (string.IsNullOrWhiteSpace(skillDesc))
                {
                    doc.AddParagraph($"[{ability.AbilityType}] {ability.Name} (Power: {ability.Value})");
                }
                else
                {
                    doc.AddHeading($"{ability.Name} ({ability.AbilityType}, Power: {ability.Value})", 1);
                    doc.AddParagraph(skillDesc);
                    doc.Up();
                }
            }
        }

        return doc.RenderView(true, false);
    }
}
