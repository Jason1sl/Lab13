using System.Text;
using Lab5.Text.Abstractions;
using Lab5.Text.Interfaces;

namespace Lab5.Text.Elements;

public class Root : Container
{
    public Root(string title, string? id = null) : base(title, null, id)
    {
    }

    public override string Render()
    {
        StringBuilder sb = new();
        sb.AppendLine($"Title: {Name}");

        foreach (IText child in _children)
        {
            sb.AppendLine(child.Render());
        }

        return sb.ToString().TrimEnd();
    }
}
