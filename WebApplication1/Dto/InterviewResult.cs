namespace WebApplication1.Dto
{
    using System.Text.Json.Serialization;

    public class InterviewResult
    {
        [JsonPropertyName("score")]
        public int Score { get; set; }

        [JsonPropertyName("feedback")]
        public List<string> Feedback { get; set; }

        [JsonPropertyName("suggestions")]
        public List<string> Suggestions { get; set; }
    }
}
