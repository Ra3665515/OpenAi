using WebApplication1.Dto;
using WebApplication1.Model;

namespace WebApplication1.Interfaces
{
    public interface IAiService
    {
        Task<string> AnalyzeCvAsync(string cvText);
        Task<string> AnalyzeCvFeedbackAsync(string cvText);
        Task<string> ParseCvStructuredAsync(string cvText);
        Task<List<string>> GenerateQuestionsAsync(string jobTitle, string companyName);

        Task<InterviewResult> EvaluateAnswersAsync(string jobTitle, List<QuestionAnswer> answers);

        Task<List<string>> GenerateQuestionsFromContentAsync(string content);

        Task<string> EvaluateAnswersFromContentAsync(string content, List<QuestionAnswer> answers);
        Task<List<string>> SuggestSkillsAsync(string input);

        Task<string> SmartMatchAsync(string cv, List<Job> jobs);
        Task<string> GenerateCompanyJobsAsync(string company);
    }
}
