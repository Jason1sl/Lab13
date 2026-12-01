using System.Text.Json;
using Lab5.Text.Interfaces;

namespace Lab5.Text.Data;

public class JsonTextRepository : ITextRepository
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public void Save(TextDocumentData data, string filePath)
    {
        string json = JsonSerializer.Serialize(data, _options);
        File.WriteAllText(filePath, json);
    }

    public TextDocumentData? Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<TextDocumentData>(json, _options);
    }
}
