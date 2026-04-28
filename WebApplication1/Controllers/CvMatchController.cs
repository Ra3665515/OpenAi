using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Services;
using static System.Net.Mime.MediaTypeNames;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/cv")]
    public class CvMatchController : ControllerBase
    {
        private readonly ICvMatchingService _service;
        private readonly IJobRankingService _jobRanking;
        private readonly RankingQueue _queue;
        private readonly ImployContext _context;
        private readonly IAiService _aiService;

        public CvMatchController(
            ICvMatchingService service,
            IJobRankingService jobRanking,
            RankingQueue queue,
            ImployContext context,
            IAiService aiService)
        {
            _service = service;
            _jobRanking = jobRanking;
            _queue = queue;
            _context = context;
            _aiService = aiService;
        }
        [HttpPost("job/{jobId}/start")]
        public async Task<IActionResult> Start(int jobId, List<IFormFile> files)
        {
            var filesData = new List<(string path, string fileName)>();

            Directory.CreateDirectory("uploads");

            foreach (var file in files)
            {
                string text = "";

                if (file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    using var stream = file.OpenReadStream();
                    text = FileHelper.ExtractCvText(stream);
                }
                else
                {
                    using var reader = new StreamReader(file.OpenReadStream());
                    text = await reader.ReadToEndAsync();
                }

                if (string.IsNullOrWhiteSpace(text))
                    continue;

                var path = Path.Combine("uploads", Guid.NewGuid() + ".txt");

                await System.IO.File.WriteAllTextAsync(path, text);

                filesData.Add((path, file.FileName));
            }
            Console.WriteLine("🔥 START API HIT");
            await _queue.EnqueueBatchAsync(jobId, filesData);

            return Ok(new
            {
                message = "Queued ",
                total = filesData.Count
            });
        }
        //[HttpPost("job/{jobId}/start")]
        //public async Task<IActionResult> Start(int jobId, List<IFormFile> files)
        //{
        //    var filesData = new List<(string path, string fileName)>();
        //   // var embedding = await _aiService.GetEmbeddingAsync(text);

        //    Directory.CreateDirectory("uploads");

        //    foreach (var file in files)
        //    {
        //        string text = "";

        //        if (file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        //        {
        //            using var stream = file.OpenReadStream();
        //            text = FileHelper.ExtractCvText(stream);
        //        }
        //        else
        //        {
        //            using var reader = new StreamReader(file.OpenReadStream());
        //            text = await reader.ReadToEndAsync();
        //        }

        //        if (string.IsNullOrWhiteSpace(text))
        //            continue;

        //        var path = Path.Combine("uploads", Guid.NewGuid() + ".txt");

        //        await System.IO.File.WriteAllTextAsync(path, text);

        //        filesData.Add((path, file.FileName)); 
        //    }

        //    await _queue.EnqueueBatchAsync(jobId, filesData);

        //    return Ok(new
        //    {
        //        message = "Queued ",
        //        total = filesData.Count
        //    });
        //}
        [HttpPost("rank")]
        public async Task<IActionResult> Rank(List<IFormFile> files, int jobId)
        {
            var cvs = new List<(string Name, string Text)>();

            foreach (var file in files.Take(200))
            {
                string text = "";

                if (file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    using var stream = file.OpenReadStream();
                    text = FileHelper.ExtractCvText(stream);
                }
                else
                {
                    using var reader = new StreamReader(file.OpenReadStream());
                    text = await reader.ReadToEndAsync();
                }

                cvs.Add((file.FileName, text));
            }

            var result = await _service.RankCvsAsync(cvs, jobId);

            return Ok(result);
        }

        // 🔥 3. Get Results (Production)
        [HttpGet("job/{jobId}/results")]
        public async Task<IActionResult> GetResults(int jobId)
        {
            var data = await _context.CandidateRankings
                .Where(x => x.JobId == jobId)
                .OrderByDescending(x => x.FinalScore)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("job/{jobId}/count")]
        public async Task<IActionResult> Count(int jobId)
        {
            var count = await _context.CandidateRankings
                .CountAsync(x => x.JobId == jobId);

            return Ok(count);
        }
    }
}