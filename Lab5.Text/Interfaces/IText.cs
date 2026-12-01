namespace Lab5.Text.Interfaces;

public interface IText
{
    string Id { get; }
    string Name { get; }
    string Render();
}
