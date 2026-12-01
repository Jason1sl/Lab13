using Lab5.Text.Interfaces;

namespace Lab5.Text.Abstractions;

public abstract class Container : IText
{
    protected readonly List<IText> _children = new();

    public string Id { get; }
    public string Name { get; }
    public Container? Parent { get; }
    public IReadOnlyList<IText> Children => _children.AsReadOnly();

    protected Container(string name, Container? parent = null, string? id = null)
    {
        Id = id ?? Guid.NewGuid().ToString("N")[..6];
        Name = name;
        Parent = parent;
    }

    public bool IsRoot()
    {
        return Parent == null;
    }

    public void AddChild(IText child)
    {
        if (child != null)
        {
            _children.Add(child);
        }
    }

    public bool RemoveChild(IText child)
    {
        return _children.Remove(child);
    }

    public IText? FindById(string id)
    {
        if (Id.Equals(id, StringComparison.OrdinalIgnoreCase))
        {
            return this;
        }

        foreach (IText child in _children)
        {
            if (child.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
            {
                return child;
            }

            if (child is Container container)
            {
                IText? found = container.FindById(id);
                if (found != null)
                {
                    return found;
                }
            }
        }

        return null;
    }

    public abstract string Render();
}
