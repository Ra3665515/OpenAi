using System.Text.Json;
using System.Text.RegularExpressions;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class RankingPipelineService
    {
        private readonly IAiService _ai;

        public RankingPipelineService(IAiService ai)
        {
            _ai = ai;
        }

        // ============================================
        // 🔥 MAIN METHOD (STATELESS)
        public async Task<CandidateRanking?> ProcessSingleCv(
      int jobId,
      string cvText,
      string fileName,
      float[] jobEmbedding,
      string jobDesc)
        {
            if (string.IsNullOrWhiteSpace(cvText))
                return null;

            // 🔥 Smart Trim (start + end)
            var start = cvText.Length > 1200 ? cvText[..1200] : cvText;
            var end = cvText.Length > 800 ? cvText[^800..] : "";
            var trimmedCv = start + "\n\n" + end;

            float[] cvEmbedding;

            try
            {
                cvEmbedding = await _ai.GetEmbeddingAsync(trimmedCv);
            }
            catch
            {
                return Fallback(jobId, fileName);
            }

            var similarity = _ai.CosineSimilarity(jobEmbedding, cvEmbedding);

            //if (similarity < 0.35)
            //    return null;

            var semanticScore = similarity * 100;

            string json;

            try
            {
                var prompt = BuildBatchPrompt(jobDesc, new List<BatchCvItem>
        {
            new BatchCvItem
            {
                fileName = fileName,
                Text = trimmedCv,
                similarity = similarity
            }
        });

                json = await _ai.SendRawPromptAsync(prompt);
            }
            catch
            {
                return Fallback(jobId, fileName);
            }

            // ✅ FIX هنا
            AiResultBatch? parsed = null;

            try
            {
                var parsedList = JsonSerializer.Deserialize<List<AiResultBatch>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                parsed = parsedList?.FirstOrDefault();
            }
            catch
            {
                return Fallback(jobId, fileName);
            }

            if (parsed == null)
                return Fallback(jobId, fileName);

            var levelScore = CalculateLevelScore(parsed.JobLevel, parsed.CandidateLevel);

            var finalScore =
                (parsed.Score * 0.6) +
                (semanticScore * 0.2) +
                (levelScore * 0.2);

            return new CandidateRanking
            {
                JobId = jobId,
                UserId = 0,
                CvName = fileName,

                AiScore = parsed.Score,
                FinalScore = (int)Math.Round(finalScore),

                MatchLevel = parsed.MatchLevel ?? "Low",
                Explanation = parsed.Explanation ?? "",

                MissingSkillsJson = JsonSerializer.Serialize(parsed.MissingSkills ?? new List<string>()),
                StrengthsJson = JsonSerializer.Serialize(parsed.Strengths ?? new List<string>()),

                CreatedOn = DateTime.UtcNow
            };
        }

        private string BuildPrompt(string job, string cv)
        {
            return $@"
You are a Senior Recruiter.

Evaluate candidate vs job.

Rules:
- Be strict
- Do NOT assume experience
- Only use CV data

Return ONLY JSON:

{{
  ""score"": number,
  ""matchLevel"": ""Low | Medium | High"",
  ""candidateLevel"": ""Junior | Mid | Senior"",
  ""jobLevel"": ""Junior | Mid | Senior"",
  ""missingSkills"": [],
  ""strengths"": [],
  ""explanation"": """"
}}

JOB:
{job}

CANDIDATE CV:
{cv}
";
        }
        public async Task<List<CandidateRanking>> ProcessBatchCvs(
            int jobId,
            List<(string fileName, string cvText, double similarity)> cvs,
            float[] jobEmbedding,
            string jobDesc)
        {
            if (!cvs.Any())
                return new List<CandidateRanking>();
            var trimmedCvs = cvs.Select(x =>
            {
                var startLen = 1000;
                var endLen = 500;

                var start = x.cvText.Length > startLen ? x.cvText[..startLen] : x.cvText;
                var end = x.cvText.Length > endLen ? x.cvText[^endLen..] : "";

                return new BatchCvItem
                {
                    fileName = x.fileName,
                    Text = start + "\n\n" + end,
                    similarity = x.similarity
                };
            }).ToList();

            var prompt = BuildBatchPrompt(jobDesc, trimmedCvs);

            string json;

            try
            {
                json = await _ai.SendRawPromptAsync(prompt);
            }
            catch
            {
                return cvs.Select(x => Fallback(jobId, x.fileName)).ToList();
            }

            List<AiResultBatch>? parsed;

            try
            {
                parsed = JsonSerializer.Deserialize<List<AiResultBatch>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return cvs.Select(x => Fallback(jobId, x.fileName)).ToList();
            }

            if (parsed == null || parsed.Count == 0)
                return cvs.Select(x => Fallback(jobId, x.fileName)).ToList();


            //var results = new List<CandidateRanking>();

            //for (int i = 0; i < parsed.Count && i < trimmedCvs.Count; i++)
            //{
            //    var ai = parsed[i];
            //    var cv = trimmedCvs[i];

            //    var semanticScore = cv.similarity * 100;

            //    var levelScore = CalculateLevelScore(ai.JobLevel, ai.CandidateLevel);

            //    var finalScore =
            //        (ai.Score * 0.6) +
            //        (semanticScore * 0.2) +
            //        (levelScore * 0.2);

            //    results.Add(new CandidateRanking
            //    {
            //        JobId = jobId,
            //        CvName = cv.fileName,
            //        AiScore = ai.Score,
            //        FinalScore = (int)Math.Round(finalScore),
            //        MatchLevel = ai.MatchLevel ?? "Low",
            //        Explanation = ai.Explanation ?? "",
            //        MissingSkillsJson = JsonSerializer.Serialize(ai.MissingSkills ?? new List<string>()),
            //        StrengthsJson = JsonSerializer.Serialize(ai.Strengths ?? new List<string>()),
            //        CreatedOn = DateTime.UtcNow
            //    });
            //}
            var results = new List<CandidateRanking>();

            var cvMap = trimmedCvs.ToDictionary(x => x.fileName);

            foreach (var ai in parsed)
            {
                if (!cvMap.TryGetValue(ai.Id, out var cv))
                    continue;

                var semanticScore = cv.similarity * 100;

                var levelScore = CalculateLevelScore(ai.JobLevel, ai.CandidateLevel);

                var finalScore =
                    (ai.Score * 0.6) +
                    (semanticScore * 0.2) +
                    (levelScore * 0.2);

                results.Add(new CandidateRanking
                {
                    JobId = jobId,
                    CvName = cv.fileName,
                    AiScore = ai.Score,
                    FinalScore = (int)Math.Round(finalScore),
                    MatchLevel = ai.MatchLevel ?? "Low",
                    Explanation = ai.Explanation ?? "",
                    MissingSkillsJson = JsonSerializer.Serialize(ai.MissingSkills ?? new List<string>()),
                    StrengthsJson = JsonSerializer.Serialize(ai.Strengths ?? new List<string>()),
                    CreatedOn = DateTime.UtcNow
                });
            }
            var returnedIds = parsed.Select(x => x.Id).ToHashSet();

            foreach (var cv in trimmedCvs)
            {
                if (!returnedIds.Contains(cv.fileName))
                {
                    results.Add(Fallback(jobId, cv.fileName));
                }
            }

            return results;
        }
        private string BuildBatchPrompt(string job, List<BatchCvItem> cvs)
        {
            var cvsText = string.Join("\n\n---\n\n",
                cvs.Select((cv, i) => $@"
CV {i + 1} (id: {cv.fileName}):
{cv.Text}
"));

            return $@"You are an expert recruiter.

Your task is to evaluate each CV against the given job description.

----------------------------------------
IMPORTANT RULES:

1. DO NOT rely only on exact keyword matching.
2. You MUST infer equivalent or related skills when appropriate.
   - Example: similar tools, frameworks, or technologies should be considered relevant.
3. If a skill is clearly implied by experience or projects, count it as present.
4. Only mark a skill as missing if it is clearly absent, not just not explicitly mentioned.
5. Focus on real capability, not wording.

6. Evaluate based on:
   - Relevance of experience to the job
   - Matching skills and technologies
   - Seniority level alignment
   - Practical experience (projects, work)

7. Overqualified candidates:
   - Should still receive HIGH technical scores
   - Mention ""overqualified"" in explanation if applicable

8. Ignore:
   - Repeated content
   - Soft skills unless directly relevant
   - Generic statements

----------------------------------------
SCORING:

- 80–100 → Strong match
- 50–79 → Moderate match
- 0–49 → Weak match

----------------------------------------
OUTPUT FORMAT:

Return JSON ARRAY.
Each item MUST include the correct ""id"" matching the CV.

Example:

[
  {{
    ""id"": ""fileName.pdf"",
    ""score"": 85,
    ""matchLevel"": ""High"",
    ""candidateLevel"": ""Junior"",
    ""jobLevel"": ""Junior"",
    ""missingSkills"": [],
    ""strengths"": [],
    ""explanation"": ""Clear strong match with required skills""
  }}
]

----------------------------------------
JOB DESCRIPTION:
{job}

----------------------------------------
CVs:

{cvsText}
";
        }
        private string Clean(string html)
        {
            return Regex.Replace(html ?? "", "<.*?>", "")
                        .Replace("\n", " ")
                        .Trim();
        }

        // ============================================
        // 🔥 FALLBACK
        // ============================================
        private CandidateRanking Fallback(int jobId, string fileName)
        {
            return new CandidateRanking
            {
                JobId = jobId,
                UserId = 0,
                CvName = fileName,

                AiScore = 0,
                FinalScore = 0,
                MatchLevel = "Low",
                Explanation = "AI failed",

                MissingSkillsJson = "[]",
                StrengthsJson = "[]",

                CreatedOn = DateTime.UtcNow
            };
        }

        // ============================================
        // 🔥 LEVEL LOGIC
        // ============================================
        private int CalculateLevelScore(string jobLevel, string candidateLevel)
        {
            if (string.IsNullOrEmpty(jobLevel) || string.IsNullOrEmpty(candidateLevel))
                return 50;

            if (jobLevel == candidateLevel)
                return 100;

            if (jobLevel == "Junior" && candidateLevel == "Senior")
                return 40; // overqualified

            if (jobLevel == "Senior" && candidateLevel == "Junior")
                return 20; // underqualified

            return 60; // mid mismatch
        }
    }

    // ============================================
    // 🔥 AI RESPONSE MODEL
    // ============================================
    public class AiResultBatch
    {
        public string Id { get; set; }
        public int Score { get; set; }
        public string MatchLevel { get; set; }
        public string CandidateLevel { get; set; }
        public string JobLevel { get; set; }

        public List<string> MissingSkills { get; set; }
        public List<string> Strengths { get; set; }
        public string Explanation { get; set; }
    }
    public class BatchCvItem
    {
        public string fileName { get; set; }
        public string Text { get; set; }
        public double similarity { get; set; }
    }
    public class AiResult
    {
        public int Score { get; set; }
        public string MatchLevel { get; set; }
        public string CandidateLevel { get; set; }
        public string JobLevel { get; set; }

        public List<string> MissingSkills { get; set; }
        public List<string> Strengths { get; set; }
        public string Explanation { get; set; }
    }
}