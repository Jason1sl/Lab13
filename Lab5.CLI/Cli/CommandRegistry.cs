namespace Lab5.CLI.Cli;

public class CommandRegistry
{
    private readonly Dictionary<string, Action<CommandInput>> _commands = new(StringComparer.OrdinalIgnoreCase);

    public void AddCommand(string selector, Action<CommandInput> handler)
    {
        _commands[selector] = handler;
    }

    public bool Execute(CommandInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Selector))
        {
            return true;
        }

        if (_commands.TryGetValue(input.Selector, out Action<CommandInput>? handler))
        {
            handler.Invoke(input);
            return true;
        }

        return false;
    }
}
