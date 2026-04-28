using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using System.Text.Json;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Implementation
{
    public class JobRankingService : IJobRankingService
    {
        private readonly ImployContext _context;
        private readonly IAiService _aiService;

        public JobRankingService(ImployContext context, IAiService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        public async Task<List<JobRankingResult>> RankJob(int jobId)
        {
            var job = await _context.Jobs
                .Include(j => j.JobTitle)
                .FirstOrDefaultAsync(x => x.Id == jobId);

            if (job == null)
                return new List<JobRankingResult>();

            var applicants = await _context.JobApplicants
                .Where(x => x.JobId == jobId && !x.IsDeleted)
                .Include(x => x.User)
                .ToListAsync();

            // 🔥 FAST FILTER
            var scored = applicants.Select(a => new
            {
                Applicant = a,
                Score = QuickScore(a, job)
            });

            var top = scored
                .OrderByDescending(x => x.Score)
                .Take(20)
                .ToList();

            var semaphore = new SemaphoreSlim(5);

            var tasks = top.Select(async item =>
            {
                await semaphore.WaitAsync();

                try
                {
                    var candidateProfile = await BuildCandidateProfile(item.Applicant);
                    var prompt = BuildPrompt(candidateProfile, job);

                    var ai = await _aiService.SendRawPromptAsync(prompt);
                    var parsed = TryParse(ai);

                    var aiScore = parsed?.Score ?? 0;

                    // 🔥 Hybrid Score
                    var finalScore = (item.Score * 0.4) + (aiScore * 0.6);

                    return new JobRankingResult
                    {
                        UserId = item.Applicant.UserId,
                        QuickScore = item.Score,
                        AiScore = (int)finalScore, // 👈 النهائي
                        MatchLevel = parsed?.MatchLevel,
                        Explanation = parsed?.Explanation,
                        SalaryMin = parsed?.Salary?.MinEGP,
                        SalaryMax = parsed?.Salary?.MaxEGP
                    };
                }
                finally
                {
                    semaphore.Release();
                }
            });

            var results = await Task.WhenAll(tasks);

            return results
                .OrderByDescending(x => x.AiScore ?? 0)
                .ToList();
        }

        // -----------------------------
        // ⚡ FAST SCORE
        // -----------------------------
        private int QuickScore(JobApplicant a, Job job)
        {
            int score = 0;

            score += a.Percentage;

            if (job.MinOverAllExperience.HasValue)
                score += 20;

            return Math.Min(score, 100);
        }

        // -----------------------------
        // 👤 BUILD CANDIDATE PROFILE (REAL FROM DB)
        // -----------------------------
        private async Task<string> BuildCandidateProfile(JobApplicant applicant)
        {
            var user = applicant.User;

            var skills = await _context.UserSkills
                .Where(x => x.UserId == user.Id)
                .Select(x => x.Skill.NameEn)
                .ToListAsync();

            var projects = await _context.UserProjects
                .Include(x => x.Project)
                .Where(x => x.JobSeekerId == user.Id)
                .Select(x =>
                    (x.Project.ProjectName ?? "") + " - " +
                    (x.Project.ProjectDescription ?? ""))
                .ToListAsync();

            var experience = await _context.UserExperiences
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.CreatedOn)
                .Take(3)
                .Select(x => x.JobTitle.NameEn)
                .ToListAsync();

            return $@"
Skills:
{string.Join(", ", skills)}

Experience:
{string.Join(", ", experience)}

Projects:
{string.Join(", ", projects)}
";
        }

        // -----------------------------
        // 🤖 PROMPT
        // -----------------------------
        private string BuildPrompt(string candidate, Job job)
        {
            var cleanJob = Clean(job.Description);

            return $@"
You are a senior recruiter in Egypt.

Evaluate candidate vs job.

IMPORTANT:
- Do NOT assume job type
- Use job description strictly

Return JSON ONLY:

{{
  ""score"": number,
  ""matchLevel"": ""Low | Medium | High"",
  ""missingSkills"": [],
  ""strengths"": [],
  ""explanation"": """",
  ""salary"": {{
     ""level"": """",
     ""minEGP"": number,
     ""maxEGP"": number,
     ""reason"": """"
  }}
}}

JOB TITLE:
{job.JobTitle?.NameEn}

JOB DESCRIPTION:
{cleanJob}

CANDIDATE:
{candidate}
";
        }

        // -----------------------------
        // 🧹 CLEAN HTML
        // -----------------------------
        private string Clean(string html)
        {
            if (string.IsNullOrEmpty(html)) return "";

            return Regex.Replace(html, "<.*?>", "")
                        .Replace("\n", " ")
                        .Trim();
        }

        // -----------------------------
        // 🔄 PARSE AI RESPONSE
        // -----------------------------
        private MatchResult? TryParse(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<MatchResult>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch
            {
                return null;
            }
        }
    }

    // -----------------------------
    // 📦 AI RESULT MODEL
    // -----------------------------
    public class MatchResult
    {
        public int Score { get; set; }
        public string MatchLevel { get; set; }
        public List<string> MissingSkills { get; set; }
        public List<string> Strengths { get; set; }
        public string Explanation { get; set; }
        public SalaryResultMatch Salary { get; set; }
    }

    public class SalaryResultMatch
    {
        public string Level { get; set; }
        public int MinEGP { get; set; }
        public int MaxEGP { get; set; }
        public string Reason { get; set; }
    }

    // -----------------------------
    // 📊 FINAL OUTPUT
    // -----------------------------
    public class JobRankingResult
    {
        public int UserId { get; set; }
        public int QuickScore { get; set; }
        public int? AiScore { get; set; }
        public string MatchLevel { get; set; }
        public string Explanation { get; set; }
        public int? SalaryMin { get; set; }
        public int? SalaryMax { get; set; }
    }
}