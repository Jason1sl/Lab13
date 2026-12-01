using System.Text;

namespace Lab5.CLI.Cli;

public static class CommandParser
{
    public static CommandInput Parse(string rawLine)
    {
        List<string> tokens = Tokenize(rawLine);
        if (tokens.Count == 0)
        {
            return new CommandInput(string.Empty, new(), new());
        }

        string selector = tokens[0].ToLowerInvariant();
        List<string> arguments = new();
        Dictionary<string, string> options = new(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i < tokens.Count; i++)
        {
            string token = tokens[i];
            if (token.StartsWith("--") || token.StartsWith("-"))
            {
                if (i + 1 < tokens.Count && !tokens[i + 1].StartsWith("-"))
                {
                    options[token] = tokens[i + 1];
                    i++;
                }
                else
                {
                    options[token] = string.Empty;
                }
            }
            else
            {
                arguments.Add(token);
            }
        }

        return new CommandInput(selector, arguments, options);
    }

    private static List<string> Tokenize(string input)
    {
        List<string> tokens = new();
        StringBuilder current = new();
        bool inQuotes = false;

        foreach (char c in input)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (current.Length > 0)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                }
            }
            else
            {
                current.Append(c);
            }
        }

        if (current.Length > 0)
        {
            tokens.Add(current.ToString());
        }

        return tokens;
    }
}
