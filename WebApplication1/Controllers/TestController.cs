using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        private readonly ImployContext _context;

        public TestController(ImployContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var tables = _context.Database.GetDbConnection().Database;
            return Ok(tables);
        }
    }
}
