using System.Text.Json.Serialization;

namespace WebApplication1.Dto;

public class AiJobMatchResult
{
    [JsonPropertyName("jobTitle")]
    public string JobTitle { get; set; }

   
    public string Company { get; set; }
    public int Score { get; set; }

    public List<string> MissingSkills { get; set; }

    public string MatchExplanation { get; set; } // ليه مناسب
    public string CareerImpact { get; set; }     // هيفيدك ازاي
    public string Recommendation { get; set; }   // Apply / Not recommended
}