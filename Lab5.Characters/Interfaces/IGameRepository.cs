using Lab5.Characters.Data;

namespace Lab5.Characters.Interfaces;

public interface IGameRepository
{
    void Save(GameStateData state, string filePath);
    GameStateData? Load(string filePath);
}
