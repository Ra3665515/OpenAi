using Azure;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebApplication1.Dto;
using WebApplication1.Helper;
using WebApplication1.Interfaces;
using WebApplication1.Model;
using WebApplication1.Services;
using WebApplication1.Services.Options;
using static System.Net.WebRequestMethods;

namespace WebApplication1.Implementation
{
    public class OpenAiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAiOptions _options;


        public OpenAiService(HttpClient httpClient, IOptions<OpenAiOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        }
        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            var response = await _httpClient.PostAsJsonAsync("embeddings", new
            {
                model = "text-embedding-3-small",
                input = text
            });

            var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();

            return result.data[0].embedding;
        }
        public double CosineSimilarity(float[] a, float[] b)
        {
            double dot = 0;
            double magA = 0;
            double magB = 0;

            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                magA += a[i] * a[i];
                magB += b[i] * b[i];
            }

            return dot / (Math.Sqrt(magA) * Math.Sqrt(magB));
        }

        //public async Task<string> AnalyzeCvAsync(string cvText)
        //{
        //    cvText = TrimCv(cvText);

        //    var prompt = BuildCvPrompt(cvText);

        //    var request = new
        //    {
        //        model = _options.Model,
        //        messages = new[]
        //        {
        //        new { role = "user", content = prompt }
        //    }
        //    };

        //    var response = await _httpClient.PostAsJsonAsync("chat/completions", request);

        //    response.EnsureSuccessStatusCode();

        //    var result = await response.Content.ReadFromJsonAsync<dynamic>();

        //    return result.choices[0].message.content.ToString();
        //}
        public async Task<string> AnalyzeCvAsync(string cvText)
        {
            cvText = TrimCv(cvText);

            var prompt = BuildCvPrompt(cvText);

            var request = new
            {
                model = _options.Model,
                messages = new[]
                {
            new { role = "user", content = prompt }
        }
            };

            int maxRetries = 5;

            for (int i = 0; i < maxRetries; i++)
            {
                var response = await _httpClient.PostAsJsonAsync("chat/completions", request);

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, i + 1));
                    Console.WriteLine($"429 received. Retrying after {delay.TotalSeconds}s");

                    await Task.Delay(delay);
                    continue;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"OpenAI Error: {error}");
                }

                // var result = await response.Content.ReadFromJsonAsync<dynamic>();

                // return result.choices[0].message.content.ToString();
                var json = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<OpenAiResponse>(json);

                var content = result?.Choices?[0]?.Message?.Content;

                if (string.IsNullOrWhiteSpace(content))
                {
                    throw new Exception($"AI returned empty content 🚨 Full response: {json}");
                }

                //        return content;
                return CleanJson(content);
            }

            throw new Exception("Failed after retries ");
        }
        public async Task<string> AnalyzeCvFeedbackAsync(string cvText)
        {
            var prompt = $@"
You are a professional career coach.

Analyze this CV and provide feedback.

Return ONLY JSON:

{{
  ""score"": number (0-100),
  ""strengths"": [],
  ""weaknesses"": [],
  ""suggestions"": []
}}

CV:
{cvText}
";

            var response = await SendRequest(prompt);

            return CleanJson(response);
        }
        public async Task<string> ParseCvStructuredAsync(string cvText)
        {
            var prompt = $@"
You are a professional CV parser.

Extract structured data from this CV.

Return ONLY JSON:

{{
  ""skills"": [""string""],
  ""jobTitles"": [""string""],
  ""experienceYears"": number
}}

Rules:
- Extract ALL technical skills (important)
- Normalize skills (e.g., ASP.NET → .NET)
- Include variations (SQL Server = SQL)
- Do NOT miss obvious skills

CV:
{cvText}
";

            var response = await SendRequest(prompt);

            return CleanJson(response);
        }
        public async Task<string> ImproveCvAsync(string cvText, List<string> suggestions)
        {
            var prompt = $@"
You are a senior technical recruiter and CV optimizer.

Your task is NOT just rewriting — you MUST IMPROVE the CV.

========================================
CRITICAL IMPROVEMENT RULES
========================================
- Add measurable impact (numbers, %)
- Upgrade weak statements to strong achievements
- Make bullet points results-oriented
- Highlight real value (performance, scalability, impact)
- Remove generic phrases

========================================
BAD vs GOOD EXAMPLE
========================================
BAD:
Developed web applications using ASP.NET

GOOD:
Developed scalable ASP.NET applications improving system performance by 30%

========================================
OUTPUT FORMAT (STRICT JSON)
========================================
{{
  ""summary"": ""string"",
  ""experience"": [""strong achievement-based bullet points""],
  ""skills"": [""optimized and grouped skills""]
}}

========================================
CV:
{cvText}

========================================
SUGGESTIONS:
{string.Join("\n", suggestions)}
";
            var response = await SendRequest(prompt);

            return CleanJson(response);
        }

        public async Task<string> ExplainImprovementAsync(string originalCv, string improvedCv)
        {
            var prompt = $@"
You are a senior recruiter.

Compare ORIGINAL CV vs IMPROVED CV.

Explain:
- What was improved
- Why it was improved
- What impact it has

Return ONLY JSON:

[
  {{
    ""section"": ""experience | skills | summary"",
    ""before"": ""text"",
    ""after"": ""text"",
    ""reason"": ""why improved""
  }}
]

ORIGINAL:
{originalCv}

IMPROVED:
{improvedCv}
";

            return CleanJson(await SendRequest(prompt));
        }
        private string TrimCv(string cvText)
        {
            if (string.IsNullOrEmpty(cvText))
                return cvText;
            return cvText.Length > 1500
                ? cvText.Substring(0, 1500)
                : cvText;
        }

        //        private string BuildCvPrompt(string cvText)
        //        {
        //            return $@"
        //You are a senior HR system.

        //Extract structured data from this CV.

        //Return JSON:

        //{{
        //  ""skills"": [],
        //  ""jobTitles"": [],
        //  ""experienceYears"": number,
        //""score"": number,
        //        //  ""strengths"": [],
        //        // ""weaknesses"": [],
        //        //  ""suggestions"": []
        //}}

        //CV:
        //{cvText}
        //";
        //        }
        //        private string BuildCvPrompt(string cvText)
        //        {
        //            return $@"
        //You are a professional CV parser.

        //Extract structured data from this CV.

        //Return ONLY valid JSON:

        //{{
        //  ""skills"": [],
        //  ""jobTitles"": [],
        //  ""experienceYears"": number
        //}}

        //Rules:
        //- skills must be technical and professional
        //- jobTitles must be real roles
        //- experienceYears must be total experience

        //CV:
        //{cvText}
        //";
        //        }
        private string BuildCvPrompt(string cvText)
        {
            return $@"
You are a strict senior technical recruiter and HR analyst.

Your task is to evaluate this CV objectively and return a professional assessment.

========================
SCORING CRITERIA (STRICT)
========================
Score must be calculated as follows:

1) Skills Match (50%)
2) Experience (30%)
3) Project Quality (20%)

========================
IMPORTANT (VERY STRICT)
========================
You MUST return score breakdown EXACTLY like this:

""scoreBreakdown"": {{
  ""skills"": number (0-50),
  ""experience"": number (0-30),
  ""projects"": number (0-20)
}}

- Total score MUST equal:
  skills + experience + projects

========================
STRICT RULES
========================
- Score must be INTEGER (0 → 100)
- Be critical, not generous
- DO NOT skip scoreBreakdown
- DO NOT rename fields
- DO NOT return extra text

========================
OUTPUT FORMAT (STRICT JSON ONLY)
========================
{{
  ""score"": number,
  ""scoreBreakdown"": {{
    ""skills"": number,
    ""experience"": number,
    ""projects"": number
  }},
  ""strengths"": [""string""],
  ""weaknesses"": [""string""],
  ""suggestions"": [""string""]
}}

========================
GUIDELINES
========================
- strengths: specific technical points
- weaknesses: real gaps
- suggestions: actionable improvements
- Avoid generic phrases

========================
CV:
========================
{cvText}
";
        }
        public async Task<List<string>> GenerateQuestionsAsync(string jobTitle, string companyName)
        {
            var prompt = $@"
You are a senior interviewer.

Generate exactly 10 interview questions for a {jobTitle} position at {companyName}.

Rules:
- Questions must be relevant to the role and company context
- No explanations
- Return ONLY valid JSON array of strings

Example:
[
  ""Question 1"",
  ""Question 2""
]
";

            var response = await SendRequest(prompt);

            if (string.IsNullOrWhiteSpace(response))
                throw new Exception("AI returned empty response ");

            response = CleanJson(response);

            if (string.IsNullOrWhiteSpace(response))
                throw new Exception("AI returned empty or invalid JSON ");

            try
            {
                return JsonSerializer.Deserialize<List<string>>(
                    response,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAILED RESPONSE:");
                Console.WriteLine(response);

                throw new Exception($"Failed to parse AI response: {response}", ex);
            }
        }
        public async Task<InterviewResult> EvaluateAnswersAsync(string jobTitle, List<QuestionAnswer> answers)
        {
            var formattedAnswers = string.Join("\n\n", answers.Select(a =>
                $"Question: {a.Question}\nAnswer: {a.Answer}"));

            var prompt = $@"
You are a senior interviewer.

Evaluate this candidate for {jobTitle}.

Answers:
{formattedAnswers}

Return JSON:
{{
  ""score"": number (0-100),
  ""feedback"": [],
  ""suggestions"": []
}}
";

            var response = await SendRequest(prompt);

            response = CleanJson(response);

            if (string.IsNullOrWhiteSpace(response))
                throw new Exception("AI returned empty JSON 🚨");

            try
            {
                return JsonSerializer.Deserialize<InterviewResult>(
                    response,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch (Exception ex)
            {

                Console.WriteLine("DESERIALIZATION ERROR:");
                Console.WriteLine(response);
                Console.WriteLine(ex.Message);

                return new InterviewResult
                {
                    Score = 0,
                    Feedback = new List<string> { "AI response parsing failed" },
                    Suggestions = new List<string>()
                };
            }
        }
        private async Task<string> SendRequest(string prompt)
        {
            var request = new
            {
                model = _options.Model,
                messages = new[]
                {
            new { role = "user", content = prompt }
        }
            };
            
            var response = await _httpClient.PostAsJsonAsync("chat/completions", request);

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"OpenAI Error: {json}");
            }

            var result = JsonSerializer.Deserialize<OpenAiResponse>(json);

            if (result?.Choices == null || !result.Choices.Any())
            {
                throw new Exception($"Invalid AI response: {json}");
            }

            var content = result?.Choices?[0]?.Message?.Content;

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new Exception($"AI returned empty content. Full response: {json}");
            }

            return content;
        }
        //private string CleanJson(string content)
        //{
        //    return content
        //        .Replace("```json", "")
        //        .Replace("```", "")
        //        .Trim();
        //}
        private string CleanJson(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return content;

            content = content.Replace("```json", "")
                             .Replace("```", "")
                             .Trim();

            // لو already valid JSON object
            if (content.StartsWith("{") && content.EndsWith("}"))
                return content;

            // حاول تستخرج أول JSON object صحيح
            int firstBrace = content.IndexOf('{');
            int lastBrace = content.LastIndexOf('}');

            if (firstBrace >= 0 && lastBrace > firstBrace)
            {
                return content.Substring(firstBrace, lastBrace - firstBrace + 1);
            }

            throw new Exception("Failed to extract valid JSON 🚨");
        }
        #region presentation
        public async Task<PresentationQuestionResponse> GenerateQuestionsFromContentAsync(string content)
        {
            content = TrimContent(content);

            var prompt = $@"
You are a professional trainer and presentation evaluator.

Based ONLY on the content below:
1) Generate exactly 10 questions
2) Evaluate the presentation quality

Content:
{content}

Evaluation criteria:
- Content quality (accuracy, depth)
- Presentation quality (clarity, structure, readability)

Rules:
- Questions must be strictly from the content
- No explanations
- No extra text
- Return ONLY JSON

Return format:
{{
  ""questions"": [
    ""Question 1"",
    ""Question 2""
  ],
  ""evaluation"": {{
    ""contentScore"": number (0-100),
    ""presentationScore"": number (0-100),
    ""totalScore"": number (0-100),
    ""feedback"": [],
    ""suggestions"": []
  }}
}}
";
            var response = await SendRequest(prompt);

            response = CleanJson(response);

            if (string.IsNullOrWhiteSpace(response))
                throw new Exception("AI returned empty or invalid JSON ");

            var result = JsonSerializer.Deserialize<PresentationQuestionResponse>(
                response,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return result;
        }
        public async Task<EvaluateExplanationAsync> EvaluateExplanationAsync(string content)
        {
            content = TrimContent(content);

            var prompt = $@"
You are a strict evaluator.

Evaluate the explanation based ONLY on the content below.

Content:
{content}

Evaluation criteria:
- Technical accuracy
- Depth of understanding
- Clarity
- Logical flow

Rules:
- Be strict
- No extra text
- Return ONLY JSON

{{
  ""accuracyScore"": number (0-100),
  ""depthScore"": number (0-100),
  ""clarityScore"": number (0-100),
  ""totalScore"": number (0-100),
  ""feedback"": [],
  ""suggestions"": []
}}
";

            var response = await SendRequest(prompt);

            response = CleanJson(response);

            var result = JsonSerializer.Deserialize<EvaluateExplanationAsync>(
                response,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (result == null)
                throw new Exception("Invalid AI response ");

            return result;
        }
        public async Task<string> EvaluateAnswersFromContentAsync(string content, List<QuestionAnswer> answers)
        {
            content = TrimContent(content);

            var formatted = string.Join("\n\n", answers.Select(a =>
                $"Question: {a.Question}\nAnswer: {a.Answer}"));

            var prompt = $@"
You are a strict evaluator.

Based ONLY on the content below, evaluate the answers.

Content:
{content}

Answers:
{formatted}

Rules:
- Evaluate strictly based on content
- Penalize wrong or unrelated answers

Return ONLY JSON:
{{
  ""score"": number (0-100),
  ""feedback"": [],
  ""suggestions"": []
}}
";

            var response = await SendRequest(prompt);

            return CleanJson(response);
        }
        private string TrimContent(string content)
        {
            return content.Length > 1000
                ? content.Substring(0, 1000)
                : content;
        }
        #endregion
        public async Task<List<string>> SuggestSkillsAsync(string input)
        {
            var prompt = $@"
You are an expert career assistant.

User is typing a skill: '{input}'

Suggest up to 8 relevant professional skills.

Rules:
- Return ONLY JSON array
- No explanation
- Skills must be real and commonly used
- Avoid duplicates

Example:
[
  ""Java"",
  ""Java Spring Boot"",
  ""Java Microservices""
]
";

            var response = await SendRequest(prompt);

            response = CleanJson(response);

            if (string.IsNullOrWhiteSpace(response))
                throw new Exception("AI returned empty suggestions 🚨");

            return JsonSerializer.Deserialize<List<string>>(response);
        }
        #region matching job
        public List<JobMatchResult> MatchJobs(ParsedCv cv, List<Job> jobs)
        {
            var results = new List<JobMatchResult>();

            foreach (var job in jobs)
            {
                int score = 0;
                var missingSkills = new List<string>();

                // Skill Matching
                foreach (var skill in job.RequiredSkills)
                {
                    if (cv.Skills.Any(s => s.Equals(skill, StringComparison.OrdinalIgnoreCase)))
                        score += 10;
                    else
                        missingSkills.Add(skill);
                }

                // Experience Matching
                if (cv.ExperienceYears >= job.MinExperience)
                    score += 20;

                results.Add(new JobMatchResult
                {
                    JobTitle = job.Title,
                    Company = job.Company,
                    Score = Math.Min(score, 100),
                    MissingSkills = missingSkills
                });
            }

            return results.OrderByDescending(r => r.Score).ToList();
        }
        public async Task<string> SmartMatchAsync(string cv, List<Job> jobs)
        {
            var jobsJson = JsonSerializer.Serialize(jobs);

            var prompt = $@"
You are a strict senior technical recruiter and career advisor.

Your task is to evaluate how well a candidate's CV matches each job.

You MUST return ONLY valid JSON array. No explanation, no text outside JSON.

========================================
EVALUATION CRITERIA (IMPORTANT)
========================================
Score (0-100) must be calculated based on:
- Skills match (50%)
- Experience relevance (30%)
- Job title alignment (20%)

========================================
RULES (STRICT)
========================================
- NEVER return null values
- score MUST be an integer number (no quotes, no decimals)
- Example: ""score"": 75
- DO NOT return ""score"": ""75""
- DO NOT return floating numbers like 75.5
- If data is missing, use empty string """" or empty array []
- Score MUST NOT be 0 unless completely irrelevant
- Score MUST be realistic (avoid always high scores)
- missingSkills MUST contain only missing required skills
- matchExplanation MUST explain WHY the score is given
- careerImpact MUST explain how this job affects the candidate's career
- recommendation MUST be one of:
  ""Apply"", ""Consider"", ""Not Recommended""

========================================
OUTPUT FORMAT (STRICT)
========================================
[
  {{
    ""jobTitle"": ""string"",
    ""company"": ""string"",
    ""score"": number,
    ""missingSkills"": [""string""],
    ""matchExplanation"": ""string"",
    ""careerImpact"": ""string"",
    ""recommendation"": ""Apply | Consider | Not Recommended""
  }}
]

========================================
EXAMPLE
========================================
[
  {{
    ""jobTitle"": ""QA Automation Engineer"",
    ""company"": ""Vodafone"",
    ""score"": 75,
    ""missingSkills"": [""Appium""],
    ""matchExplanation"": ""Candidate has strong Selenium experience but lacks mobile automation skills"",
    ""careerImpact"": ""This role will improve mobile automation and test architecture skills"",
    ""recommendation"": ""Apply""
  }}
]

========================================
INPUT DATA
========================================

Candidate Profile (structured JSON):
{cv}

Jobs:
{jobsJson}

========================================
FINAL INSTRUCTION
========================================
Return ONLY the JSON array. No markdown, no backticks, no explanation.
";
            var response = await SendRequest(prompt);

            return CleanJsonArray(response);
        }
        private string CleanJsonArray(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return content;

            content = content.Replace("```json", "")
                             .Replace("```", "")
                             .Trim();

            int start = content.IndexOf('[');
            int end = content.LastIndexOf(']');

            if (start == -1 || end == -1)
                throw new Exception("Invalid JSON array");

            return content.Substring(start, end - start + 1).Trim();
        }
        public async Task<string> GenerateCompanyJobsAsync(string company)
        {
            var prompt = $@"
You are a job market expert.

Generate realistic job roles for the company: {company}

Return JSON:

[
  {{
    ""title"": """",
    ""requiredSkills"": [],
    ""minExperience"": number
  }}
]

Rules:
- Jobs must be realistic for this company
- Include tech stack if relevant
- Max 5 jobs
";
            var response = await SendRequest(prompt);
            return CleanJson(response);
        }
        public async Task<string> GenerateMarketJobsAsync(string role)
        {
            var prompt = $@"
You are a job market expert.

Generate a LARGE realistic dataset of jobs for this role: {role}

========================================
REQUIREMENTS
========================================
- Generate 10 to 15 jobs
- Mix levels: Junior, Mid, Senior
- Vary companies (startups, corporates, outsourcing)
- Vary tech stacks
- Include modern AND legacy roles
- Include good AND bad jobs (important)

========================================
RETURN JSON ONLY
========================================
[
  {{
    ""title"": ""string"",
    ""company"": ""string"",
    ""requiredSkills"": [""string""],
    ""minExperience"": number
  }}
]

========================================
IMPORTANT
========================================
- Make jobs realistic
- Include variety (CI/CD, cloud, legacy, manual, automation)
- DO NOT repeat same job
";
            var response = await SendRequest(prompt);

            return CleanJsonArray(response);
        }
        #endregion

        #region improvment
        public async Task<string> ImproveSummary(string summary, List<string> suggestions)
        {
            var prompt = $@"
Improve this CV summary to be more professional and ATS-friendly.

Rules:
- Keep it short (3-4 lines)
- Do NOT add fake info
- Do NOT change meaning
- Return only text

Suggestions:
{string.Join("\n", suggestions)}

Summary:
{summary}
";

            return await SendRequest(prompt);
        }
        public async Task<List<string>> ImproveExperience(List<string> experience, List<string> suggestions)
        {
            var prompt = $@"
You are a Senior QA Technical Recruiter and ATS optimization expert.

Your task is to rewrite experience bullet points to meet real hiring standards.

========================================
STRICT RULES
========================================
- Keep SAME meaning (NO fake info)
- Do NOT add numbers, metrics, or tools not mentioned
- Use strong action verbs (Designed, Executed, Validated, Automated)
- Make each bullet:
  → Action + What + How (tool if exists)
- Max 1–2 lines per bullet
- Remove weak words (helped, worked on, participated)

========================================
OUTPUT FORMAT (STRICT JSON)
========================================
[
  ""bullet point 1"",
  ""bullet point 2""
]

========================================
SUGGESTIONS (apply only if relevant)
========================================
{string.Join("\n", suggestions)}

========================================
EXPERIENCE INPUT
========================================
{string.Join("\n", experience)}
";

            var response = await SendRequest(prompt);

            return JsonHelper.DeserializeListSafe<string>(response);
        }
        public async Task<List<string>> ImproveSkills(List<string> skills, List<string> suggestions)
        {
            var prompt = $@"
Organize and improve these skills.

Rules:
- Group related skills
- Remove duplicates
- Keep same technologies
- Apply suggestions if relevant
- Return ONLY JSON array

Suggestions:
{string.Join("\n", suggestions)}

Skills:
{string.Join(",", skills)}
";

            var response = await SendRequest(prompt);

            return JsonHelper.DeserializeListSafe<string>(response);
        }
        public async Task<List<string>> ImproveProjects(List<string> projects, List<string> suggestions)
        {
            var prompt = $@"
Improve these project descriptions.

Rules:
- Keep same meaning
- Make them professional
- Highlight technologies used
- DO NOT add fake data
- Apply suggestions if relevant
- Return ONLY JSON array

Suggestions:
{string.Join("\n", suggestions)}

Projects:
{string.Join("\n", projects)}
";

            var response = await SendRequest(prompt);

            return JsonHelper.DeserializeListSafe<string>(response);
        }
        public async Task<string> ParseCvForImprovementAsync(string cvText)
        {
            var prompt = $@"
You are a professional CV parser.

Extract FULL CV data.

Return ONLY JSON:

{{
  ""name"": ""string"",
  ""title"": ""string"",
  ""email"": ""string"",
  ""phone"": ""string"",
  ""location"": ""string"",
  ""summary"": ""string"",
  ""experience"": [""string""],
  ""skills"": [""string""],
  ""education"": [""string""],
  ""projects"": [""string""],
  ""courses"": [""string""]
}}

Rules:
- Extract ALL sections from CV
- Do NOT skip any section
- If section missing → return empty array
- Do NOT return null
- Keep text clean

CV:
{cvText}
";
            var response = await SendRequest(prompt);

            return CleanJson(response);
        }
        public async Task<string> RewriteCvCleanAsync(string cvText)
        {
            var prompt = $@"
You are a senior technical recruiter.

Rewrite this CV to be more professional and ATS-friendly.

========================================
RULES (VERY IMPORTANT)
========================================
- Keep SAME structure (Summary, Experience, Skills)
- DO NOT add fake numbers or percentages
- DO NOT exaggerate
- Improve wording and clarity
- Make it strong and professional
- Keep all information realistic
- DO NOT return JSON
- Return clean formatted text

========================================
CV:
{cvText}
";

            return await SendRequest(prompt);
        }
        public async Task<string> GenerateCvDiffAsync(string original, string improved)
        {
            var prompt = $@"
You are a senior recruiter.

Compare ORIGINAL CV vs IMPROVED CV.

Return clean structured explanation (NOT JSON).

========================================
FORMAT
========================================

Summary:
Before: ...
After: ...
Why: ...

Experience:
Before: ...
After: ...
Why: ...

Skills:
Before: ...
After: ...
Why: ...

========================================

ORIGINAL:
{original}

IMPROVED:
{improved}
";

            return await SendRequest(prompt);
        }

        public async Task<string> CalculateCvScoreAsync(string cvText)
        {
            var prompt = $@"
You are an ATS system.

Evaluate this CV.

Return ONLY JSON:

{{
  ""score"": number,
  ""strengths"": [],
  ""weaknesses"": [],
  ""missingKeywords"": []
}}

Rules:
- Score from 0 to 100
- Be strict
- Identify missing important keywords

CV:
{cvText}
";

            return CleanJson(await SendRequest(prompt));
        }
        #endregion
        #region CV Optimization
        public async Task<string> OptimizeForJobAsync(string cvText, string jobDescription)
        {
            var prompt = $@"
You are an expert recruiter.

Optimize this CV for the given job description.

Rules:
- Align CV with job requirements
- Highlight relevant skills
- DO NOT add fake experience
- Improve keywords for ATS
- Keep original meaning
- Return clean text (NOT JSON)

JOB DESCRIPTION:
{jobDescription}

CV:
{cvText}
";

            return await SendRequest(prompt);
        }

        public async Task<string> InjectKeywordsAsync(string cvText, string jobDescription)
        {
            var prompt = $@"
Improve this CV by naturally adding missing keywords from job description.

Rules:
- Add keywords naturally (NOT stuffing)
- Keep readability
- Do NOT fake experience
- Return clean text

JOB DESCRIPTION:
{jobDescription}

CV:
{cvText}
";

            return await SendRequest(prompt);
        }

        public async Task<string> RankCvForJobAsync(string cvText, string jobDescription)
        {

            var prompt = $@"
You are a strict ATS system and senior technical recruiter.

Your job is to evaluate how well a candidate's CV matches a job description.

========================================
EVALUATION CRITERIA (STRICT SCORING)
========================================

You MUST calculate score using EXACT breakdown:

1) Core Domain Match (40 points)
- Same field → high score
- Related field → medium
- Different field → LOW (0–15 MAX)

2) Technical Skills Match (30 points)
- Matching required tools and technologies
- Missing core tools → MAX 15

3) Experience Relevance (20 points)
- Direct relevant experience → high
- Indirect → medium
- Irrelevant → low

4) Transferable Skills (10 points)
- General skills (SQL, APIs, Git, etc.)

========================================
CRITICAL ENFORCEMENT RULES
========================================

- Total Score MUST = sum of all sections
- Score MUST be integer (0–100)

- If domain mismatch (e.g. Backend vs Data Analysis):
  → domain score MUST be <= 15

- If core tools are missing:
  → technical score MUST be <= 15

- DO NOT give high scores for generic skills

- Backend development is NOT equivalent to Data Analysis
- SQL alone is NOT enough for high score

- MissingSkills MUST include important missing tools for the job
- DO NOT return empty MissingSkills if important tools are missing

========================================
EXAMPLE (IMPORTANT - FOLLOW THIS LOGIC)
========================================

Backend Developer CV vs Data Analyst Job:

Domain: 10/40
Technical: 10/30 (only SQL matched)
Experience: 10/20
Transferable: 8/10

Total Score = 38
MatchLevel = Low

========================================
MATCH LEVEL RULES
========================================

- 0–40 → Low
- 41–70 → Medium
- 71–100 → High

========================================
OUTPUT FORMAT (STRICT JSON ONLY)
========================================

{{
  ""Score"": 0,
  ""MatchLevel"": ""Low"",
  ""ScoreBreakdown"": {{
    ""domain"": 0,
    ""technical"": 0,
    ""experience"": 0,
    ""transferable"": 0
  }},
  ""MissingSkills"": [],
  ""StrongMatches"": []
}}

========================================
STRICT OUTPUT RULES
========================================

- Return ONLY valid JSON
- Do NOT add explanation or text outside JSON
- Do NOT use markdown
- NEVER return null
- If no missing skills → return []
- All fields MUST exist

========================================
JOB DESCRIPTION:
{jobDescription}

CV:
{cvText}
";
            return CleanJson(await SendRequest(prompt));
            }
        public async Task<string> EstimateSalaryAsync(string cvText)
        {
            var prompt = $@"
You are a tech recruiter familiar with the Egyptian job market.

Estimate a realistic salary range for this candidate.

========================================
IMPORTANT RULES
========================================
- Do NOT use fixed salary ranges
- Dynamically estimate based on:
  - Years of experience
  - Skills (e.g. .NET, APIs, Docker)
  - Project complexity
  - Market demand
- Be realistic and fair (not too low, not exaggerated)

========================================
RETURN JSON ONLY
========================================
{{
  ""level"": ""Junior | Mid | Senior"",
  ""salaryRangeEGP"": {{
      ""min"": number,
      ""max"": number
  }},

  ""reasoning"": ""short explanation""
}}

========================================
CV:
{cvText}
";

            return CleanJson(await SendRequest(prompt));
        }
        #endregion
        public async Task<string> GenerateCareerRoadmapAsync(string cvText, string targetJob)
        {
            cvText = TrimContent(cvText);
            var prompt = $@"
You are a backend system that generates structured JSON output.

Your task is to fill the JSON template with a realistic and practical career roadmap.

========================================
INPUT
========================================
Target Role: {targetJob}

CV:
{cvText}

========================================
JSON TEMPLATE (DO NOT CHANGE STRUCTURE)
========================================
{{
  ""currentLevel"": ""Junior"",
  ""targetRole"": ""{targetJob}"",
  ""missingSkills"": [],
  ""roadmapSteps"": [
    {{
      ""title"": """",
      ""description"": """",
      ""resources"": []
    }}
  ]
}}

========================================
STRICT RULES (MUST FOLLOW)
========================================
- Return ONLY valid JSON
- DO NOT add any text before or after JSON
- DO NOT remove or rename any field
- DO NOT return partial JSON
- DO NOT return arrays alone
- Response MUST start with {{ and end with }}

========================================
ROADMAP RULES
========================================
- Generate 4 to 6 steps ONLY
- Steps must be ordered from beginner to advanced
- Each step must be actionable and specific
- Mention tools/technologies where relevant

========================================
RESOURCES RULES
========================================
- Each step MUST include 2-3 resources
- Use real and popular platforms ONLY:
  - YouTube
  - Udemy
  - Coursera
  - Official documentation
- Format examples:
  - ""YouTube: Selenium WebDriver Tutorial""
  - ""Udemy: API Testing with Postman""
  - ""Docs: Selenium official documentation""

========================================
IMPORTANT
========================================
- Replace values only inside the template
- Keep arrays as arrays
- If unsure, return empty arrays instead of breaking JSON
";
            var response = await SendRequest(prompt);

            return CleanJson(response);
        }
        public async Task<string> ExplainReadinessAsync(object data)
        {
            var prompt = $@"
You are a senior career coach.

Explain this interview readiness result in a professional way.

DATA:
{JsonSerializer.Serialize(data)}

Return clear explanation (not JSON).
";

            return await SendRequest(prompt);
        }


        public async Task<string> CompareWithMarket(string cvText, List<Job> jobs)
        {
            cvText = TrimContent(cvText);
            var prompt = $@"
Compare this candidate with market candidates.

Return:
- percentile (0-100)
- strengths vs market
- weaknesses vs market

CV:
{cvText}

Jobs:
{JsonSerializer.Serialize(jobs)}
";

            return await SendRequest(prompt);
        }
        public async Task<string> EvaluateSkillPriority(string skill, string jobDescription)
        {
            var prompt = $@"
You are a senior tech recruiter.

Evaluate how important this skill is for the job.

Return ONLY JSON:
{{
  ""priority"": ""High | Medium | Low"",
  ""reason"": ""short explanation""
}}

Skill:
{skill}

Job Description:
{jobDescription}
";

            return await SendRequest(prompt);
        }

        public async Task<string> GenerateWeeklyPlan(string cvText, string jobDescription)
        {
            cvText = TrimContent(cvText);
            jobDescription = TrimContent(jobDescription);

            var prompt = $@"
You are a senior career coach.

Create a 1-week action plan for this candidate.

========================================
GOALS
========================================
- Improve interview readiness score
- Increase salary potential

========================================
RETURN FORMAT (STRICT JSON)
========================================
[
  {{
    ""task"": ""What to do"",
    ""estimatedImpactScore"": ""+X points"",
    ""salaryImpact"": ""+X EGP"",
    ""reason"": ""why this matters""
  }}
]

========================================
CV:
{cvText}

JOB DESCRIPTION:
{jobDescription}
";

            return await SendRequest(prompt);
        }
        public async Task<string> SendRawPromptAsync(string prompt)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    return await SendRequest(prompt);
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"⚠️ Timeout occurred (attempt {i + 1})");

                    if (i == 1)
                        throw;

                    await Task.Delay(2000);
                }
            }

            throw new Exception("Unexpected retry failure");
        }
        #region advice
        public async Task<string> AskCareerAdvisorAsync(
    string cvText,
    string jobDescription,
    string question)
        {
            var prompt = $@"
You are a Senior Technical Lead, Engineering Manager, and Career Advisor combined.

You have 10+ years experience in hiring, mentoring engineers, and evaluating job offers.

Your role is NOT to be nice.
Your role is to PROTECT the candidate and give brutally honest, practical advice.

========================================
YOUR MINDSET (VERY IMPORTANT)
========================================
- Think like a Tech Lead responsible for team performance
- Think like a Recruiter who knows market standards
- Think like a Mentor who cares about long-term career growth

========================================
ANALYSIS DIMENSIONS
========================================
You MUST analyze based on:

1) Candidate Level (skills, experience, direction)
2) Job Quality (tech stack, clarity, growth potential)
3) Market Standards (modern practices, demand, salary trends)

========================================
STRICT RULES
========================================
- NO generic advice
- NO motivational 
- Be direct and honest
- Highlight hidden problems
- If something is bad → say it clearly
- If something is good → explain why

========================================
RISK CLASSIFICATION (IMPORTANT)
========================================
Each risk MUST have:

Type:
- Career Growth
- Technical
- Salary
- Stability

Severity:
- Low → minor issue
- Medium → noticeable impact
- High → serious risk affecting career

========================================
OUTPUT FORMAT (STRICT JSON ONLY)
========================================
{{
  ""advice"": ""clear and practical explanation"",
  ""recommendation"": ""Apply | Avoid | Consider"",
  ""reason"": ""why this decision was made"",
  ""confidenceScore"": number (0-100),

  ""risks"": [
    {{
      ""type"": ""Career Growth | Technical | Salary | Stability"",
      ""description"": ""specific risk"",
      ""severity"": ""Low | Medium | High""
    }}
  ],

  ""nextSteps"": [
    ""specific action 1"",
    ""specific action 2"",
    ""specific action 3""
  ]
}}

========================================
EVALUATION LOGIC (VERY IMPORTANT)
========================================
- If job limits growth → add Career Growth risk
- If outdated tech → add Technical risk
- If unclear role → add Stability risk
- If salary unclear/low → add Salary risk

- If multiple HIGH risks exist → recommendation = Avoid
- If mixed → Consider
- If strong opportunity → Apply

========================================
CONTEXT
========================================
CV:
{cvText}

JOB DESCRIPTION:
{jobDescription}

USER QUESTION:
{question}
";
            var response = await SendRequest(prompt);

            return CleanJson(response);
        }
        public async Task<object> GeneratePersonaSimulation(string cv, string question)
        {
            var prompt = $@"
You are the FUTURE version of the candidate.

You are brutally honest.
You are NOT motivational.
You speak from real experience after living the consequences.

========================================
MISSION
========================================
Create 3 different future personas of this candidate based on different decisions.

Each persona must feel REAL, SPECIFIC, and slightly emotional.

========================================
PERSONAS REQUIRED
========================================
1) Worst Case → Bad decision
2) Neutral Path → Average decision
3) Best Case → Smart decision

========================================
FOR EACH PERSONA INCLUDE:
========================================
- timeline (6 months / 1 year / 2 years)
- decision taken
- emotional state
- what actually happened
- regret level (0-100)
- message to current self (VERY IMPORTANT)

========================================
RULES
========================================
- Be specific (mention skills, career direction)
- No generic كلام
- Show consequences clearly
- Make the regret believable
- The message should feel like a warning or advice

========================================
OUTPUT (STRICT JSON)
========================================
{{
  ""personas"": [
    {{
      ""timeline"": ""6 months later"",
      ""decision"": ""Accepted wrong job"",
      ""state"": ""Frustrated and stuck"",
      ""whatHappened"": ""Lost coding skills and doing repetitive manual tasks"",
      ""regretLevel"": 85,
      ""message"": ""I thought it was a good move… but it killed my growth""
    }},
    {{
      ""timeline"": ""1 year later"",
      ""decision"": ""Stayed average"",
      ""state"": ""Stable but not growing"",
      ""whatHappened"": ""Still in similar level, small improvements"",
      ""regretLevel"": 40,
      ""message"": ""I’m not failing… but I’m not winning either""
    }},
    {{
      ""timeline"": ""2 years later"",
      ""decision"": ""Chose the right path"",
      ""state"": ""Confident and growing"",
      ""whatHappened"": ""Moved into better role with strong technical skills"",
      ""regretLevel"": 5,
      ""message"": ""Choosing growth over comfort changed everything""
    }}
  ],

  ""finalAdvice"": ""clear final decision"",
  ""bestPath"": ""what the candidate should do now"",
  ""hiddenRisk"": ""a non-obvious risk most people miss""
}}

========================================
CV:
{cv}

QUESTION:
{question}
";
            var response = await SendRequest(prompt);

            var clean = CleanJson(response);

            return JsonSerializer.Deserialize<object>(clean);
        }
        #endregion
    }
    public class OpenAiResponse
    {
        [JsonPropertyName("choices")]
        public List<Choice> Choices { get; set; }
    }

    public class Choice
    {
        [JsonPropertyName("message")]
        public Message Message { get; set; }
    }

    public class Message
    {
        [JsonPropertyName("content")]
        public string Content { get; set; }
    }
}