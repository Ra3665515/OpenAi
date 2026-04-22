using DAL.Context;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Helper;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services;

public class JobService : IJobService
{
    private readonly AppDbContext _context;
    private readonly IAiService _aiService;

    public JobService(AppDbContext context, IAiService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    //public async Task<List<Job>> GetJobsByCompany(string company)
    //{
    //    var jobs = await _context.Jobs
    //        .Where(j =>
    //            !j.IsDeleted &&
    //            j.Status == 4 && 
    //            j.Owner.Email == company 
    //        )
    //        .Select(j => new Job
    //        {
    //            Title = j.Description, 
    //            Company = company,
    //            MinExperience = j.MinOverAllExperience ?? 0,

    //            RequiredSkills = new List<string> { "General Skill" }
    //        })
    //        .ToListAsync();

    //    return jobs;
    //}
    public async Task<List<Job>> GetMarketJobs(string role)
    {
        var aiJobs = await _aiService.GenerateMarketJobsAsync(role);

        var jobs = JsonHelper.DeserializeListSafe<Job>(aiJobs);
        jobs = jobs.Take(8).ToList();

        return jobs;
    }
}