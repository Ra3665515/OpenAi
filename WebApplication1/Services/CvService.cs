using System.Text.Json;
using WebApplication1.Interfaces;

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
            var aiResponse = await _aiService.AnalyzeCvAsync(cvText);

            return JsonSerializer.Deserialize<CvAnalysisResult>(aiResponse);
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
