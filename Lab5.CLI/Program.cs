using Lab5.Characters;
using Lab5.Characters.Data;
using Lab5.Characters.Interfaces;
using Lab5.Characters.Models;
using Lab5.CLI.Cli;
using Lab5.CLI.Infra;
using Lab5.Text;
using Lab5.Text.Data;
using Lab5.CLI.WebApi;
using Lab5.CLI.Architecture;

namespace Lab5.CLI;

public static class Program
{
    public static void Main(string[] args)
    {
        string mode = ResolveMode(args);
        if (mode == "text")
        {
            RunTextCli();
        }
        else
        {
            RunCharactersCli();
        }
    }

    private static string ResolveMode(string[] args)
    {
        foreach (string arg in args)
        {
            if (arg.Equals("--text", StringComparison.OrdinalIgnoreCase))
            {
                return "text";
            }

            if (arg.Equals("--chars", StringComparison.OrdinalIgnoreCase))
            {
                return "chars";
            }
        }

        Console.WriteLine("Select mode:");
        Console.WriteLine("1. Text system (--text)");
        Console.WriteLine("2. Characters system (--chars)");
        Console.Write("Choice [1/2]: ");
        string? choice = Console.ReadLine()?.Trim();
        return choice == "1" ? "text" : "chars";
    }

    private static void RunCharactersCli()
    {
        IGenshinApiClient apiClient = new GenshinApiClient();
        GenshinIntegrationService genshinService = new(apiClient);
        Dictionary<string, GenshinCharacterResponse> importedMeta = new();
        Dictionary<string, string> graphicsLinks = new();

        IDisplayer displayer = new ConsoleDisplayer();
        IGameRepository repository = new JsonGameRepository();
        Game game = new(displayer);

        CliFacade cli = new(displayer);
        CharacterCardRenderer cardRenderer = new(graphicsLinks);
        bool running = true;

        cli.UseStrategy(new CatalogCommandStrategy(
            game, displayer, cli, cardRenderer,
            genshinService, importedMeta));

        cli.UseStrategy(new GameplayCommandStrategy(
            game, displayer, graphicsLinks, Prompt, PromptInt));

        cli.UseStrategy(new PersistenceCommandStrategy(
            game, displayer, repository, apiClient,
            genshinService, importedMeta, graphicsLinks,
            () => running = false));

        displayer.Display(
            CliGraphic.DrawBanner("RPG Catalog & Text Adventure CLI"));
        displayer.Display(
            "Type 'help' to view grouped command strategies.");

        while (running)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null)
            {
                break;
            }

            if (line.Trim().Equals(
                "help", StringComparison.OrdinalIgnoreCase))
            {
                foreach (string helpLine in cli.GetAllHelpLines())
                {
                    displayer.Display(helpLine);
                }
                continue;
            }

            cli.ExecCommand(line);
        }
    }


    private static void RunTextCli()
    {
        IDisplayer displayer = new ConsoleDisplayer();
        JsonTextRepository repository = new JsonTextRepository();
        TextFactory factory = new("Untitled Document");
        CommandRegistry cli = new();
        bool running = true;

        cli.AddCommand("help", _ =>
        {
            displayer.Display("Commands: pwd, print [--whole] [--id], add <container|leaf> <type>, rm [name_or_id], up, cd <path> | --id <container_id>, save [doc.json], load [doc.json], exit");
        });

        cli.AddCommand("pwd", _ =>
        {
            displayer.Display(factory.GetCurrentPath());
        });

        cli.AddCommand("print", input =>
        {
            bool whole = input.HasOption("--whole", "-w");
            bool showIds = input.HasOption("--id", "-i");
            displayer.Display(factory.RenderView(whole, showIds));
        });

        cli.AddCommand("add", input =>
        {
            if (input.Arguments.Count < 2)
            {
                displayer.Display("Usage: add <container|leaf> <heading|paragraph|link|image>");
                return;
            }

            string category = input.Arguments[0].ToLowerInvariant();
            string type = input.Arguments[1].ToLowerInvariant();

            if (category == "container" && type == "heading")
            {
                string title = Prompt("Heading title");
                int rank = PromptInt("Heading rank (0-5)", 0);
                factory.AddHeading(title, rank);
                displayer.Display($"Added heading '{title}'.");
            }
            else if (category == "leaf")
            {
                if (type == "paragraph")
                {
                    string text = Prompt("Paragraph content");
                    factory.AddParagraph(text);
                    displayer.Display("Added paragraph.");
                }
                else if (type == "link")
                {
                    string text = Prompt("Anchor text");
                    string url = Prompt("URL");
                    factory.AddLink(text, url);
                    displayer.Display("Added link.");
                }
                else if (type == "image")
                {
                    string alt = Prompt("Alt text");
                    string path = Prompt("Image path");
                    factory.AddImage(alt, path);
                    displayer.Display("Added image.");
                }
                else
                {
                    displayer.Display("Unknown leaf type.");
                }
            }
            else
            {
                displayer.Display("Invalid category or type.");
            }
        });

        cli.AddCommand("rm", input =>
        {
            string? target = input.Arguments.Count > 0 ? input.Arguments[0] : null;
            if (string.IsNullOrWhiteSpace(target))
            {
                string confirm = Prompt($"Remove current container '{factory.Current.Name}'? (y/n)");
                if (!confirm.Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            if (factory.RemoveElement(target))
            {
                displayer.Display("Element removed.");
            }
            else
            {
                displayer.Display("Unable to remove element.");
            }
        });

        cli.AddCommand("up", _ =>
        {
            if (factory.Up())
            {
                displayer.Display($"Moved up to {factory.GetCurrentPath()}");
            }
            else
            {
                displayer.Display("Already at document root.");
            }
        });

        cli.AddCommand("cd", input =>
        {
            string? id = input.GetOptionValue("--id", "-i");
            if (!string.IsNullOrWhiteSpace(id))
            {
                if (factory.NavigateToId(id))
                {
                    displayer.Display($"Current container: {factory.GetCurrentPath()}");
                }
                else
                {
                    displayer.Display($"Container with id '{id}' not found.");
                }
                return;
            }

            if (input.Arguments.Count == 0)
            {
                displayer.Display("Usage: cd <path> or cd --id <container_id>");
                return;
            }

            if (factory.NavigateToPath(input.Arguments[0]))
            {
                displayer.Display($"Current container: {factory.GetCurrentPath()}");
            }
            else
            {
                displayer.Display("Path not found.");
            }
        });

        cli.AddCommand("save", input =>
        {
            string path = input.Arguments.Count > 0 ? input.Arguments[0] : "document.json";
            TextDocumentData data = factory.ExportData();
            repository.Save(data, path);
            displayer.Display($"Document saved to '{path}'.");
        });

        cli.AddCommand("load", input =>
        {
            string path = input.Arguments.Count > 0 ? input.Arguments[0] : "document.json";
            TextDocumentData? data = repository.Load(path);
            if (data == null)
            {
                displayer.Display($"File '{path}' not found.");
                return;
            }

            factory.ImportData(data);
            displayer.Display($"Document loaded from '{path}'.");
        });

        cli.AddCommand("exit", _ => running = false);

        displayer.Display("Text CLI ready. Type 'help' for commands.");
        while (running)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null)
            {
                break;
            }

            CommandInput parsed = CommandParser.Parse(line);
            if (!cli.Execute(parsed))
            {
                displayer.Display($"Unknown command: {parsed.Selector}");
            }
        }
    }

    private static string Prompt(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static int PromptInt(string label, int fallback)
    {
        Console.Write($"{label} [{fallback}]: ");
        string? raw = Console.ReadLine()?.Trim();
        return int.TryParse(raw, out int value) ? value : fallback;
    }
}
