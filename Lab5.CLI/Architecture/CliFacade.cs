using Lab5.Characters.Interfaces;
using Lab5.CLI.Cli;

namespace Lab5.CLI.Architecture;

public class CliCommand
{
    public string Name { get; }
    public string Description { get; }
    private readonly Action<CommandInput> _handler;

    public CliCommand(string name, string description, Action<CommandInput> handler)
    {
        Name = name;
        Description = description;
        _handler = handler;
    }

    public void Execute(CommandInput input) => _handler(input);
}

public interface ICommandStrategy
{
    string CategoryName { get; }
    IEnumerable<string> GetCommandSelections();
    void RegisterCommand(string name, string description, Action<CommandInput> handler);
    bool ExecCommand(string commandName, CommandInput args);
}

public abstract class CommandStrategyBase : ICommandStrategy
{
    private readonly Dictionary<string, CliCommand> _commands = new(StringComparer.OrdinalIgnoreCase);

    public abstract string CategoryName { get; }

    public IEnumerable<string> GetCommandSelections() => _commands.Values.Select(c => $"{c.Name} - {c.Description}");

    public void RegisterCommand(string name, string description, Action<CommandInput> handler)
    {
        _commands[name] = new CliCommand(name, description, handler);
    }

    public bool ExecCommand(string commandName, CommandInput args)
    {
        if (_commands.TryGetValue(commandName, out CliCommand? command))
        {
            command.Execute(args);
            return true;
        }
        return false;
    }
}

public class CliFacade
{
    private readonly IDisplayer _displayer;
    private readonly List<ICommandStrategy> _strategies = new();

    public CliFacade(IDisplayer displayer)
    {
        _displayer = displayer;
    }

    public void UseStrategy(ICommandStrategy strategy)
    {
        _strategies.Add(strategy);
    }

    public void Display<T>(T item, IRenderer<T> renderer)
    {
        _displayer.Display(renderer.Render(item));
    }

    public void Display<T>(IRenderable<T> item)
    {
        _displayer.Display(item.Render());
    }

    public IEnumerable<string> GetAllHelpLines()
    {
        foreach (ICommandStrategy strategy in _strategies)
        {
            yield return $"[{strategy.CategoryName}]";
            foreach (string line in strategy.GetCommandSelections())
            {
                yield return $"  {line}";
            }
        }
    }

    public bool ExecCommand(string rawString)
    {
        CommandInput parsed = CommandParser.Parse(rawString);
        if (string.IsNullOrWhiteSpace(parsed.Selector))
        {
            return true;
        }

        foreach (ICommandStrategy strategy in _strategies)
        {
            if (strategy.ExecCommand(parsed.Selector, parsed))
            {
                return true;
            }
        }

        _displayer.Display($"Unknown command: '{parsed.Selector}'. Type 'help' to see available commands.");
        return false;
    }
}
