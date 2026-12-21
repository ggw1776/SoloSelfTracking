using System.Text.Json.Serialization;

namespace SoloSelfTracking.Models
{
    public class LadderItemTier
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("tier")]
        public int Tier { get; set; }
    }
}