using System.Text.Json.Serialization;

namespace WebApplication1.Model
{

    public class RankingResult
    {
        [JsonPropertyName("score")]
        public int Score { get; set; }

        [JsonPropertyName("matchLevel")]
        public string MatchLevel { get; set; }

        [JsonPropertyName("missingSkills")]
        public List<string> MissingSkills { get; set; }

        [JsonPropertyName("strongMatches")]
        public List<string> StrongMatches { get; set; }
    }
}
