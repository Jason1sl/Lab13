using System.Text;
using Lab5.Text.Abstractions;
using Lab5.Text.Interfaces;

namespace Lab5.Text.Elements;

public class Heading : Container
{
    private readonly int _rank;

    public int Rank => _rank;

    public Heading(string name, int rank = 0, Container? parent = null, string? id = null)
        : base(name, parent, id)
    {
        _rank = Math.Max(0, rank);
    }

    public override string Render()
    {
        StringBuilder sb = new();
        string baseIndent = new string('	', _rank);
        string childIndent = new string('	', _rank + 1);

        sb.AppendLine($"{baseIndent}{Name}");

        foreach (IText child in _children)
        {
            string rendered = child.Render();
            string[] lines = rendered.Split(Environment.NewLine);
            foreach (string line in lines)
            {
                sb.AppendLine($"{childIndent}{line}");
            }
        }

        return sb.ToString().TrimEnd();
    }
}
