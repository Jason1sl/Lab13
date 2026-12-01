using Lab5.Text;
using Lab5.Text.Patterns;
using Xunit;

namespace Lab5.Tests;

public class GenerativePatternsTests
{
    [Fact]
    public void DocumentSession_Singleton_ReturnsSameInstance()
    {
        DocumentSession first = DocumentSession.Instance;
        DocumentSession second = DocumentSession.Instance;

        Assert.Same(first, second);
    }

    [Fact]
    public void DocumentBuilder_WithPlainTextFactory_BuildsNestedTree()
    {
        TextFactory doc = new DocumentBuilder("Guide", new PlainTextElementFactory())
            .BeginSection("Chapter 1")
                .AddParagraph("First paragraph")
                .AddLink("Docs", "https://example.com")
            .EndSection()
            .Build();

        string output = doc.RenderView(true, false);

        Assert.Contains("Title: Guide", output);
        Assert.Contains("Chapter 1", output);
        Assert.Contains("First paragraph", output);
        Assert.Contains("[Docs](https://example.com)", output);
    }

    [Fact]
    public void DocumentBuilder_WithHtmlFactory_RendersHtmlTags()
    {
        TextFactory doc = new DocumentBuilder("WebPage", new HtmlElementFactory())
            .BeginSection("Header")
                .AddParagraph("Welcome")
                .AddImage("Banner", "banner.png")
            .EndSection()
            .Build();

        string output = doc.RenderView(true, false);

        Assert.Contains("<h1>Header</h1>", output);
        Assert.Contains("<p>Welcome</p>", output);
        Assert.Contains("<img src=\"banner.png\" alt=\"Banner\" />", output);
    }
}
