using System.Text.Json;
using WebApplication1.Dto;
using WebApplication1.Interfaces;
using WebApplication1.Model;
using WebApplication1.Services;

namespace WebApplication1.Implementation;

public class JobMatchingService
{
    private readonly IAiService _aiService;
    private readonly IJobService _jobService;
    private readonly CvService _cvService;

    public JobMatchingService(IAiService aiService, IJobService jobService, CvService cvService)
    {
        _aiService = aiService;
        _jobService = jobService;
        _cvService = cvService;
    }

    public async Task<List<AiJobMatchResult>> Match(string cv, string company)
    {
        var jobs = await _jobService.GetJobsByCompany(company);

        if (jobs == null || !jobs.Any())
        {
            var aiJobs = await _aiService.GenerateCompanyJobsAsync(company);

            aiJobs = CleanJson(aiJobs); 

            jobs = JsonSerializer.Deserialize<List<Job>>(aiJobs) ?? new List<Job>();
        }

        var parsedCv = await _cvService.ParseCvAsync(cv);

        var cvJson = JsonSerializer.Serialize(parsedCv);

        var response = await _aiService.SmartMatchAsync(cvJson, jobs);
        //response = ExtractJson(response);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        List<AiJobMatchResult> result;

        try
        {
            result = JsonSerializer.Deserialize<List<AiJobMatchResult>>(response, options);
        }
        catch
        {
            // 🔥 fallback 1: object instead of array
            if (response.Trim().StartsWith("{"))
            {
                var single = JsonSerializer.Deserialize<AiJobMatchResult>(response, options);
                result = single != null
                    ? new List<AiJobMatchResult> { single }
                    : new List<AiJobMatchResult>();
            }
            else if (response.Contains("\"results\""))
            {
                // 🔥 fallback 2: wrapped object
                var doc = JsonDocument.Parse(response);
                var inner = doc.RootElement.GetProperty("results").GetRawText();

                result = JsonSerializer.Deserialize<List<AiJobMatchResult>>(inner, options);
            }
            else
            {
                Console.WriteLine("INVALID AI RESPONSE:");
                Console.WriteLine(response);
                throw;
            }
        }
        foreach (var item in result)
        {
            item.JobTitle ??= item.TitleAlias ?? "Unknown Job";
            item.Company ??= company;
            item.MissingSkills ??= new List<string>();
        }

        return result;
    }
    private string CleanJson(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return content;

        content = content.Trim();

        if (content.StartsWith("```"))
        {
            content = content.Replace("```json", "")
                             .Replace("```", "")
                             .Trim();
        }

        return content;
    }

    private string ExtractJson(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return content;

        content = content.Trim();

        // remove markdown
        content = content.Replace("```json", "")
                         .Replace("```", "")
                         .Trim();

        int start = content.IndexOf('[');
        if (start == -1)
            start = content.IndexOf('{');

        if (start == -1)
            throw new Exception("No JSON found in AI response");

        return content.Substring(start);
    }
}
