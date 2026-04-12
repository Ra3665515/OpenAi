using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Interfaces;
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

            var plan = await _careerService.GenerateWeeklyPlan(text, jobDescription);

            return Ok(plan);
        }
    }
}
