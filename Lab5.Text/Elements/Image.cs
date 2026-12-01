using Lab5.Text.Abstractions;

namespace Lab5.Text.Elements;

public class Image : Leaf
{
    private readonly string _path;

    public string Path => _path;

    public Image(string altText, string path, string? id = null)
        : base(altText, altText, id)
    {
        _path = path;
    }

    public override string Render()
    {
        return $"![{_content}]({_path})";
    }
}
