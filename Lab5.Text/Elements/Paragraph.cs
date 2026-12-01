using Lab5.Text.Abstractions;

namespace Lab5.Text.Elements;

public class Paragraph : Leaf
{
    public Paragraph(string? content, string? name = null, string? id = null)
        : base(name ?? "paragraph", content, id)
    {
    }

    public override string Render()
    {
        return _content ?? string.Empty;
    }
}
