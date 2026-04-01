using WebApplication1.Dto;

namespace WebApplication1.Model
{
    public class PresentationAnswersRequest
    {
        public string Content { get; set; } 
        public List<QuestionAnswer> Answers { get; set; }
    }
}
