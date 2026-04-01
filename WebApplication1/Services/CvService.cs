using System.Text.Json;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services
{
    public class CvService
    {
        private readonly IAiService _aiService;

        public CvService(IAiService aiService)
        {
            _aiService = aiService;
        }

        public async Task<CvAnalysisResult> AnalyzeAsync(string cvText)
        {
            var aiResponse = await _aiService.AnalyzeCvFeedbackAsync(cvText);

            return JsonSerializer.Deserialize<CvAnalysisResult>(aiResponse,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        public async Task<ParsedCv> ParseCvAsync(string cvText)
        {
            var aiResponse = await _aiService.ParseCvStructuredAsync(cvText);

            return JsonSerializer.Deserialize<ParsedCv>(aiResponse,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
    }
    public class CvAnalysisResult
    {
        public int Score { get; set; }
        public List<string> Strengths { get; set; }
        public List<string> Weaknesses { get; set; }
        public List<string> Suggestions { get; set; }
    }
}
