using WebApplication1.Helper;
using WebApplication1.Interfaces;
using WebApplication1.Model;
using WebApplication1.Services;

namespace WebApplication1.Implementation
{
    public class CareerOrchestratorService
    {
        private readonly CareerService _careerService;

        public CareerOrchestratorService(
            CareerService careerService)
        {
            _careerService = careerService;
        }

        public async Task<CareerCoachResponse> Run(string cvText, string jobDescription)
        {
            // Plan
            var planJson = await _careerService.GenerateWeeklyPlan(cvText, jobDescription);
            var plan = JsonHelper.DeserializeListSafe<WeeklyTask>(planJson);

            //  Project
            var project = await _careerService.GenerateProjectFromPlan(plan, jobDescription, cvText);

            if (project == null)
                throw new Exception("Project generation failed");

            //  Steps Pipeline
            var spec = await _careerService.GenerateSpec(project.Idea, jobDescription);
            var technicalPlan = await _careerService.GeneratePlan(spec);
            var steps = await _careerService.GenerateTasks(technicalPlan);

            project.Steps = NormalizeSteps(steps);

            //  Mapping
            await MapPlan(plan, project.Steps);

           

            return new CareerCoachResponse
            {
                Plan = plan,
                Project = project,
            };
        }

        // =========================
        private static readonly Dictionary<string, CareerCoachResponse> _results
    = new();
        public CareerCoachResponse GetResult(string jobId)
        {
            if (!_results.ContainsKey(jobId))
                return null;

            return _results[jobId];
        }
        public async Task RunAndStore(string jobId, string cvText, string jobDescription)
        {
            try
            {
                var result = await Run(cvText, jobDescription);

                _results[jobId] = result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Job failed: {ex.Message}");

                _results[jobId] = new CareerCoachResponse
                {
                    Plan = new List<WeeklyTask>(),
                    Project = null,
                    Space = null
                };
            }
        }
        private List<ProjectStep> NormalizeSteps(List<ProjectStep> steps)
        {
            if (steps == null || !steps.Any())
            {
                return new List<ProjectStep>
            {
                new ProjectStep
                {
                    Order = 1,
                    Title = "Project Setup",
                    Description = "Initialize solution",
                    Status = "Pending"
                }
            };
            }

            for (int i = 0; i < steps.Count; i++)
            {
                steps[i].Order = i + 1;
                steps[i].Status = "Pending";
            }

            //  return steps.Take(8).ToList(); 
            return steps.ToList();
        }

        private async Task MapPlan(List<WeeklyTask> plan, List<ProjectStep> steps)
        {
            var mapped = await _careerService.MapPlanToSteps(plan, steps);

            foreach (var task in plan)
            {
                var match = mapped.FirstOrDefault(m => m.Task == task.Task);

                if (match != null && match.StepOrder <= steps.Count)
                    task.StepOrder = match.StepOrder;
            }
        }
    }
}
