namespace WebApplication1.Models
{
    public class ParsedCv
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string SkillsJson { get; set; }
        public int ExperienceYears { get; set; }
    }
}
