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

        Task<PresentationQuestionResponse> GenerateQuestionsFromContentAsync(string content);
        Task<string> EvaluateAnswersFromContentAsync(string content, List<QuestionAnswer> answers);
        Task<List<string>> SuggestSkillsAsync(string input);

        Task<string> SmartMatchAsync(string cv, List<Job> jobs);
        Task<string> GenerateCompanyJobsAsync(string company);

         Task<string> ImproveCvAsync(string cvText, List<string> suggestions);
        Task<string> ExplainImprovementAsync(string originalCv, string improvedCv);
        Task<EvaluateExplanationAsync> EvaluateExplanationAsync(string content);
        Task<string> ImproveSummary(string summary, List<string> suggestions);

        Task<List<string>> ImproveExperience(List<string> experience, List<string> suggestions);

        Task<List<string>> ImproveProjects(List<string> projects, List<string> suggestions);
        Task<List<string>> ImproveSkills(List<string> skills, List<string> suggestions);
        Task<string> ParseCvForImprovementAsync(string cvText);
        Task<string> RewriteCvCleanAsync(string cvText);
        Task<string> GenerateCvDiffAsync(string original, string improved);
        Task<string> CalculateCvScoreAsync(string cvText);
        Task<string> OptimizeForJobAsync(string cvText, string jobDescription);
        Task<string> InjectKeywordsAsync(string cvText, string jobDescription);
        Task<string> RankCvForJobAsync(string cvText, string jobDescription);
        Task<string> EstimateSalaryAsync(string cvText);
        Task<string> GenerateCareerRoadmapAsync(string cvText,string targetJob);
        Task<string> ExplainReadinessAsync(object data);
        Task<string> CompareWithMarket(string cvText, List<Job> jobs);
        Task<string> GenerateWeeklyPlan(string cvText, string jobDescription);
        Task<string> EvaluateSkillPriority(string skill, string jobDescription);
        Task<string> SendRawPromptAsync(string prompt);
        Task<string> AskCareerAdvisorAsync(string cvText,  string jobDescription,string question);
        Task<string> GenerateMarketJobsAsync(string role);
        Task<object> GeneratePersonaSimulation(string cv, string question);
        Task<float[]> GetEmbeddingAsync(string text);
        double CosineSimilarity(float[] a, float[] b);
    }

}
