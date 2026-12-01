using System.Text;
using Lab5.Characters;
using Lab5.Characters.Models;

namespace Lab5.CLI.Architecture;

public interface IRenderer<in T>
{
    string Render(T item);
}

public interface IRenderable<T>
{
    void SetRenderer(IRenderer<T> renderer);
    string Render();
}

public static class CliGraphic
{
    public static string DrawBanner(string title, int width = 56)
    {
        string border = new('=', width);
        return $"{border}\n  {title.ToUpperInvariant()}\n{border}";
    }

    public static string DrawProgressBar(int current, int max, int barWidth = 20)
    {
        int safeMax = Math.Max(1, max);
        double ratio = Math.Clamp((double)current / safeMax, 0.0, 1.0);
        int filled = (int)Math.Round(ratio * barWidth);
        return $"[{new string('#', filled)}{new string('-', barWidth - filled)}] {current}/{max}";
    }

    public static string DrawKeyValueRow(string key, string value, int keyWidth = 16)
    {
        return $"  {key.PadRight(keyWidth)} : {value}";
    }
}

public class CharacterCardRenderer : IRenderer<Character>
{
    private readonly IReadOnlyDictionary<string, string> _graphicsLinks;

    public CharacterCardRenderer(IReadOnlyDictionary<string, string>? graphicsLinks = null)
    {
        _graphicsLinks = graphicsLinks ?? new Dictionary<string, string>();
    }

    public string Render(Character character)
    {
        StringBuilder sb = new();
        sb.AppendLine(CliGraphic.DrawBanner($"Character Sheet: {character.Name}"));
        sb.AppendLine(CliGraphic.DrawKeyValueRow("ID", character.Id));
        sb.AppendLine(CliGraphic.DrawKeyValueRow("Health", CliGraphic.DrawProgressBar(character.CurrentHealth, character.TotalStats.Health)));
        sb.AppendLine(CliGraphic.DrawKeyValueRow("Armor", character.TotalStats.Armor.ToString()));
        sb.AppendLine(CliGraphic.DrawKeyValueRow("Attack Power", character.TotalStats.AttackPower.ToString()));

        string artUrl = _graphicsLinks.TryGetValue(character.Id, out string? savedUrl)
            ? savedUrl
            : $"https://jmp.blue{character.Name.Trim().ToLowerInvariant().Replace(' ', '-')}/card";
        sb.AppendLine(CliGraphic.DrawKeyValueRow("Graphics URL", artUrl));

        if (character.EquippedItems.Count > 0)
        {
            sb.AppendLine("  Equipped Items   :");
            foreach (EquipmentItem item in character.EquippedItems)
            {
                sb.AppendLine($"    * {item.Name} (+{item.BonusStats.Health} HP, +{item.BonusStats.Armor} ARM, +{item.BonusStats.AttackPower} ATK)");
            }
        }

        sb.Append(new string('=', 56));
        return sb.ToString();
    }
}
