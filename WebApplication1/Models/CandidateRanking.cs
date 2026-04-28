namespace WebApplication1.Models
{
    public class CandidateRanking
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int UserId { get; set; }
        public string CvName { get; set; } // 🔥 جديد
        public int QuickScore { get; set; }
        public int AiScore { get; set; }
        public double FinalScore { get; set; }

        public string MatchLevel { get; set; }
        public string Explanation { get; set; }

        public string MissingSkillsJson { get; set; }
        public string StrengthsJson { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
