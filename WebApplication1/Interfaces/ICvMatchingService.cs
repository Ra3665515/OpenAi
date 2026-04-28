using WebApplication1.Dto;
using WebApplication1.Implementation;
using WebApplication1.Model;

namespace WebApplication1.Interfaces
{
    public interface ICvMatchingService
    {
        Task<List<CvMatchResult>> RankCvsAsync(
            List<(string Name, string Text)> cvs,
            int jobId); 
    }
}
