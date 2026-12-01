using Lab5.Text.Interfaces;

namespace Lab5.Text.Abstractions;

public abstract class Leaf : IText
{
    protected string? _content;

    public string Id { get; }
    public string Name { get; }
    public string? Content => _content;

    protected Leaf(string name, string? content, string? id = null)
    {
        Id = id ?? Guid.NewGuid().ToString("N")[..6];
        Name = name;
        _content = content;
    }

    public abstract string Render();
}
