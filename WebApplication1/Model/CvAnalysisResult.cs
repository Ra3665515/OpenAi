namespace WebApplication1.Model
{
    public class CvAnalysisResult
    {
        public int Score { get; set; }
        public List<string> Strengths { get; set; }
        public List<string> Weaknesses { get; set; }
        public List<string> Suggestions { get; set; }
    }
    public class ScoreBreakdown
    {
        public int Skills { get; set; }
        public int Experience { get; set; }
        public int Projects { get; set; }
    }
}
