using System.Text.Json;

namespace Lab5.CLI.WebApi;

public interface IGenshinApiClient
{
    Task<List<string>> GetCharacterIdsAsync();
    Task<GenshinCharacterResponse?> GetCharacterAsync(string id);
    Task<List<string>> GetWeaponIdsAsync();
    Task<GenshinWeaponResponse?> GetWeaponAsync(string id);
}

public class GenshinApiClient : IGenshinApiClient
{
    private readonly HttpClient _httpClient;

    private static readonly Dictionary<string, GenshinCharacterResponse> FallbackCharacters = new(StringComparer.OrdinalIgnoreCase)
    {
        ["diluc"] = new GenshinCharacterResponse
        {
            Name = "Diluc",
            Title = "The Dark Side of Dawn",
            Vision = "Pyro",
            Weapon = "Claymore",
            Rarity = 5,
            Description = "The tycoon of a winery empire in Mondstadt, unmatched in every possible way.",
            SkillTalents = new List<GenshinSkillTalent>
            {
                new() { Name = "Tempered Sword", Description = "Performs up to 4 consecutive strikes." },
                new() { Name = "Searing Onslaught", Description = "Performs a forward slash that deals Pyro damage." },
                new() { Name = "Dawn", Description = "Releases intense flames to knock back nearby opponents, dealing Pyro damage." }
            }
        },
        ["barbara"] = new GenshinCharacterResponse
        {
            Name = "Barbara",
            Title = "Shining Idol",
            Vision = "Hydro",
            Weapon = "Catalyst",
            Rarity = 4,
            Description = "Every citizen of Mondstadt adores Barbara. She is the Deaconess of the Church of Favonius.",
            SkillTalents = new List<GenshinSkillTalent>
            {
                new() { Name = "Whisper of Water", Description = "Performs up to 4 water splash attacks that deal Hydro damage." },
                new() { Name = "Let the Show Begin", Description = "Summons water droplets that heal nearby party members." },
                new() { Name = "Shining Miracle", Description = "Heals allies and regenerates a large amount of HP." }
            }
        },
        ["kaeya"] = new GenshinCharacterResponse
        {
            Name = "Kaeya",
            Title = "Frostwind Swordsman",
            Vision = "Cryo",
            Weapon = "Sword",
            Rarity = 4,
            Description = "An accomplished swordsman and a strategic thinker in the Knights of Favonius.",
            SkillTalents = new List<GenshinSkillTalent>
            {
                new() { Name = "Ceremonial Bladework", Description = "Performs up to 5 rapid strikes." },
                new() { Name = "Frostgnaw", Description = "Unleashes a frigid blast, dealing Cryo damage to opponents in front of Kaeya." }
            }
        }
    };

    private static readonly Dictionary<string, GenshinWeaponResponse> FallbackWeapons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["wolfs-gravestone"] = new GenshinWeaponResponse
        {
            Name = "Wolf's Gravestone",
            Type = "Claymore",
            Rarity = 5,
            BaseAttack = 46,
            SubStat = "ATK"
        },
        ["favonius-sword"] = new GenshinWeaponResponse
        {
            Name = "Favonius Sword",
            Type = "Sword",
            Rarity = 4,
            BaseAttack = 41,
            SubStat = "Energy Recharge"
        },
        ["thrilling-tales-of-dragon-slayers"] = new GenshinWeaponResponse
        {
            Name = "Thrilling Tales of Dragon Slayers",
            Type = "Catalyst",
            Rarity = 3,
            BaseAttack = 39,
            SubStat = "HP"
        }
    };

    public GenshinApiClient(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient
        {
            BaseAddress = new Uri("https://jmp.blue"),
            Timeout = TimeSpan.FromSeconds(5)
        };
    }

    public async Task<List<string>> GetCharacterIdsAsync()
    {
        try
        {
            string json = await _httpClient.GetStringAsync("characters");
            return JsonSerializer.Deserialize<List<string>>(json) ?? FallbackCharacters.Keys.ToList();
        }
        catch
        {
            return FallbackCharacters.Keys.ToList();
        }
    }

    public async Task<GenshinCharacterResponse?> GetCharacterAsync(string id)
    {
        string slug = id.Trim().ToLowerInvariant().Replace(' ', '-');
        try
        {
            string json = await _httpClient.GetStringAsync($"characters/{slug}");
            return JsonSerializer.Deserialize<GenshinCharacterResponse>(json);
        }
        catch
        {
            return FallbackCharacters.TryGetValue(slug, out GenshinCharacterResponse? cached) ? cached : null;
        }
    }

    public async Task<List<string>> GetWeaponIdsAsync()
    {
        try
        {
            string json = await _httpClient.GetStringAsync("weapons");
            return JsonSerializer.Deserialize<List<string>>(json) ?? FallbackWeapons.Keys.ToList();
        }
        catch
        {
            return FallbackWeapons.Keys.ToList();
        }
    }

    public async Task<GenshinWeaponResponse?> GetWeaponAsync(string id)
    {
        string slug = id.Trim().ToLowerInvariant().Replace(' ', '-');
        try
        {
            string json = await _httpClient.GetStringAsync($"weapons/{slug}");
            return JsonSerializer.Deserialize<GenshinWeaponResponse>(json);
        }
        catch
        {
            return FallbackWeapons.TryGetValue(slug, out GenshinWeaponResponse? cached) ? cached : null;
        }
    }
}
