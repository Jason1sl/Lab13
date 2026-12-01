using Lab5.Text.Abstractions;
using Lab5.Text.Elements;
using Lab5.Text.Interfaces;

namespace Lab5.Text.Patterns;

public interface ITextElementFactory
{
    string FormatName { get; }
    Container CreateHeading(string name, int rank, Container? parent);
    IText CreateParagraph(string content, string? name = null);
    IText CreateLink(string text, string url);
    IText CreateImage(string altText, string path);
}

public class PlainTextElementFactory : ITextElementFactory
{
    public string FormatName => "PlainText";

    public Container CreateHeading(string name, int rank, Container? parent)
    {
        return new Heading(name, rank, parent);
    }

    public IText CreateParagraph(string content, string? name = null)
    {
        return new Paragraph(content, name);
    }

    public IText CreateLink(string text, string url)
    {
        return new Link(text, url);
    }

    public IText CreateImage(string altText, string path)
    {
        return new Image(altText, path);
    }
}

public class HtmlElementFactory : ITextElementFactory
{
    public string FormatName => "HTML";

    public Container CreateHeading(string name, int rank, Container? parent)
    {
        return new HtmlHeading(name, rank, parent);
    }

    public IText CreateParagraph(string content, string? name = null)
    {
        return new HtmlParagraph(content, name);
    }

    public IText CreateLink(string text, string url)
    {
        return new HtmlLink(text, url);
    }

    public IText CreateImage(string altText, string path)
    {
        return new HtmlImage(altText, path);
    }
}
