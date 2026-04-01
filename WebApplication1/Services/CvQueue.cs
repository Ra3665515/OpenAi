using System.Threading.Channels;
using WebApplication1.Model;
namespace WebApplication1.Services
{
 

    public class CvQueue
    {
        private readonly Channel<CvJob> _queue = Channel.CreateUnbounded<CvJob>();

        public async Task EnqueueAsync(CvJob job)
        {
            await _queue.Writer.WriteAsync(job);
        }

        public async Task<CvJob> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}
