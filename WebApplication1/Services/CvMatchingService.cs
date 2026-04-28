//using Microsoft.EntityFrameworkCore;
//using System.Text.Json;
//using System.Text.RegularExpressions;
//using WebApplication1.Interfaces;
//using WebApplication1.Models;
//using WebApplication1.Dto;
//using ParsedCvDto = WebApplication1.Model.ParsedCv;

//namespace WebApplication1.Services
//{
//    public class CvMatchingService : ICvMatchingService
//    {
//        private readonly IAiService _aiService;
//        private readonly CvService _cvService;
//        private readonly ImployContext _context;

//        public CvMatchingService(
//            IAiService aiService,
//            CvService cvService,
//            ImployContext context)
//        {
//            _aiService = aiService;
//            _cvService = cvService;
//            _context = context;
//        }

//        public async Task<List<CvMatchResult>> RankCvsAsync(
//            List<(string Name, string Text)> cvs,
//            int jobId)
//        {
//            // 🔥 1. جيب الجوب
//            var job = await _context.Jobs
//                .FirstOrDefaultAsync(x => x.Id == jobId);

//            if (job == null)
//                return new List<CvMatchResult>();

//            var jobDescription = Regex.Replace(job.Description ?? "", "<.*?>", "")
//                                      .Replace("\n", " ")
//                                      .Trim();

//            // 🔥 2. Parse + Quick Filter
//            var parsed = new List<(string Name, string Text, ParsedCvDto Parsed, int QuickScore)>();

//            foreach (var cv in cvs)
//            {
//                var parsedCv = await _cvService.ParseCvAsync(cv.Text);

//                int quickScore = CalculateQuickScore(parsedCv, jobDescription);

//                parsed.Add((cv.Name, cv.Text, parsedCv, quickScore));
//            }

//            // 🔥 3. Top 50
//            var top = parsed
//                .OrderByDescending(x => x.QuickScore)
//                .Take(50)
//                .ToList();

//            var semaphore = new SemaphoreSlim(5);

//            // 🔥 4. AI Parallel
//            var tasks = top.Select(async item =>
//            {
//                await semaphore.WaitAsync();

//                try
//                {
//                    var trimmedCv = item.Text.Length > 2000
//                        ? item.Text.Substring(0, 2000)
//                        : item.Text;

//                    var prompt = BuildPrompt(trimmedCv, jobDescription);

//                    var json = await _aiService.SendRawPromptAsync(prompt);

//                    var ai = JsonSerializer.Deserialize<AiRankingResult>(
//                        json,
//                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

//                    if (ai != null)
//                    {
//                        //return new CvMatchResult
//                        //{
//                        //    CvName = item.Name,
//                        //    SkillsMatch = ai.SkillsMatch,
//                        //    ExperienceMatch = ai.ExperienceMatch,
//                        //    DomainMatch = ai.DomainMatch,
//                        //    Score = ai.FinalScore,
//                        //    MatchLevel = ai.MatchLevel,
//                        //    MissingSkills = ai.MissingSkills ?? new List<string>(),
//                        //    Strengths = ai.Strengths ?? new List<string>(),
//                        //    Explanation = ai.Explanation
//                        //};
//                        var parsedCv = item.Parsed;

//                        // 💻 Code
//                        var skillsScore = CalculateSkillsMatch(parsedCv.Skills);
//                        var expScore = CalculateExperienceMatch(parsedCv.ExperienceYears);

//                        // 🤖 AI (domain only)
//                        var domainScore = ai?.DomainMatch ?? 0;

//                        // 🧠 Final
//                        var finalScore = skillsScore + expScore + domainScore;

//                        return new CvMatchResult
//                        {
//                            CvName = item.Name,

//                            Score = finalScore,

//                            MatchLevel = ai?.MatchLevel ?? "Low",

//                            MissingSkills = ai?.MissingSkills ?? new List<string>(),
//                            Strengths = ai?.Strengths ?? new List<string>(),
//                            Explanation = ai?.Explanation ?? "",

//                            SkillsMatch = skillsScore,
//                            ExperienceMatch = expScore,
//                            DomainMatch = domainScore
//                        };
//                    }

//                    return new CvMatchResult
//                    {
//                        CvName = item.Name,
//                        Score = 0,
//                        MatchLevel = "Low",
//                        MissingSkills = new List<string>(),
//                        Strengths = new List<string>(),
//                        Explanation = "AI parsing failed"
//                    };
//                }
//                finally
//                {
//                    semaphore.Release();
//                }
//            });

//            var results = await Task.WhenAll(tasks);

//            // 🔥 5. Sort
//            return results
//                .OrderByDescending(x => x.Score)
//                .ToList();
//        }

//        // -----------------------------
//        // ⚡ FAST FILTER
//        // -----------------------------
//        private int CalculateQuickScore(ParsedCvDto cv, string jobDescription)
//        {
//            int score = 0;

//            var jobSkills = ExtractSkillsFromJob(jobDescription);

//            foreach (var skill in jobSkills)
//            {
//                if (cv.Skills != null && cv.Skills.Any(s =>
//                    s.Equals(skill, StringComparison.OrdinalIgnoreCase)))
//                {
//                    score += 10;
//                }
//            }

//            if (cv.ExperienceYears >= 3)
//                score += 40;

//            return Math.Min(score, 100);
//        }

//        private List<string> ExtractSkillsFromJob(string job)
//        {
//            return job.Split(',')
//                      .Select(x => x.Trim().ToLower())
//                      .ToList();
//        }

//        // -----------------------------
//        //  AI PROMPT
//        // -----------------------------
//        private string BuildPrompt(string cvText, string jobDescription)
//        {
//            return $@"
//You are a Senior Technical Recruiter in Egypt.

//Evaluate CV vs Job and estimate salary.

//Return ONLY JSON:

//{{
// ""skillsMatch"": number (0-40),
//  ""experienceMatch"": number (0-30),
//  ""domainMatch"": number (0-30),
//  ""finalScore"": number (0-100),
//  ""matchLevel"": ""Low | Medium | High"",
//  ""missingSkills"": [],
//  ""strengths"": [],
//  ""explanation"": """"
//}}

//JOB:
//{jobDescription}

//CV:
//{cvText}
//";
//        }

//        // -----------------------------
//        // 🎯 SKILLS MATCH (from CV parsing)
//        // -----------------------------
//        private int CalculateSkillsMatch(List<string> cvSkills)
//        {
//            if (cvSkills == null || !cvSkills.Any())
//                return 0;

//            // كل skill = 5 points (max 40)
//            return Math.Min(cvSkills.Count * 5, 40);
//        }

//        // -----------------------------
//        // 🎯 EXPERIENCE MATCH
//        // -----------------------------
//        private int CalculateExperienceMatch(int? years)
//        {
//            if (!years.HasValue) return 0;

//            if (years >= 5) return 30;
//            if (years >= 3) return 20;
//            if (years >= 1) return 10;

//            return 5;
//        }
//    }
//}
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.RegularExpressions;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Dto;
using ParsedCvDto = WebApplication1.Model.ParsedCv;

namespace WebApplication1.Services
{
    public class CvMatchingService : ICvMatchingService
    {
        private readonly IAiService _aiService;
        private readonly CvService _cvService;
        private readonly ImployContext _context;

        public CvMatchingService(
            IAiService aiService,
            CvService cvService,
            ImployContext context)
        {
            _aiService = aiService;
            _cvService = cvService;
            _context = context;
        }

        public async Task<List<CvMatchResult>> RankCvsAsync(
            List<(string Name, string Text)> cvs,
            int jobId)
        {
            // 1️⃣ Get Job
            var job = await _context.Jobs
                .FirstOrDefaultAsync(x => x.Id == jobId);

            if (job == null)
                return new List<CvMatchResult>();

            var jobDescription = Clean(job.Description);

            // 2️⃣ Parse + Quick Score
            var parsed = new List<(string Name, string Text, ParsedCvDto Parsed, int QuickScore)>();

            foreach (var cv in cvs)
            {
                var parsedCv = await _cvService.ParseCvAsync(cv.Text);

                int quickScore = CalculateQuickScore(parsedCv, jobDescription);

                parsed.Add((cv.Name, cv.Text, parsedCv, quickScore));
            }

            // 3️⃣ Take Top 50
            var top = parsed
                .OrderByDescending(x => x.QuickScore)
                .Take(50)
                .ToList();

            var semaphore = new SemaphoreSlim(15);

            // 4️⃣ AI + Hybrid
            var tasks = top.Select(async item =>
            {
                await semaphore.WaitAsync();

                try
                {
                    var parsedCv = item.Parsed;

                    // Trim CV (token optimization)
                    var trimmedCv = item.Text.Length > 2000
                        ? item.Text.Substring(0, 2000)
                        : item.Text;

                    var prompt = BuildPrompt(trimmedCv, jobDescription);

                    var json = await _aiService.SendRawPromptAsync(prompt);

                    var ai = JsonSerializer.Deserialize<AiRankingResult>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var jobSkills = ExtractSkillsFromJob(jobDescription);
                    // 💻 Code scoring
                    var skillsScore = CalculateSkillsMatch(parsedCv.Skills, jobSkills);
                    var expScore = CalculateExperienceMatch(parsedCv.ExperienceYears);

                    // 🤖 AI domain
                    var domainScore = ai?.DomainMatch ?? 0;

                    // 🧠 Weighted Hybrid
                    var finalScore = (int)(
                        skillsScore * 0.4 +
                        expScore * 0.3 +
                        domainScore * 0.3
                    );

                    return new CvMatchResult
                    {
                        CvName = item.Name,

                        Score = finalScore,

                        SkillsMatch = skillsScore,
                        ExperienceMatch = expScore,
                        DomainMatch = domainScore,

                        MatchLevel = ai?.MatchLevel ?? "Low",

                        MissingSkills = ai?.MissingSkills ?? new List<string>(),
                        Strengths = ai?.Strengths ?? new List<string>(),
                        Explanation = ai?.Explanation ?? "AI fallback"
                    };
                }
                catch
                {
                    // 🔥 Smart fallback
                    return new CvMatchResult
                    {
                        CvName = item.Name,
                        Score = item.QuickScore,
                        MatchLevel = "Low",
                        MissingSkills = new List<string>(),
                        Strengths = new List<string>(),
                        Explanation = "AI failed, fallback to quick score"
                    };
                }
                finally
                {
                    semaphore.Release();
                }
            });

            var results = await Task.WhenAll(tasks);

            // 5️⃣ Final Sort
            return results
                .OrderByDescending(x => x.Score)
                .ToList();
        }

        // -----------------------------
        // 🧹 CLEAN HTML
        // -----------------------------
        private string Clean(string html)
        {
            return Regex.Replace(html ?? "", "<.*?>", "")
                .Replace("\n", " ")
                .Trim();
        }

        // -----------------------------
        // ⚡ QUICK FILTER
        // -----------------------------
        private int CalculateQuickScore(ParsedCvDto cv, string jobDescription)
        {
            int score = 0;

            var jobSkills = ExtractSkillsFromJob(jobDescription);

            foreach (var skill in jobSkills)
            {
                if (cv.Skills != null && cv.Skills.Any(s =>
                    s.Equals(skill, StringComparison.OrdinalIgnoreCase)))
                {
                    score += 10;
                }
            }

            if (cv.ExperienceYears >= 3)
                score += 40;

            return Math.Min(score, 100);
        }

        private List<string> ExtractSkillsFromJob(string job)
        {
            return job.Split(',')
                      .Select(x => x.Trim().ToLower())
                      .ToList();
        }

        // -----------------------------
        // 🤖 AI PROMPT (FIXED)
        // -----------------------------
        private string BuildPrompt(string cvText, string jobDescription)
        {
            return $@"
You are a Senior Technical Recruiter in Egypt.

IMPORTANT:
- Do NOT calculate skills or experience
- Only evaluate DOMAIN FIT

Return ONLY JSON:

{{
  ""domainMatch"": number,
  ""matchLevel"": ""Low | Medium | High"",
  ""missingSkills"": [],
  ""strengths"": [],
  ""explanation"": """"
}}

JOB:
{jobDescription}

CV:
{cvText}
";
        }

        // -----------------------------
        // 🎯 SKILLS MATCH
        // -----------------------------
        private int CalculateSkillsMatch(List<string> cvSkills, List<string> jobSkills)
        {
            if (cvSkills == null || jobSkills == null)
                return 0;

            int match = cvSkills.Count(s =>
                jobSkills.Any(j =>
                    j.Equals(s, StringComparison.OrdinalIgnoreCase)));

            double ratio = (double)match / jobSkills.Count;

            return (int)(ratio * 40);
        }

        // -----------------------------
        // 🎯 EXPERIENCE MATCH
        // -----------------------------
        private int CalculateExperienceMatch(int? years)
        {
            if (!years.HasValue) return 0;

            if (years >= 5) return 30;
            if (years >= 3) return 20;
            if (years >= 1) return 10;

            return 5;
        }
    }
}