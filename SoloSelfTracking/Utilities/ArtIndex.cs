using System.Text.Json;
using System.Text.Json.Serialization;
using SoloSelfTracking.Models;

namespace SoloSelfTracking.Utilities;

public static class ArtLocator
{
    private static readonly ArtIndex Index = LoadIndex();

    private static readonly Dictionary<string, DivinationCard>
        DivinationCards = LoadDivinationCards();

    private static ArtIndex LoadIndex()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot", "img", "item", "unique",
            "item-images.json");

        if (!File.Exists(path))
            return new ArtIndex();

        var json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<ArtIndex>(json)
            ?? new ArtIndex();
    }

    private static Dictionary<string, DivinationCard> LoadDivinationCards()
    {
        var cards = new Dictionary<string, DivinationCard>(
            StringComparer.OrdinalIgnoreCase);

        var path = Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot", "img", "item", "div",
            "cards.json");

        if (!File.Exists(path))
            return cards;

        var json = File.ReadAllText(path);

        var entries = JsonSerializer.Deserialize<
            List<DivinationCardIndexEntry>>(json);

        if (entries == null)
            return cards;

        foreach (var entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry.Name))
                continue;

            cards.TryAdd(
                entry.Name,
                new DivinationCard(
                    entry.Name,
                    entry.ArtSource ?? string.Empty,
                    entry.StackSize,
                    entry.Description,
                    entry.Weight ?? 0));
        }

        return cards;
    }

    public static string? GetUniqueImage(string itemName)
    {
        return Index.uniques.TryGetValue(itemName, out var path)
            ? path
            : null;
    }

    public static DivinationCard? GetDivinationCard(string cardName)
    {
        return DivinationCards.TryGetValue(cardName, out var card)
            ? card
            : null;
    }

    public static string? GetDivinationImage(string cardName)
    {
        return GetDivinationCard(cardName)?.IconUrl;
    }

    public static IReadOnlyCollection<DivinationCard> GetDivinationCards()
    {
        return DivinationCards.Values;
    }
}

public class ArtIndex
{
    public Dictionary<string, string> uniques { get; set; } = new();
}

public sealed class DivinationCardIndexEntry
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("stack_size")]
    public int StackSize { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("art_src")]
    public string? ArtSource { get; set; }

    [JsonPropertyName("weight")]
    public int? Weight { get; set; }
}