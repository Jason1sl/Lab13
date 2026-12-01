using System.Text.Json.Serialization;

namespace Lab5.CLI.WebApi;

public class GenshinCharacterResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("vision")]
    public string Vision { get; set; } = string.Empty;

    [JsonPropertyName("weapon")]
    public string Weapon { get; set; } = string.Empty;

    [JsonPropertyName("rarity")]
    public int Rarity { get; set; } = 4;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("skillTalents")]
    public List<GenshinSkillTalent> SkillTalents { get; set; } = new();
}

public class GenshinSkillTalent
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("unlock")]
    public string Unlock { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}

public class GenshinWeaponResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("rarity")]
    public int Rarity { get; set; } = 3;

    [JsonPropertyName("baseAttack")]
    public int BaseAttack { get; set; }

    [JsonPropertyName("subStat")]
    public string SubStat { get; set; } = string.Empty;
}
