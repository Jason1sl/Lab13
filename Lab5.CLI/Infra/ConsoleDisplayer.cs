using Lab5.Characters.Interfaces;

namespace Lab5.CLI.Infra;

public class ConsoleDisplayer : IDisplayer
{
    public void Display(string line)
    {
        Console.WriteLine(line);
    }

    public void Display(IDisplayable displayable)
    {
        Console.WriteLine(displayable.Render());
    }
}
