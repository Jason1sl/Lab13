using Lab5.Text.Abstractions;
using Lab5.Text.Elements;
using Lab5.Text.Interfaces;
namespace Lab5.Text.Behavioral;
public interface ITextNodeVisitor { void VisitContainer(Container c); void VisitParagraph(Paragraph p); void VisitLink(Link l); void VisitImage(Image i); }
public class DocumentStatisticsVisitor : ITextNodeVisitor { public int ContainersCount { get; private set; } public int ParagraphsCount { get; private set; } public int LinksCount { get; private set; } public int ImagesCount { get; private set; } public void Traverse(IText n) { if (n is Container c) { VisitContainer(c); foreach (var x in c.Children) Traverse(x); } else if (n is Paragraph p) VisitParagraph(p); else if (n is Link l) VisitLink(l); else if (n is Image i) VisitImage(i); } public void VisitContainer(Container c) { ContainersCount++; } public void VisitParagraph(Paragraph p) { ParagraphsCount++; } public void VisitLink(Link l) { LinksCount++; } public void VisitImage(Image i) { ImagesCount++; } }
