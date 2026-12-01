using System.Text;
using Lab5.Text.Abstractions;
using Lab5.Text.Interfaces;

namespace Lab5.Text.Patterns;

public class HtmlHeading : Container
{
    public int Rank { get; }

    public HtmlHeading(string name, int rank = 0, Container? parent = null, string? id = null)
        : base(name, parent, id)
    {
        Rank = Math.Clamp(rank, 0, 5);
    }

    public override string Render()
    {
        int htmlLevel = Math.Clamp(Rank + 1, 1, 6);
        StringBuilder sb = new();
        sb.AppendLine($"<h{htmlLevel}>{Name}</h{htmlLevel}>");

        foreach (IText child in Children)
        {
            sb.AppendLine(child.Render());
        }

        return sb.ToString().TrimEnd();
    }
}

public class HtmlParagraph : Leaf
{
    public HtmlParagraph(string content, string? name = null, string? id = null)
        : base(name ?? "Paragraph", content, id)
    {
    }

    public override string Render()
    {
        return $"<p>{Content}</p>";
    }
}

public class HtmlLink : Leaf
{
    public string Url { get; }

    public HtmlLink(string text, string url, string? id = null)
        : base(text, text, id)
    {
        Url = url;
    }

    public override string Render()
    {
        return $"<a href=\"{Url}\">{Content}</a>";
    }
}

public class HtmlImage : Leaf
{
    public string Path { get; }

    public HtmlImage(string altText, string path, string? id = null)
        : base(altText, altText, id)
    {
        Path = path;
    }

    public override string Render()
    {
        return $"<img src=\"{Path}\" alt=\"{Content}\" />";
    }
}
