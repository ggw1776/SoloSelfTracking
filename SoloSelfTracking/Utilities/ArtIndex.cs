using System.Text.Json;

namespace SoloSelfTracking.Utilities;

public static class ArtLocator
{
    private static readonly ArtIndex Index = LoadIndex();

    private static ArtIndex LoadIndex()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "wwwroot", "img", "item", "unique", "item-images.json");

        if (!File.Exists(path))
            return new ArtIndex();

        var json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<ArtIndex>(json) ?? new ArtIndex();
    }

    public static string? GetUniqueImage(string itemName)
    {
        return Index.uniques.TryGetValue(itemName, out var path) ? path : null;
    }
}

public class ArtIndex
{
    public Dictionary<string, string> uniques { get; set; } = new();
}