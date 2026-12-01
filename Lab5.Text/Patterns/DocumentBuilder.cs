using Lab5.Text.Abstractions;
using Lab5.Text.Interfaces;

namespace Lab5.Text.Patterns;

public class DocumentBuilder
{
    private readonly TextFactory _document;
    private readonly ITextElementFactory _elementFactory;
    private int _currentRank;

    public DocumentBuilder(string title, ITextElementFactory? elementFactory = null)
    {
        _document = new TextFactory(title);
        _elementFactory = elementFactory ?? new PlainTextElementFactory();
        _currentRank = 0;
    }

    public DocumentBuilder BeginSection(string title)
    {
        Container heading = _elementFactory.CreateHeading(title, _currentRank, _document.Current);
        _document.Current.AddChild(heading);
        _document.NavigateToId(heading.Id);
        _currentRank++;
        return this;
    }

    public DocumentBuilder EndSection()
    {
        if (_document.Up())
        {
            _currentRank = Math.Max(0, _currentRank - 1);
        }
        return this;
    }

    public DocumentBuilder AddParagraph(string content, string? name = null)
    {
        IText paragraph = _elementFactory.CreateParagraph(content, name);
        _document.Current.AddChild(paragraph);
        return this;
    }

    public DocumentBuilder AddLink(string text, string url)
    {
        IText link = _elementFactory.CreateLink(text, url);
        _document.Current.AddChild(link);
        return this;
    }

    public DocumentBuilder AddImage(string altText, string path)
    {
        IText image = _elementFactory.CreateImage(altText, path);
        _document.Current.AddChild(image);
        return this;
    }

    public TextFactory Build()
    {
        while (_document.Up())
        {
        }
        return _document;
    }
}
