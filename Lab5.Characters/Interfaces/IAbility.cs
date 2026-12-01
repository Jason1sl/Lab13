namespace Lab5.Characters.Interfaces;

public interface IAbility
{
    string Id { get; }
    string Name { get; }
    string AbilityType { get; }
    int Value { get; }
    void Execute(Character user, Character target, IDisplayer displayer);
}
