namespace Lab5.Characters.Models;

public struct Stats
{
    public int Health { get; }
    public int Armor { get; }
    public int AttackPower { get; }

    public Stats(int health, int armor, int attackPower)
    {
        Health = health;
        Armor = armor;
        AttackPower = attackPower;
    }

    public static Stats operator +(Stats a, Stats b)
    {
        return new Stats(
            a.Health + b.Health,
            a.Armor + b.Armor,
            a.AttackPower + b.AttackPower);
    }
}
