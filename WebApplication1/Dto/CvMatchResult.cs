namespace WebApplication1.Dto
{
    public class CvMatchResult
    {
        public string CvName { get; set; } 
        public int Score { get; set; }
        public string MatchLevel { get; set; }
        public int SkillsMatch { get; set; }
        public int ExperienceMatch { get; set; }
        public int DomainMatch { get; set; }
        public List<string> MissingSkills { get; set; }
        public List<string> Strengths { get; set; }
        public string Explanation { get; set; }
    }
    public class AiRankingResult
    {
        public int SkillsMatch { get; set; }
        public int ExperienceMatch { get; set; }
        public int DomainMatch { get; set; }

        public int FinalScore { get; set; }

        public string MatchLevel { get; set; }

        public List<string> MissingSkills { get; set; }
        public List<string> Strengths { get; set; }

        public string Explanation { get; set; }
    }
}
