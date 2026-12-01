namespace SoloSelfTracking.Models
{
    public class LadderRecord
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string League { get; set; } = string.Empty;
        public DateTime LastUpdate { get; set; }
        public List<string> OwnedUniques { get; set; } = new List<string>();
    }
}
