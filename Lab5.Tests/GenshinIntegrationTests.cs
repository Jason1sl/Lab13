using Lab5.Characters;
using Lab5.Characters.Interfaces;
using Lab5.Characters.Models;
using Lab5.CLI.WebApi;
using Moq;
using Xunit;

namespace Lab5.Tests;

public class GenshinTestFixture
{
    public Mock<IDisplayer> DisplayerMock { get; } = new();
    public Mock<IGenshinApiClient> ApiMock { get; } = new();

    public GenshinTestFixture()
    {
        ApiMock.Setup(a => a.GetCharacterAsync("diluc")).ReturnsAsync(new GenshinCharacterResponse
        {
            Name = "Diluc",
            Title = "The Dark Side of Dawn",
            Vision = "Pyro",
            Weapon = "Claymore",
            Rarity = 5,
            Description = "The tycoon of a winery empire in Mondstadt.",
            SkillTalents = new List<GenshinSkillTalent>
            {
                new() { Name = "Tempered Sword", Description = "Performs up to 4 consecutive strikes." },
                new() { Name = "Searing Onslaught", Description = "Performs a forward slash dealing Pyro damage." }
            }
        });

        ApiMock.Setup(a => a.GetWeaponAsync("wolfs-gravestone")).ReturnsAsync(new GenshinWeaponResponse
        {
            Name = "Wolf's Gravestone",
            Type = "Claymore",
            Rarity = 5,
            BaseAttack = 46
        });
    }
}

public class GenshinIntegrationTests : IClassFixture<GenshinTestFixture>
{
    private readonly GenshinTestFixture _fixture;

    public GenshinIntegrationTests(GenshinTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ImportCharacterAsync_CreatesCharacterWithRarityStatsAndAbilities()
    {
        Game game = new(_fixture.DisplayerMock.Object);
        GenshinIntegrationService service = new(_fixture.ApiMock.Object, new Random(42));

        (Character character, GenshinCharacterResponse raw) = await service.ImportCharacterAsync(game, "diluc");

        Assert.Equal("Diluc", character.Name);
        Assert.InRange(character.BaseStats.Health, 120, 160);
        Assert.InRange(character.BaseStats.Armor, 10, 18);
        Assert.InRange(character.BaseStats.AttackPower, 20, 30);
        Assert.Equal(2, game.GetCharacterAbilities(character).Count);
        Assert.Equal("Pyro", raw.Vision);
    }

    [Fact]
    public async Task ImportWeaponAndEquip_UpdatesStatsAndRendersStructuredTextSheet()
    {
        Game game = new(_fixture.DisplayerMock.Object);
        GenshinIntegrationService service = new(_fixture.ApiMock.Object, new Random(42));

        (Character character, GenshinCharacterResponse raw) = await service.ImportCharacterAsync(game, "diluc");
        EquipmentItem weapon = await service.ImportWeaponAsync(game, "wolfs-gravestone");
        game.AssignItem(character, weapon);

        string sheet = service.RenderCharacterSheet(game, character, raw);

        Assert.Contains("Title: Character Profile: Diluc", sheet);
        Assert.Contains("Lore & Origin", sheet);
        Assert.Contains("Wolf's Gravestone", sheet);
        Assert.Contains("Searing Onslaught", sheet);
    }
}
