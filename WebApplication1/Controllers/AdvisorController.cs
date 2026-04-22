using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Implementation;
using WebApplication1.Interfaces;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdvisorController : ControllerBase
    {
        private readonly AdvisorService _advisorService;

        private readonly IFileService _fileService;
public AdvisorController(AdvisorService advisorService, IFileService fileService)
        {
            _advisorService = advisorService;
            _fileService = fileService;
        }
        [HttpPost("persona")]
        public async Task<IActionResult> GetPersona(
    IFormFile file,
    [FromForm] string question)
        {
            var text = await _fileService.ExtractTextAsync(file);

            var result = await _advisorService.Analyze(text, question);

            return Ok(result);
        }


        [HttpPost("advisor")]
        public async Task<IActionResult> AskAdvisor( IFormFile file,[FromForm] string jobDescription,  [FromForm] string question)
        {
            var text = await _fileService.ExtractTextAsync(file);

            var result = await _advisorService.Ask( text, jobDescription,  question);

            return Ok(new
            {
                success = true,
                data = result
            });
        }
    }
}
