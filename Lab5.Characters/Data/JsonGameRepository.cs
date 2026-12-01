using System.Text.Json;
using Lab5.Characters.Interfaces;

namespace Lab5.Characters.Data;

public class JsonGameRepository : IGameRepository
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public void Save(GameStateData state, string filePath)
    {
        string json = JsonSerializer.Serialize(state, _options);
        File.WriteAllText(filePath, json);
    }

    public GameStateData? Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<GameStateData>(json, _options);
    }
}
