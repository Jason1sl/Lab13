using Lab5.Characters;
using Lab5.Characters.Abilities;
using Lab5.Characters.Data;
using Lab5.Characters.Dtos;
using Lab5.Characters.Interfaces;
using Lab5.Characters.Models;
using Lab5.Text;
using Moq;
using Xunit;

namespace Lab5.Tests;

public class UnitTest1
{
    [Fact]
    public void TextFactory_AddElementsAndRender_ReturnsFormattedText()
    {
        TextFactory factory = new("TestDoc");
        factory.AddHeading("Section 1", 0);
        factory.AddParagraph("Hello world");
        factory.AddLink("Docs", "https://example.com");
        factory.Up();
        factory.AddImage("Logo", "logo.png");

        string rendered = factory.ToString();

        Assert.Contains("Title: TestDoc", rendered);
        Assert.Contains("Section 1", rendered);
        Assert.Contains("Hello world", rendered);
        Assert.Contains("[Docs](https://example.com)", rendered);
        Assert.Contains("![Logo](logo.png)", rendered);
    }

    [Fact]
    public void TextFactory_UpAtRoot_ReturnsFalse()
    {
        TextFactory factory = new("Root");
        bool moved = factory.Up();
        Assert.False(moved);
    }

    [Theory]
    [InlineData(100, 5, 20, 85)]
    [InlineData(100, 25, 20, 99)]
    [InlineData(15, 0, 50, 0)]
    public void Character_TakeDamage_CalculatesCorrectHealth(int hp, int armor, int damage, int expectedHp)
    {
        Character hero = new("Hero", new Stats(hp, armor, 10));
        hero.TakeDamage(damage);
        Assert.Equal(expectedHp, hero.CurrentHealth);
    }

    [Fact]
    public void Game_AssignItem_IncreasesStatsAndGrantsAbility()
    {
        Mock<IDisplayer> mockDisplayer = new();
        Game game = new(mockDisplayer.Object);

        Character mage = game.CreateCharacter("Merlin", 80, 2, 10);
        IAbility fireball = game.CreateAbility("fireball", "Fireball", 2);
        EquipmentItem staff = game.CreateItem("Fire Staff", 20, 3, 5, fireball);

        game.AssignItem(mage, staff);

        Assert.Equal(100, mage.TotalStats.Health);
        Assert.Equal(5, mage.TotalStats.Armor);
        Assert.Contains(fireball, game.GetCharacterAbilities(mage));
    }

    [Fact]
    public void Game_PerformAttack_DamagesTargetAndCallsDisplayer()
    {
        Mock<IDisplayer> mockDisplayer = new();
        Game game = new(mockDisplayer.Object);

        Character warrior = game.CreateCharacter("Arthur", 120, 10, 25);
        Character goblin = game.CreateCharacter("Goblin", 50, 5, 8);

        game.PerformAttack(warrior, goblin);

        Assert.Equal(30, goblin.CurrentHealth);
        mockDisplayer.Verify(d => d.Display(It.IsAny<string>()), Times.AtLeastOnce);
    }

    [Fact]
    public void Game_ExportAndImportState_PreservesProgress()
    {
        Mock<IDisplayer> mockDisplayer = new();
        Game game = new(mockDisplayer.Object);

        Character hero = game.CreateCharacter("Roland", 100, 10, 20);
        hero.TakeDamage(35, true);

        GameStateData snapshot = game.ExportState();

        Game restoredGame = new(mockDisplayer.Object);
        restoredGame.ImportState(snapshot);

        Assert.Single(restoredGame.Characters);
        Assert.Equal("Roland", restoredGame.Characters[0].Name);
        Assert.Equal(65, restoredGame.Characters[0].CurrentHealth);
    }


    [Fact]
    public void DisplayerMock_TracksDisplayCalls()
    {
        Mock<IDisplayer> mockDisplayer = new();
        Character hero = new("Arthur", new Stats(100, 5, 20));
        IDisplayable dto = new CharacterDto(hero, Array.Empty<IAbility>());

        mockDisplayer.Object.Display("Check status");
        mockDisplayer.Object.Display(dto);

        mockDisplayer.Verify(d => d.Display("Check status"), Times.Once);
        mockDisplayer.Verify(d => d.Display(dto), Times.Once);
    }
}
