using System.Text.Json;
using WebApplication1.Dto;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services
{
    public class CareerService
    {
        private readonly IAiService _aiService;

        public CareerService(IAiService aiService)
        {
            _aiService = aiService;
        }

        public async Task<ReadinessResult> GetReadiness(string cvText, string jobTitle)
        {
            var json = await _aiService.AnalyzeCvAsync(cvText);

            var cvAnalysis = JsonSerializer.Deserialize<CvAnalysisResult>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var explanation = await _aiService.ExplainReadinessAsync(cvAnalysis);

            return new ReadinessResult
            {
                CvScore = cvAnalysis?.Score ?? 0,
                ReadinessLevel = CalculateLevel(cvAnalysis?.Score ?? 0),
                Explanation = explanation
            };
        }

        public async Task<CareerSimulation> Simulate(string cvText, string targetRole)
        {
            var salary = JsonSerializer.Deserialize<SalaryResult>(
                await _aiService.EstimateSalaryAsync(cvText),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var roadmap = JsonSerializer.Deserialize<CareerRoadmapResult>(
                await _aiService.GenerateCareerRoadmapAsync(cvText, targetRole),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return new CareerSimulation
            {
                TargetRole = targetRole,
                Salary = salary,
                Roadmap = roadmap
            };
        }
        public async Task<string> GenerateWeeklyPlan(string cvText, string jobDescription)
        {
            return await _aiService.GenerateWeeklyPlan(cvText, jobDescription);
        }
        public async Task<List<SkillROI>> GetLearningROI(string cvText, string jobDescription)
        {
            var ranking = JsonSerializer.Deserialize<RankingResult>(
                await _aiService.RankCvForJobAsync(cvText, jobDescription),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var skills = ranking?.MissingSkills ?? new List<string>();

            var results = new List<SkillROI>();

            foreach (var skill in skills)
            {
                var json = await _aiService.EvaluateSkillPriority(skill, jobDescription);

                var priorityResult = JsonSerializer.Deserialize<SkillPriorityResult>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                results.Add(new SkillROI
                {
                    Skill = skill,
                    Priority = priorityResult?.Priority ?? "Medium",
                    Impact = "High"
                });
            }

            return results;
        }
        private string CalculateLevel(int score)
        {
            if (score < 50) return "Not Ready";
            if (score < 70) return "Needs Improvement";
            return "Ready";
        }

    }
}
