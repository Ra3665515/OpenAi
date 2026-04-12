using System.Text.Json;
using WebApplication1.Dto;
using WebApplication1.Helper;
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

        public async Task<CvImprovementResult> ImproveCv(string cvText)
        {
            // 🔥 step 1: analyze
            var analysis = await AnalyzeAsync(cvText);

            var suggestions = analysis?.Suggestions ?? new List<string>();

            // 🔥 step 2: improve
            var json = await _aiService.ImproveCvAsync(cvText, suggestions);

            Console.WriteLine("IMPROVED CV RAW:");
            Console.WriteLine(json);

            // حاول normal deserialize
            var result = JsonHelper.DeserializeSafe<CvImprovementResult>(json);

            if (result == null || result.Summary == null)
            {
                Console.WriteLine("⚠️ Falling back to smart extraction...");

                result = JsonHelper.ExtractCvImprovement(json);
            }

            return result ?? new CvImprovementResult();
        }


        //public async Task<(CvImprovementModel cv, byte[] pdf, string explanation)> ImproveFull(string cvText)
        //{
        //    //  parse 
        //    var parsed = await ParseForImprovement(cvText);

        //    // improve
        //    var improved = await ImproveCvStructured(parsed);

        //    // explanation
        //    var explanationJson = await _aiService.ExplainImprovementAsync(
        //        cvText,
        //        JsonSerializer.Serialize(improved)
        //    );

        //    var pdf = new CvPdfGenerator().Generate(improved);
        //    return (improved, pdf, explanationJson);
        //}
        public async Task<(CvImprovementModel cv, byte[] pdf, string explanation)> ImproveFull(string cvText)
        {
            var analysis = await AnalyzeAsync(cvText);
            var suggestions = analysis?.Suggestions ?? new List<string>();

            //  parse
            var parsed = await ParseForImprovement(cvText);

            // improve WITH suggestions
            var improved = await ImproveCvStructured(parsed, suggestions);

            // explanation
            var explanationJson = await _aiService.ExplainImprovementAsync(
                cvText,
                JsonSerializer.Serialize(improved)
            );

            var pdf = new CvPdfGenerator().Generate(improved);
            return (improved, pdf, explanationJson);
        }
        public async Task<CvImprovementModel> ImproveCvStructured(
            CvImprovementModel cv,
            List<string> suggestions
        )
        {
            var improvedSummary = await _aiService.ImproveSummary(cv.Summary, suggestions);

            var improvedExperience = await _aiService.ImproveExperience(cv.Experience, suggestions);

            var improvedProjects = await _aiService.ImproveProjects(cv.Projects, suggestions);

            var improvedSkills = await _aiService.ImproveSkills(cv.Skills, suggestions);
            var score = await _aiService.CalculateCvScoreAsync(
                JsonSerializer.Serialize(cv)
            );
            return new CvImprovementModel
            {
               
                Name = cv.Name,
                Title = cv.Title,
                Email = cv.Email,
                Phone = cv.Phone,
                Location = cv.Location,
                LinkedIn = cv.LinkedIn,
                Education = cv.Education,
                Projects = improvedProjects?.Any() == true ? improvedProjects : cv.Projects,
                Courses = cv.Courses,

               
                Summary = improvedSummary ?? cv.Summary,
                Experience = improvedExperience?.Any() == true ? improvedExperience : cv.Experience,
                Skills = improvedSkills?.Any() == true ? improvedSkills : cv.Skills,
                Score = score
            };
        }
        public async Task<object> FullCareerAnalysis(string cvText, string jobDescription)
        {
            var optimized = await _aiService.OptimizeForJobAsync(cvText, jobDescription);

            var injected = await _aiService.InjectKeywordsAsync(optimized, jobDescription);

            var rankingJson = await _aiService.RankCvForJobAsync(injected, jobDescription);
            var ranking = JsonSerializer.Deserialize<RankingResult>(
     rankingJson,
     new JsonSerializerOptions
     {
         PropertyNameCaseInsensitive = true
     });
            var missingSkills = ranking.MissingSkills?.Any() == true
    ? ranking.MissingSkills
    : new List<string> { "No major skill gaps detected " };
            var salaryJson = await _aiService.EstimateSalaryAsync(cvText);
            var salary = JsonHelper.DeserializeSafe<SalaryResult>(salaryJson);

            return new
            {
                improvedCv = injected,
                ranking,
                salary
            };
        }
        public async Task<(string improvedCv, string diff)> ImproveWithDiff(string cvText)
        {
            var improved = await _aiService.RewriteCvCleanAsync(cvText);

            var diff = await _aiService.GenerateCvDiffAsync(cvText, improved);

            return (improved, diff);
        }
        public async Task<CvImprovementModel> ParseForImprovement(string cvText)
        {
            var response = await _aiService.ParseCvForImprovementAsync(cvText);

            return JsonSerializer.Deserialize<CvImprovementModel>(response,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
        public async Task<CareerRoadmapResult> GenerateRoadmap(string cvText, string targetJob)
        {
            var json = await _aiService.GenerateCareerRoadmapAsync(cvText, targetJob);

            return JsonSerializer.Deserialize<CareerRoadmapResult>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
       }
  
}
