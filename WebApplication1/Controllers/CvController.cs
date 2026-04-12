using DAL.Entity;
using DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebApplication1.Dto;
using WebApplication1.Implementation;
using WebApplication1.Interfaces;
using WebApplication1.Model;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/cv")]
    public class CvController : ControllerBase
    {
        private readonly CvQueue _queue;
        private readonly CvService _cvService;
            private readonly IAiService _aiService;
        private readonly IAiLogRepository _logRepo;
        private readonly JobMatchingService _jobMatchingService;
        private readonly IFileService _fileService;

        public CvController(
            CvService cvService,
            CvQueue queue,
            IAiService aiService,
            IAiLogRepository logRepo,
             JobMatchingService jobMatchingService ,
             IFileService fileService)
        {
            _queue = queue;
            _cvService = cvService;
            _aiService = aiService;
            _logRepo = logRepo;
            _jobMatchingService = jobMatchingService;
            _fileService = fileService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            string text;

            if (file.FileName.EndsWith(".pdf"))
            {
            //    text = FileHelper.ExtractText(file.OpenReadStream());
                text = await _fileService.ExtractTextAsync(file);
            }
            else
            {
                using var reader = new StreamReader(file.OpenReadStream());
                text = await reader.ReadToEndAsync();
            }

            var job = new CvJob
            {
                CvText = text,
                Completion = new TaskCompletionSource<CvAnalysisResult>()
            };

            await _queue.EnqueueAsync(job);

            var result = await job.Completion.Task;
            //await _logRepo.SaveAsync(new AiInteraction
            //{
            //    Endpoint = "upload",
            //    RequestData = text,
            //    ResponseData = JsonSerializer.Serialize(result)
            //});

            return Ok(result);
        }
        [HttpPost("questions")]
        public async Task<IActionResult> GenerateQuestions([FromBody] GenerateQuestionsRequest request)
        {
            var questions = await _aiService.GenerateQuestionsAsync(
                request.JobTitle,
                request.CompanyName);
            //await _logRepo.SaveAsync(new AiInteraction
            //{
            //    Endpoint = "questions",
            //    RequestData = JsonSerializer.Serialize(request),
            //    ResponseData = JsonSerializer.Serialize(questions)
            //});

            return Ok(new
            {
                success = true,
                data = questions
            });
        }
        [HttpPost("answers")]
        public async Task<IActionResult> SubmitAnswers([FromBody] SubmitAnswersRequest request)
        {
            var result = await _aiService.EvaluateAnswersAsync(request.JobTitle, request.Answers);

            //await _logRepo.SaveAsync(new AiInteraction
            //{
            //    Endpoint = "answers",
            //    RequestData = JsonSerializer.Serialize(request),
            //    ResponseData = JsonSerializer.Serialize(result)
            //});
            return Ok(new
            {
                success = true,
                data = result
            });
        }
        //[HttpPost("presentation/questions")]
        //public async Task<IActionResult> GenerateFromPresentation(IFormFile file)
        //{
        //    //var content = FileHelper.ExtractText(file.OpenReadStream());
        //    var content = await _fileService.ExtractTextAsync(file);

        //    var questions = await _aiService.GenerateQuestionsFromContentAsync(content);
        //    await _logRepo.SaveAsync(new AiInteraction
        //    {
        //        Endpoint = "presentation/questions",
        //        RequestData = content,
        //        ResponseData = JsonSerializer.Serialize(questions)
        //    });
        //    return Ok(new
        //    {
        //        success = true,
        //        content,
        //        questions
        //    });
        //}
        //[HttpPost("presentation/answers")]
        //public async Task<IActionResult> SubmitPresentationAnswers([FromBody] PresentationAnswersRequest request)
        //{
        //    var resultJson = await _aiService
        //        .EvaluateAnswersFromContentAsync(request.Content, request.Answers);

        //    var result = JsonSerializer.Deserialize<InterviewResult>(resultJson);
        //    await _logRepo.SaveAsync(new AiInteraction
        //    {
        //        Endpoint = "presentation/answers",
        //        RequestData = JsonSerializer.Serialize(request),
        //        ResponseData = JsonSerializer.Serialize(result)
        //    });
        //    return Ok(new
        //    {
        //        success = true,
        //        data = result
        //    });
        //}
        //[HttpPost("presentation/evaluate-explanation")]
        //public async Task<IActionResult> EvaluateExplanation([FromBody] string content)
        //{
        //    if (string.IsNullOrWhiteSpace(content))
        //        return BadRequest("Content is required");

        //    var evaluation = await _aiService.EvaluateExplanationAsync(content);

        //    await _logRepo.SaveAsync(new AiInteraction
        //    {
        //        Endpoint = "presentation/evaluate-explanation",
        //        RequestData = content,
        //        ResponseData = JsonSerializer.Serialize(evaluation)
        //    });

        //    return Ok(new
        //    {
        //        success = true,
        //        evaluation
        //    });
        //}

        //[HttpGet("skills/suggest")]
        //public async Task<IActionResult> SuggestSkills([FromQuery] string input)
        //{
        //    if (string.IsNullOrWhiteSpace(input))
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = "Input is required"
        //        });
        //    }

        //    var suggestions = await _aiService.SuggestSkillsAsync(input);

        //    return Ok(new
        //    {
        //        success = true,
        //        data = suggestions
        //    });
        //}
        [HttpPost("smart-match")]
        public async Task<IActionResult> SmartMatch(IFormFile file, string company)
        {
            var text = await _fileService.ExtractTextAsync(file);

            var result = await _jobMatchingService.Match(text, company);

            return Ok(result);
        }
        [HttpPost("target-company")]
        public async Task<IActionResult> TargetCompany(IFormFile file, string company)
        {
            if (file == null || string.IsNullOrWhiteSpace(company))
                return BadRequest("File and company are required");

            var text = await _fileService.ExtractTextAsync(file);

            var result = await _jobMatchingService.Match(text, company);

            return Ok(result);
        }
        [HttpPost("improve")]
        public async Task<IActionResult> Improve(IFormFile file)
        {
            if (file == null)
                return BadRequest("File is required");

            var text = await _fileService.ExtractTextAsync(file);

            var result = await _cvService.ImproveCv(text);

            await _logRepo.SaveAsync(new AiInteraction
            {
                Endpoint = "improve",
                RequestData = text,
                ResponseData = JsonSerializer.Serialize(result)
            });

            return Ok(new
            {
                success = true,
                data = result
            });
        }
        [HttpPost("improve-full")]
        public async Task<IActionResult> ImproveFull(IFormFile file)
        {
            var text = await _fileService.ExtractTextAsync(file);

            var (cv, pdf, explanation) = await _cvService.ImproveFull(text);

            return File(pdf, "application/pdf", "Improved_CV.pdf");
        }
        [HttpPost("cv/full-analysis")]
        public async Task<IActionResult> FullAnalysis(IFormFile file, string jobDescription)
        {
            var text = await _fileService.ExtractTextAsync(file);

            var result = await _cvService.FullCareerAnalysis(text, jobDescription);

            return Ok(result);
        }
        //[HttpPost("cv/improve-advanced")]
        //public async Task<IActionResult> ImproveAdvanced(IFormFile file)
        //{
        //    var text = await _fileService.ExtractTextAsync(file);

        //    var (improved, diff) = await _cvService.ImproveWithDiff(text);

        //    return Ok(new
        //    {
        //        improvedCv = improved,
        //        changes = diff
        //    });
        //}
        [HttpPost("career-roadmap")]
        public async Task<IActionResult> GenerateRoadmap(IFormFile file, string targetJob)
        {
            if (file == null || string.IsNullOrWhiteSpace(targetJob))
                return BadRequest("File and target job are required");

            var text = await _fileService.ExtractTextAsync(file);

            var result = await _cvService.GenerateRoadmap(text, targetJob);

            return Ok(new
            {
                success = true,
                data = result
            });
        }
     


    }
}
