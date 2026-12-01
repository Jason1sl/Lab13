using Lab5.Characters;
using Lab5.Characters.Data;
using Lab5.Characters.Interfaces;
using Lab5.Characters.Models;
using Lab5.CLI.WebApi;

namespace Lab5.CLI.Architecture;

public class CatalogCommandStrategy : CommandStrategyBase
{
    public override string CategoryName => "Catalog";

    public CatalogCommandStrategy(
        Game game,
        IDisplayer displayer,
        CliFacade facade,
        CharacterCardRenderer renderer,
        GenshinIntegrationService apiService,
        Dictionary<string, GenshinCharacterResponse> meta)
    {
        RegisterCommand("ls", "ls <char|item|ability>", input =>
        {
            if (input.Arguments.Count == 0)
            {
                displayer.Display("Usage: ls <char|item|ability>");
                return;
            }

            string cat = input.Arguments[0].ToLowerInvariant();
            if (cat == "char")
            {
                foreach (Character c in game.Characters)
                {
                    displayer.Display(
                        $"[{c.Id}] {c.Name} | HP: {c.CurrentHealth}");
                }
            }
            else if (cat == "item")
            {
                foreach (EquipmentItem i in game.Items)
                {
                    displayer.Display($"[{i.Id}] {i.Name}");
                }
            }
            else if (cat == "ability")
            {
                foreach (IAbility a in game.Abilities)
                {
                    displayer.Display($"[{a.Id}] {a.Name}");
                }
            }
        });

        RegisterCommand("sheet", "sheet <id/name>", input =>
        {
            string? key = input.Arguments.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(key))
            {
                displayer.Display("Usage: sheet <id_or_name>");
                return;
            }

            Character? c = game.FindCharacter(key);
            if (c == null)
            {
                displayer.Display("Character not found.");
                return;
            }

            facade.Display(c, renderer);
            if (meta.TryGetValue(c.Id, out var raw))
            {
                displayer.Display(
                    apiService.RenderCharacterSheet(game, c, raw));
            }
        });
    }
}

public class GameplayCommandStrategy : CommandStrategyBase
{
    public override string CategoryName => "Gameplay";

    public GameplayCommandStrategy(
        Game game,
        IDisplayer displayer,
        Dictionary<string, string> links,
        Func<string, string> prompt,
        Func<string, int, int> promptInt)
    {
        RegisterCommand("create", "create <char|item|ability>", input =>
        {
            string type = input.Arguments.FirstOrDefault() ?? "char";
            if (type == "char")
            {
                string name = prompt("Name");
                if (string.IsNullOrWhiteSpace(name)) name = "Hero";
                int hp = promptInt("Health", 100);
                int arm = promptInt("Armor", 5);
                int atk = promptInt("Attack", 15);
                string url = prompt("Graphics URL (optional)");

                Character created = game.CreateCharacter(
                    name, hp, arm, atk);
                if (!string.IsNullOrWhiteSpace(url))
                {
                    links[created.Id] = url;
                }
                displayer.Display($"Created: {created.Name}");
            }
            else if (type == "item")
            {
                string name = prompt("Item name");
                int hp = promptInt("Bonus HP", 0);
                int arm = promptInt("Bonus Armor", 2);
                int atk = promptInt("Bonus Attack", 5);
                game.CreateItem(name, hp, arm, atk, null);
            }
            else if (type == "ability")
            {
                string kind = prompt("Type (fireball/heal)");
                string name = prompt("Ability name");
                int val = promptInt("Value", 20);
                game.CreateAbility(kind, name, val);
            }
        });

        RegisterCommand("add", "add --char_id <c> --id <i>", input =>
        {
            string? cKey = input.GetOptionValue("--char_id", "-c");
            string? iKey = input.GetOptionValue("--id", "-i");
            Character? c = cKey == null ? null : game.FindCharacter(cKey);
            if (c == null || string.IsNullOrWhiteSpace(iKey))
            {
                displayer.Display("Invalid arguments.");
                return;
            }

            EquipmentItem? item = game.FindItem(iKey);
            if (item != null)
            {
                game.AssignItem(c, item);
                return;
            }

            IAbility? ab = game.FindAbility(iKey);
            if (ab != null)
            {
                game.AssignAbility(c, ab);
            }
        });

        RegisterCommand("act", "act <attack|ability> <from> <to>", input =>
        {
            if (input.Arguments.Count < 3)
            {
                displayer.Display("Usage: act attack <from> <to>");
                return;
            }

            string mode = input.Arguments[0].ToLowerInvariant();
            Character? a = game.FindCharacter(input.Arguments[1]);
            Character? b = game.FindCharacter(input.Arguments[2]);
            if (a == null || b == null)
            {
                displayer.Display("Character not found.");
                return;
            }

            if (mode == "attack")
            {
                game.PerformAttack(a, b);
                return;
            }

            IAbility? ab = game.GetCharacterAbilities(a).FirstOrDefault();
            if (ab != null)
            {
                game.PerformAbility(a, ab, b);
            }
        });
    }
}

public class PersistenceCommandStrategy : CommandStrategyBase
{
    public override string CategoryName => "Persistence & API";

    public PersistenceCommandStrategy(
        Game game,
        IDisplayer displayer,
        IGameRepository repo,
        IGenshinApiClient api,
        GenshinIntegrationService service,
        Dictionary<string, GenshinCharacterResponse> meta,
        Dictionary<string, string> links,
        Action onExit)
    {
        RegisterCommand("save", "save [file.json]", input =>
        {
            string path = input.Arguments.FirstOrDefault() ?? "save.json";
            repo.Save(game.ExportState(), path);
            displayer.Display($"Saved to {path}");
        });

        RegisterCommand("load", "load [file.json]", input =>
        {
            string path = input.Arguments.FirstOrDefault() ?? "save.json";
            GameStateData? data = repo.Load(path);
            if (data != null)
            {
                game.ImportState(data);
                displayer.Display($"Loaded from {path}");
            }
        });

        RegisterCommand("api-ls", "api-ls <char|weapon>", input =>
        {
            string kind = input.Arguments.FirstOrDefault() ?? "char";
            if (kind == "weapon")
            {
                var list = api.GetWeaponIdsAsync().GetAwaiter().GetResult();
                displayer.Display(string.Join(", ", list.Take(20)));
            }
            else
            {
                var list = api.GetCharacterIdsAsync().GetAwaiter().GetResult();
                displayer.Display(string.Join(", ", list.Take(20)));
            }
        });

        RegisterCommand("api-import", "api-import <char|weapon> <slug>", input =>
        {
            if (input.Arguments.Count < 2) return;
            string kind = input.Arguments[0].ToLowerInvariant();
            string slug = input.Arguments[1];

            if (kind == "char")
            {
                var res = service.ImportCharacterAsync(game, slug)
                    .GetAwaiter().GetResult();
                meta[res.Character.Id] = res.Raw;
                links[res.Character.Id] =
                    $"https://jmp.blue{slug}/card";
            }
            else if (kind == "weapon")
            {
                service.ImportWeaponAsync(game, slug)
                    .GetAwaiter().GetResult();
            }
        });

        RegisterCommand("exit", "Exit CLI", _ => onExit());
    }
}
