namespace Lab5.Characters.Interfaces;

public interface IDisplayer
{
    void Display(string line);
    void Display(IDisplayable displayable);
}
