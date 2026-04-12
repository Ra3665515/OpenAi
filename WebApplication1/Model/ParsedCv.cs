using System.Text.Json.Serialization;
using WebApplication1.Helper.Converters;

namespace WebApplication1.Model;

public class ParsedCv
{
    public List<string> Skills { get; set; }
    public List<string> JobTitles { get; set; }
    [JsonPropertyName("experienceYears")]
    [JsonConverter(typeof(SafeIntConverter))]
    public int? ExperienceYears { get; set; }

}
public class JobMatchResult
{
    public string JobTitle { get; set; }
    public string Company { get; set; }
    public int Score { get; set; }
    public List<string> MissingSkills { get; set; }
}