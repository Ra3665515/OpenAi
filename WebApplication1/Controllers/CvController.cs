using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/cv")]
    public class CvController : ControllerBase
    {
        private readonly CvService _cvService;

        public CvController(CvService cvService)
        {
            _cvService = cvService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Invalid file");

            using var reader = new StreamReader(file.OpenReadStream());
            var text = await reader.ReadToEndAsync();

            var result = await _cvService.AnalyzeAsync(text);

            return Ok(result);
        }
    }
}
