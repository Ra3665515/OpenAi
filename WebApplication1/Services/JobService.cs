using DAL.Context;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services;

public class JobService : IJobService
{
    private readonly AppDbContext _context;

    public JobService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Job>> GetJobsByCompany(string company)
    {
        var jobs = await _context.Jobs
            .Where(j =>
                !j.IsDeleted &&
                j.Status == 4 && 
                j.Owner.Email == company 
            )
            .Select(j => new Job
            {
                Title = j.Description, 
                Company = company,
                MinExperience = j.MinOverAllExperience ?? 0,

                RequiredSkills = new List<string> { "General Skill" }
            })
            .ToListAsync();

        return jobs;
    }
}