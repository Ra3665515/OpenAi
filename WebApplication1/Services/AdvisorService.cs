using System.Text.Json;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services
{
    public class AdvisorService
    {
        private readonly IAiService _aiService;

        public AdvisorService(IAiService aiService)
        {
            _aiService = aiService;
        }

        public async Task<AdvisorResponse> Ask( string cvText,   string jobDescription,  string question)
        {
            var json = await _aiService.AskCareerAdvisorAsync(
                cvText,
                jobDescription,
                question);

            var result = JsonSerializer.Deserialize<AdvisorResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return result ?? new AdvisorResponse();
        }
        public async Task<object> Analyze(string cvText, string question)
        {
            // 🔥 1. Validate input
            if (string.IsNullOrWhiteSpace(cvText) || string.IsNullOrWhiteSpace(question))
            {
                return new
                {
                    message = "Invalid input"
                };
            }

            // 🔥 2. Trim CV (important for performance)
            cvText = cvText.Length > 1000
                ? cvText.Substring(0, 1000)
                : cvText;

            // 🔥 3. Generate Persona Simulation
            var simulation = await _aiService.GeneratePersonaSimulation(
                cvText,
                question
            );

            // 🔥 4. Return clean response
            return new
            {
                simulation = simulation
            };
        }
    }
}
