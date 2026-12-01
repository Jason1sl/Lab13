using System.Text;
using Lab5.Text.Abstractions;
using Lab5.Text.Data;
using Lab5.Text.Elements;
using Lab5.Text.Interfaces;

namespace Lab5.Text;

public class TextFactory
{
    private Root _root;
    private Container _current;

    public Container Current => _current;
    public Root Root => _root;

    public TextFactory(string title)
    {
        _root = new Root(title);
        _current = _root;
    }

    public Heading AddHeading(string name, int rank = 0)
    {
        Heading heading = new(name, rank, _current);
        _current.AddChild(heading);
        _current = heading;
        return heading;
    }

    public Paragraph AddParagraph(string content, string? name = null)
    {
        Paragraph paragraph = new(content, name);
        _current.AddChild(paragraph);
        return paragraph;
    }

    public Link AddLink(string text, string url)
    {
        Link link = new(text, url);
        _current.AddChild(link);
        return link;
    }

    public Image AddImage(string altText, string path)
    {
        Image image = new(altText, path);
        _current.AddChild(image);
        return image;
    }

    public bool Up()
    {
        if (_current.IsRoot())
        {
            return false;
        }

        _current = _current.Parent ?? _root;
        return true;
    }

    public string GetCurrentPath()
    {
        List<string> segments = new();
        Container? node = _current;

        while (node != null && !node.IsRoot())
        {
            segments.Add(node.Name);
            node = node.Parent;
        }

        segments.Reverse();
        return "/" + string.Join("/", segments);
    }

    public bool NavigateToPath(string path)
    {
        if (path == "/")
        {
            _current = _root;
            return true;
        }

        Container target = path.StartsWith("/") ? _root : _current;
        string[] parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (string part in parts)
        {
            if (part == "..")
            {
                target = target.Parent ?? _root;
                continue;
            }

            Container? next = target.Children
                .OfType<Container>()
                .FirstOrDefault(c => c.Name.Equals(part, StringComparison.OrdinalIgnoreCase));

            if (next == null)
            {
                return false;
            }

            target = next;
        }

        _current = target;
        return true;
    }

    public bool NavigateToId(string id)
    {
        IText? found = _root.FindById(id);
        if (found is Container container)
        {
            _current = container;
            return true;
        }

        return false;
    }

    public bool RemoveElement(string? nameOrId)
    {
        if (string.IsNullOrWhiteSpace(nameOrId))
        {
            if (_current.IsRoot() || _current.Parent == null)
            {
                return false;
            }

            Container parent = _current.Parent;
            parent.RemoveChild(_current);
            _current = parent;
            return true;
        }

        IText? child = _current.Children.FirstOrDefault(c =>
            c.Name.Equals(nameOrId, StringComparison.OrdinalIgnoreCase) ||
            c.Id.Equals(nameOrId, StringComparison.OrdinalIgnoreCase));

        if (child != null)
        {
            return _current.RemoveChild(child);
        }

        return false;
    }

    public string RenderView(bool wholeDocument, bool showIds)
    {
        IText target = wholeDocument ? _root : _current;
        if (!showIds)
        {
            return target.Render();
        }

        StringBuilder sb = new();
        AppendWithIds(target, 0, sb);
        return sb.ToString().TrimEnd();
    }

    private void AppendWithIds(IText node, int depth, StringBuilder sb)
    {
        string indent = new string(' ', depth * 2);
        sb.AppendLine($"{indent}[{node.Id}] {node.Name} ({node.GetType().Name})");

        if (node is Container container)
        {
            foreach (IText child in container.Children)
            {
                AppendWithIds(child, depth + 1, sb);
            }
        }
    }

    public TextDocumentData ExportData()
    {
        return new TextDocumentData(_root.Name, MapNodeToData(_root));
    }

    public void ImportData(TextDocumentData data)
    {
        _root = new Root(data.Title, data.RootNode.Id);
        foreach (TextNodeData childData in data.RootNode.Children)
        {
            IText? child = MapDataToNode(childData, _root);
            if (child != null)
            {
                _root.AddChild(child);
            }
        }
        _current = _root;
    }

    private TextNodeData MapNodeToData(IText node)
    {
        if (node is Heading heading)
        {
            List<TextNodeData> children = heading.Children.Select(MapNodeToData).ToList();
            return new TextNodeData(heading.Id, "Heading", heading.Name, null, null, heading.Rank, children);
        }

        if (node is Root root)
        {
            List<TextNodeData> children = root.Children.Select(MapNodeToData).ToList();
            return new TextNodeData(root.Id, "Root", root.Name, null, null, 0, children);
        }

        if (node is Paragraph paragraph)
        {
            return new TextNodeData(paragraph.Id, "Paragraph", paragraph.Name, paragraph.Content, null, 0, new());
        }

        if (node is Link link)
        {
            return new TextNodeData(link.Id, "Link", link.Name, link.Content, link.Url, 0, new());
        }

        if (node is Image image)
        {
            return new TextNodeData(image.Id, "Image", image.Name, image.Content, image.Path, 0, new());
        }

        return new TextNodeData(node.Id, "Unknown", node.Name, null, null, 0, new());
    }

    private IText? MapDataToNode(TextNodeData data, Container parent)
    {
        switch (data.NodeType)
        {
            case "Heading":
                Heading heading = new(data.Name, data.Rank, parent, data.Id);
                foreach (TextNodeData childData in data.Children)
                {
                    IText? child = MapDataToNode(childData, heading);
                    if (child != null)
                    {
                        heading.AddChild(child);
                    }
                }
                return heading;
            case "Paragraph":
                return new Paragraph(data.Content, data.Name, data.Id);
            case "Link":
                return new Link(data.Name, data.Extra ?? string.Empty, data.Id);
            case "Image":
                return new Image(data.Name, data.Extra ?? string.Empty, data.Id);
            default:
                return null;
        }
    }

    public override string ToString()
    {
        return _root.Render();
    }
}
