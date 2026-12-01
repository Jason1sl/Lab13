using Lab5.Text.Abstractions;

namespace Lab5.Text.Elements;

public class Link : Leaf
{
    private readonly string _url;

    public string Url => _url;

    public Link(string text, string url, string? id = null)
        : base(text, text, id)
    {
        _url = url;
    }

    public override string Render()
    {
        return $"[{_content}]({_url})";
    }
}
