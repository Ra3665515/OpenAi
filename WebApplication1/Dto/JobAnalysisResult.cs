namespace WebApplication1.Dto
{
    public class JobAnalysisResult
    {
        public string JobTitle { get; set; }
        public List<string> RequiredSkills { get; set; }
        public string ExperienceLevel { get; set; }
        public List<string> Keywords { get; set; }
    }
}
