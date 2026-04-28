namespace WebApplication1.Interfaces
{
    public interface IRankingQueue
    {
        Task EnqueueBatchAsync(int jobId, List<string> filePaths);
        Task<List<(int jobId, string path)>> DequeueBatchAsync(int batchSize);
    }
}
