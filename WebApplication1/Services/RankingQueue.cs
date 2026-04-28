using System.Threading.Channels;

namespace WebApplication1.Services
{
    using System.Threading.Channels;

    public class RankingQueue
    {
        // private readonly Channel<(int jobId, string path)> _queue =
        private readonly Channel<(int jobId, string path, string fileName)> _queue =
        Channel.CreateBounded<(int, string, string)>(new BoundedChannelOptions(2000)
        {
            FullMode = BoundedChannelFullMode.Wait
        });
        public async Task EnqueueBatchAsync(int jobId, List<(string path, string fileName)> files)
        {
            foreach (var file in files)
            {
                await _queue.Writer.WriteAsync((jobId, file.path, file.fileName));
            }
        }

        public async Task<(int jobId, string path, string fileName)> DequeueAsync(CancellationToken token)
        {
            return await _queue.Reader.ReadAsync(token);
        }
    }
}
