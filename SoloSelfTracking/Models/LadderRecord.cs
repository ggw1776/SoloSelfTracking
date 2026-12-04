using System.Text.Json;

namespace SoloSelfTracking.Models
{
    public class LadderRecord
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string League { get; set; } = string.Empty;
        public DateTime LastUpdate { get; set; }
        public List<string> OwnedUniques { get; set; } = new List<string>();

        public static List<string> ExtractLeagues(JsonElement result)
        {
            var leagues = new List<string>();

            if (result.ValueKind == JsonValueKind.Array)
            {
                foreach (var entry in result.EnumerateArray())
                {
                    if (entry.ValueKind == JsonValueKind.String)
                    {
                        var value = entry.GetString();
                        if (!string.IsNullOrWhiteSpace(value))
                            leagues.Add(value);
                    }
                    else if (entry.ValueKind == JsonValueKind.Object)
                    {
                        var value = GetStringProperty(
                            entry,
                            "ladderIdentifier",
                            "identifier",
                            "league",
                            "name");

                        if (!string.IsNullOrWhiteSpace(value))
                            leagues.Add(value);
                    }
                }
            }

            return leagues.Distinct().OrderBy(x => x).ToList();
        }

        public static List<string> ExtractOwnership(JsonElement result)
        {
            var ownership = new List<string>();

            if (result.ValueKind == JsonValueKind.Array)
            {
                foreach (var entry in result.EnumerateArray())
                    AddEntry(ref ownership, entry);
            }
            else if (result.ValueKind != JsonValueKind.Null && result.ValueKind != JsonValueKind.Undefined)
            {
                AddEntry(ref ownership, result);
            }

            return ownership;
        }

        public static string? GetStringProperty(JsonElement element, params string[] propertyNames)
        {
            foreach (var propertyName in propertyNames)
            {
                if (element.TryGetProperty(propertyName, out var value) &&
                    value.ValueKind == JsonValueKind.String)
                {
                    return value.GetString();
                }
            }

            return null;
        }

        private static void AddEntry(ref List<string> ownership, JsonElement entry)
        {
            if (entry.ValueKind == JsonValueKind.String)
            {
                var value = entry.GetString();

                if (!string.IsNullOrWhiteSpace(value))
                    ownership.Add(value);

                return;
            }

            if (entry.ValueKind == JsonValueKind.Object)
            {
                if (entry.TryGetProperty("owned", out var owned) &&
                    owned.ValueKind == JsonValueKind.False)
                    return;

                if (entry.TryGetProperty("name", out var name) &&
                    name.ValueKind == JsonValueKind.String)
                {
                    var value = name.GetString();

                    if (entry.TryGetProperty("disambiguation", out var disambiguation) &&
                        disambiguation.ValueKind == JsonValueKind.String)
                        value = string.Format("{0} ({1})", value, disambiguation);


                        if (!string.IsNullOrWhiteSpace(value))
                            ownership.Add(value);

                    return;
                }
            }
            ownership.Add(entry.GetRawText());
        }
    }
}
