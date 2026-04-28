using WebApplication1.Implementation;

namespace WebApplication1.Interfaces
{
    public interface IJobRankingService
    {
        Task<List<JobRankingResult>> RankJob(int jobId);
    }
}
