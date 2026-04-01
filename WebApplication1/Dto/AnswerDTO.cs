namespace WebApplication1.Dto
{
    public class SubmitAnswersRequest
    {
        public string JobTitle { get; set; }
        public List<QuestionAnswer> Answers { get; set; }
    }

    public class QuestionAnswer
    {
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
