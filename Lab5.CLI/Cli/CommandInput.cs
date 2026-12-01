namespace Lab5.CLI.Cli;

public class CommandInput
{
    public string Selector { get; }
    public List<string> Arguments { get; }
    public Dictionary<string, string> Options { get; }

    public CommandInput(string selector, List<string> arguments, Dictionary<string, string> options)
    {
        Selector = selector;
        Arguments = arguments;
        Options = options;
    }

    public bool HasOption(params string[] keys)
    {
        foreach (string key in keys)
        {
            if (Options.ContainsKey(key))
            {
                return true;
            }
        }

        return false;
    }

    public string? GetOptionValue(params string[] keys)
    {
        foreach (string key in keys)
        {
            if (Options.TryGetValue(key, out string? value) && !string.IsNullOrEmpty(value))
            {
                return value;
            }
        }

        return null;
    }
}
