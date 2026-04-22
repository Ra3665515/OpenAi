using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Helper;
using WebApplication1.Implementation;
using WebApplication1.Interfaces;
using WebApplication1.Model;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/career")]
    public class CareerController : ControllerBase
    {
        private readonly CareerService _careerService;
        private readonly IFileService _fileService;
       
        public CareerController(CareerService careerService, IFileService fileService)
        {
            _careerService = careerService;
            _fileService = fileService;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze(
            IFormFile file,
            [FromForm] string jobTitle,
            [FromForm] string jobDescription)
        {
            var text = await _fileService.ExtractTextAsync(file);

            var readiness = await _careerService.GetReadiness(text, jobTitle);
            var simulation = await _careerService.Simulate(text, jobTitle);
            var roi = await _careerService.GetLearningROI(text, jobDescription);

            return Ok(new
            {
                readiness,
                simulation,
                roi
            });
        }
        [HttpPost("coach")]
        public async Task<IActionResult> GetCoach(
            IFormFile file,
            [FromForm] string jobDescription)
        {
            var text = await _fileService.ExtractTextAsync(file);

            var planJson = await _careerService.GenerateWeeklyPlan(text, jobDescription);
            var plan = JsonHelper.DeserializeListSafe<WeeklyTask>(planJson);

            var project = await _careerService.BuildProjectWithSpecKit(plan, jobDescription, text);

            return Ok(new CareerCoachResponse
            {
                Plan = plan,
                Project = project
            });
        }
        [HttpPost("project")]
        public async Task<IActionResult> GenerateProject(
    [FromBody] List<WeeklyTask> plan,
    [FromQuery] string jobDescription,
    IFormFile file)
        {
            var cvText = await _fileService.ExtractTextAsync(file);
            var project = await _careerService.GenerateProjectFromPlan(plan, jobDescription, cvText);

            if (project == null)
                return BadRequest("❌ Project generation failed");

            return Ok(project);
        }
        [HttpPost("speckit")]
        public async Task<IActionResult> RunSpecKit(
    [FromBody] ProjectPlan project,
    [FromQuery] string jobDescription)
        {
            // 1. Spec
            var spec = await _careerService.GenerateSpec(project.Idea, jobDescription);

            // 2. Plan
            var technicalPlan = await _careerService.GeneratePlan(spec);

            // 3. Tasks
            var steps = await _careerService.GenerateTasks(technicalPlan);

            // assign
            project.Steps = steps ?? new List<ProjectStep>();

            for (int i = 0; i < project.Steps.Count; i++)
            {
                project.Steps[i].Order = i + 1;
                project.Steps[i].Status = "Pending";
            }

            return Ok(project);
        }
        //    [HttpPost("coach")]
        //    public async Task<IActionResult> GetCoach(
        //IFormFile file,
        //[FromForm] string jobDescription)
        //    {
        //        // 1️⃣ Extract CV
        //        var text = await _fileService.ExtractTextAsync(file);

        //        // Generate Weekly Plan (بدون ربط)
        //        var planJson = await _careerService.GenerateWeeklyPlan(text, jobDescription);
        //        var plan = JsonHelper.DeserializeListSafe<WeeklyTask>(planJson);

        //        //  Generate Project FROM plan
        //        var project = await _careerService.GenerateProjectFromPlan(plan, jobDescription, text);
        //        if (project == null)
        //            return BadRequest("❌ Project generation failed");

        //        // =========================================
        //        //  Generate Steps
        //        // =========================================
        //        var spec = await _careerService.GenerateSpec(project.Idea, jobDescription);
        //        var technicalPlan = await _careerService.GeneratePlan(spec);
        //        var steps = await _careerService.GenerateTasks(technicalPlan);

        //        project.Steps = steps ?? new List<ProjectStep>();

        //        for (int i = 0; i < project.Steps.Count; i++)
        //        {
        //            project.Steps[i].Order = i + 1;
        //            project.Steps[i].Status = "Pending";
        //        }

        //        // fallback
        //        if (!project.Steps.Any())
        //        {
        //            project.Steps = new List<ProjectStep>
        //    {
        //        new ProjectStep
        //        {
        //            Order = 1,
        //            Title = "Project Setup",
        //            Description = "Initialize solution and structure",
        //            Status = "Pending"
        //        }
        //    };
        //        }

        //        // MAP PLAN → STEPS 
        //        var mappedPlan = await _careerService.MapPlanToSteps(plan, project.Steps);

        //        foreach (var task in plan)
        //        {
        //            var match = mappedPlan.FirstOrDefault(m => m.Task == task.Task);
        //            if (match != null)
        //            {
        //                task.StepOrder = match.StepOrder;
        //            }
        //        }



        //        return Ok(new CareerCoachResponse
        //        {
        //            Plan = plan,
        //            Project = project,
        //        });
        //    }

    }
}
