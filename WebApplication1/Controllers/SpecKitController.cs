using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Implementation;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/speckit")]
    public class SpecKitController : ControllerBase
    {
        private readonly SpecKitService _service;

        public SpecKitController(SpecKitService service)
        {
            _service = service;
        }

        [HttpPost("constitution")]
        public IActionResult Create(string constitution)
        {
            var session = _service.CreateSession(constitution);
            return Ok(session);
        }

        [HttpPost("{id}/specify")]
        public async Task<IActionResult> Specify(string id, string feature)
        {
            var result = await _service.GenerateSpecification(id, feature);
            return Ok(result);
        }

        [HttpPost("{id}/plan")]
        public async Task<IActionResult> Plan(string id)
        {
            var result = await _service.GeneratePlan(id);
            return Ok(result);
        }

        [HttpPost("{id}/tasks")]
        public async Task<IActionResult> Tasks(string id)
        {
            var result = await _service.GenerateTasks(id);
            return Ok(result);
        }

        [HttpPost("{id}/checklist")]
        public async Task<IActionResult> Checklist(string id)
        {
            var result = await _service.GenerateChecklist(id);
            return Ok(result);
        }
    }
}
