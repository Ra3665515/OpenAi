using WebApplication1.Model;

namespace WebApplication1.Interfaces;

public interface IJobService
{
  //  Task<List<Job>> GetJobsByCompany(string company);
    Task<List<Job>> GetMarketJobs(string role);
}
