using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services;

public class JobService : IJobService
{
    public Task<List<Job>> GetJobsByCompany(string company)
    {
        // mock data 
        var jobs = new List<Job>
        {
            new Job
            {
                Title = "Backend Developer",
                Company = company,
                RequiredSkills = new List<string> { "C#", ".NET", "SQL" },
                MinExperience = 2
            },
            new Job
            {
                Title = "QA Automation Engineer",
                Company = company,
                RequiredSkills = new List<string> { "Selenium", "Appium", "Java" },
                MinExperience = 2
            }
        };

        return Task.FromResult(jobs);
    }
}