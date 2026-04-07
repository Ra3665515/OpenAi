namespace WebApplication1.Model
{
    public class PresentationQuestionResponse
    {
        public List<string> Questions { get; set; }
        public EvaluationResult Evaluation { get; set; }
    }
    public class EvaluationResult
    {
        public int ContentScore { get; set; }
        public int PresentationScore { get; set; }
        public int TotalScore { get; set; }
        public List<string> Feedback { get; set; }
        public List<string> Suggestions { get; set; }
    }
    public class  EvaluateExplanationAsync
    {
        public int AccuracyScore { get; set; }
        public int DepthScore { get; set; }
        public int ClarityScore { get; set; }
        public int TotalScore { get; set; }
        public List<string> Feedback { get; set; }
        public List<string> Suggestions { get; set; }
    }

}
