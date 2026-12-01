using Lab5.Characters;
using Lab5.Characters.Interfaces;
using Lab5.CLI.Architecture;
using Lab5.CLI.WebApi;
using Moq;
using Xunit;

namespace Lab5.Tests;

public class CliArchitectureTests
{
    [Fact]
    public void CliFacade_ExecutesCatalogCommandsAndRendersCard()
    {
        Mock<IDisplayer> displayer = new();
        Game game = new(displayer.Object);
        Character diluc = game.CreateCharacter("Diluc", 120, 10, 25);

        CliFacade facade = new(displayer.Object);
        CharacterCardRenderer renderer = new();
        GenshinIntegrationService service = new(new GenshinApiClient());

        facade.UseStrategy(new CatalogCommandStrategy(
            game, displayer.Object, facade, renderer, service, new()));

        bool ok = facade.ExecCommand("ls char");
        string rendered = renderer.Render(diluc);
        facade.Display(diluc, renderer);

        Assert.True(ok);
        Assert.Contains("Diluc", rendered, StringComparison.OrdinalIgnoreCase);
        displayer.Verify(
            d => d.Display(rendered),
            Times.Once);
    }


    [Fact]
    public void GameplayStrategy_CreatesCharacterViaDialog()
    {
        Mock<IDisplayer> displayer = new();
        Game game = new(displayer.Object);
        Dictionary<string, string> links = new();

        Queue<string> answers = new(
            new[] { "Kaeya", "https://example.com" });
        Queue<int> numbers = new(new[] { 110, 8, 18 });

        CliFacade facade = new(displayer.Object);
        facade.UseStrategy(new GameplayCommandStrategy(
            game,
            displayer.Object,
            links,
            _ => answers.Dequeue(),
            (_, _) => numbers.Dequeue()));

        bool ok = facade.ExecCommand("create char");

        Assert.True(ok);
        Character? created = game.FindCharacter("Kaeya");
        Assert.NotNull(created);
        Assert.Equal("https://example.com", links[created!.Id]);
    }
}
