using System.Text.Json;
using WebApplication1.Dto;
using WebApplication1.Helper;
using WebApplication1.Implementation;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services
{
    public class CareerService
    {
        private readonly IAiService _aiService;
        private readonly SpecKitService _specKitService;

        public CareerService(IAiService aiService, SpecKitService specKitService)
        {
            _aiService = aiService;
            _specKitService = specKitService;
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
        public async Task<ProjectPlan> GenerateProjectFromPlan(
     List<WeeklyTask> plan,
     string jobDescription,
     string cvText
 )
        {
            // 🔥 1. Trim CV
            cvText = cvText.Length > 800
                ? cvText.Substring(0, 800)
                : cvText;

            // 🔥 2. Reduce plan
            var shortPlan = plan.Take(5).ToList();
            var planText = string.Join("\n", shortPlan.Select(p => $"- {p.Task}"));

            string raw = null;
            ProjectPlan project = null;

            for (int i = 0; i < 2; i++)
            {
                raw = await _aiService.SendRawPromptAsync($@"
Return ONLY valid JSON.
No explanation.

FORMAT:
{{
  ""name"": ""string"",
  ""idea"": ""string"",
  ""description"": ""string"",
  ""features"": [""string""],
  ""steps"": [
    {{
      ""title"": ""string"",
      ""description"": ""string""
    }}
  ]
}}

CV:
{cvText}

PLAN:
{planText}

JOB:
{jobDescription}
");

                Console.WriteLine("🔥 RAW PROJECT:");
                Console.WriteLine(raw);

                // 🔥 Robust parsing (من غير ما نغير القديم)
                project = JsonHelper.DeserializeRobust<ProjectPlan>(raw);

                if (project != null &&
                    !string.IsNullOrWhiteSpace(project.Name) &&
                    !string.IsNullOrWhiteSpace(project.Idea))
                {
                    return project;
                }

                Console.WriteLine("⚠️ First attempt failed, trying to FIX JSON...");

                // 🔥 Self-healing step
                raw = await _aiService.SendRawPromptAsync($@"
Fix this JSON and return ONLY valid JSON.
Do not explain.

{raw}
");

                project = JsonHelper.DeserializeRobust<ProjectPlan>(raw);

                if (project != null)
                    return project;
            }

            throw new Exception("❌ Project JSON invalid after retry");
        }
        public async Task<string> GenerateSpec(string projectIdea, string jobDescription)
        {
            return await _aiService.SendRawPromptAsync($@"
You are a senior system designer.

Write a SPEC document for this system.

Include:
- System goal
- Core modules
- Tech stack (.NET preferred)
- Architecture style
- Constraints

Project Idea:
{projectIdea}

Job:
{jobDescription}
");
        }
        public async Task<string> GeneratePlan(string spec)
        {
            var shortSpec = spec.Length > 1000
       ? spec.Substring(0, 1000)
       : spec;

            return await _aiService.SendRawPromptAsync($@"
Based on this SPEC, generate a technical plan.

Include:
- Services
- Database
- APIs
- Integrations

SPEC:
{spec}
");
        }
        public async Task<List<WeeklyTask>> MapPlanToSteps(
    List<WeeklyTask> plan,
    List<ProjectStep> steps)
        {
            var planText = string.Join("\n", plan.Select(p => $"- {p.Task}"));
            var stepsText = string.Join("\n", steps.Select(s => $"{s.Order}. {s.Title}"));

            var json = await _aiService.SendRawPromptAsync($@"
Match each task to the most relevant step.

========================================
STEPS
========================================
{stepsText}

========================================
TASKS
========================================
{planText}

========================================
RETURN JSON
========================================
[
  {{
    ""task"": """",
    ""stepOrder"": 1
  }}
]

Rules:
- stepOrder MUST match one of the steps
- Do NOT invent steps
");

            var mapping = JsonHelper.DeserializeListSafe<WeeklyTask>(json);

            return mapping;
        }
        public async Task<List<ProjectStep>> GenerateTasks(string plan)
        {
            var json = await _aiService.SendRawPromptAsync($@"
Convert this plan into execution steps.

Return JSON:
[
  {{
    ""title"": """",
    ""description"": """"
  }}
]

PLAN:
{plan}
");

            return JsonHelper.DeserializeListSafe<ProjectStep>(json);
        }
        public async Task<ProjectPlan> BuildProjectWithSpecKit(
    List<WeeklyTask> plan,
    string jobDescription,
    string cvText)
        {
            // 1️⃣ Generate project
            var project = await GenerateProjectFromPlan(plan, jobDescription, cvText);

            if (project == null)
                throw new Exception("Project failed");

            // 2️⃣ Create SpecKit session
            var session = _specKitService.CreateSession(project.Idea);

            // 3️⃣ Specification
            await _specKitService.GenerateSpecification(session.Id, project.Idea);

            // 4️⃣ Technical Plan
            await _specKitService.GeneratePlan(session.Id);

            // 5️⃣ Tasks (🔥 النتيجة النهائية)
            var tasks = await _specKitService.GenerateTasks(session.Id);

            // 6️⃣ Assign steps
            project.Steps = tasks.Select((t, i) => new ProjectStep
            {
                Order = i + 1,
                Title = t.Title,
                Description = t.Description,
                Status = "Pending"
            }).ToList();

            return project;
        }
        private string CalculateLevel(int score)
        {
            if (score < 50) return "Not Ready";
            if (score < 70) return "Needs Improvement";
            return "Ready";
        }

    }
}
