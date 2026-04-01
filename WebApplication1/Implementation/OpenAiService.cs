using Azure;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebApplication1.Dto;
using WebApplication1.Interfaces;
using WebApplication1.Model;
using WebApplication1.Services;
using WebApplication1.Services.Options;

namespace WebApplication1.Implementation
{
    public class OpenAiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAiOptions _options;


        public OpenAiService(HttpClient httpClient, IOptions<OpenAiOptions> options )
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _options.ApiKey);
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
You are a senior HR specialist.

Analyze this CV.

Return ONLY valid JSON:

{{
  ""score"": number,
  ""strengths"": [""string""],
  ""weaknesses"": [""string""],
  ""suggestions"": [""string""]
}}

Rules:
- No text before or after JSON
- No explanation
- No markdown
- All fields are required

CV:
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

            int start = content.IndexOf('{');
            if (start == -1)
                start = content.IndexOf('[');

            if (start != -1)
                content = content.Substring(start);

            return content.Trim();
        }
        #region presentation
        public async Task<List<string>> GenerateQuestionsFromContentAsync(string content)
        {
            content = TrimContent(content);

            //            var prompt = $@"
            //You are a professional trainer.

            //Based ONLY on the following content, generate 10 questions.

            //Content:
            //{content}

            //Rules:
            //- Questions must be strictly from the content
            //- No external knowledge
            //- Return ONLY JSON array

            //[
            //  ""question 1"",
            //  ""question 2""
            //]
            //";
            var prompt = $@"
You are a professional trainer.

Generate exactly 10 questions based ONLY on the content below.

Content:
{content}

Rules:
- Questions must be strictly from the content
- No explanations
- No summary
- Return ONLY JSON array of strings

Example:
[
  ""Question 1"",
  ""Question 2""
]
";
            var response = await SendRequest(prompt);

            response = CleanJson(response);

            if (string.IsNullOrWhiteSpace(response))
                throw new Exception("AI returned empty or invalid JSON 🚨");

            return JsonSerializer.Deserialize<List<string>>(response);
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


