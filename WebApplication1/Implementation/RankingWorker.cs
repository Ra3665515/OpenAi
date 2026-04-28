using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Implementation
{
    public class RankingWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly RankingQueue _queue;
        private static readonly SemaphoreSlim aiSemaphore = new SemaphoreSlim(2);

        public RankingWorker(IServiceScopeFactory scopeFactory, RankingQueue queue)
        {
            _scopeFactory = scopeFactory;
            _queue = queue;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine(" Worker STARTED");

            var buffer = new List<(int jobId, string path, string fileName)>();

            while (!stoppingToken.IsCancellationRequested)
            {
                (int jobId, string path, string fileName) item;

                try
                {
                    item = await _queue.DequeueAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(item.path))
                    continue;

                buffer.Add(item);

                if (buffer.Count >= 6) // 🔥 batch size
                {
                    await ProcessBatch(buffer);
                    buffer.Clear();
                }
            }

            if (buffer.Count > 0)
                await ProcessBatch(buffer);
        }

        private async Task ProcessBatch(List<(int jobId, string path, string fileName)> batch)
        {
            using var scope = _scopeFactory.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ImployContext>();
            var ai = scope.ServiceProvider.GetRequiredService<IAiService>();
            var pipeline = scope.ServiceProvider.GetRequiredService<RankingPipelineService>();

            var jobId = batch.First().jobId;

            // =========================
            // 🔥 Load Job
            // =========================
            var job = await context.Jobs.FirstAsync(x => x.Id == jobId);

            var jobDesc = Regex.Replace(job.Description ?? "", "<.*?>", "")
                               .Replace("\n", " ")
                               .Trim();

            // =========================
            // 🔥 Job Embedding (cached)
            // =========================
            float[] jobEmbedding;

            if (!string.IsNullOrEmpty(job.JobEmbedding))
            {
                jobEmbedding = JsonSerializer.Deserialize<float[]>(job.JobEmbedding);
            }
            else
            {
                jobEmbedding = await ai.GetEmbeddingAsync(jobDesc);
                job.JobEmbedding = JsonSerializer.Serialize(jobEmbedding);

                context.Entry(job).Property(x => x.JobEmbedding).IsModified = true;
                await context.SaveChangesAsync();
            }

            // =========================
            // 🔥 Load embeddings cache
            // =========================
            var embeddingsCache = await context.CvEmbeddings
                .AsNoTracking()
                .ToDictionaryAsync(x => x.CvHash);

            var newEmbeddings = new List<CvEmbedding>();
            var candidates = new ConcurrentBag<(string fileName, string text, double similarity)>();

            // =========================
            // 🔥 Parallel processing
            // =========================
            await Parallel.ForEachAsync(batch,
                new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount },
                async (item, ct) =>
                {
                    var text = await File.ReadAllTextAsync(item.path, ct);

                    if (string.IsNullOrWhiteSpace(text))
                        return;

                    // 🔥 smart trim (start + end)
                    var start = text.Length > 1200 ? text[..1200] : text;
                    var end = text.Length > 800 ? text[^800..] : "";
                    var trimmed = start + "\n\n" + end;

                    var hash = ComputeHash(trimmed);

                    float[] cvEmbedding;

                    if (embeddingsCache.TryGetValue(hash, out var existing))
                    {
                        cvEmbedding = JsonSerializer.Deserialize<float[]>(existing.Embedding);
                    }
                    else
                    {
                        cvEmbedding = await ai.GetEmbeddingAsync(trimmed);

                        var entity = new CvEmbedding
                        {
                            CvHash = hash,
                            CvName = item.fileName,
                            Embedding = JsonSerializer.Serialize(cvEmbedding),
                            CreatedOn = DateTime.UtcNow
                        };

                        lock (newEmbeddings)
                            newEmbeddings.Add(entity);

                        lock (embeddingsCache)
                            embeddingsCache[hash] = entity;
                    }

                    var similarity = ai.CosineSimilarity(jobEmbedding, cvEmbedding);

                    candidates.Add((item.fileName, trimmed, similarity));
                });

            if (newEmbeddings.Count > 0)
            {
                context.CvEmbeddings.AddRange(newEmbeddings);
                await context.SaveChangesAsync();
            }

            // =========================
            // 🔥 Ranking logic
            // =========================
            var ordered = candidates
                .OrderByDescending(x => x.similarity)
                .ToList();

            var topN = ordered.Count > 20 ? 10 : 5;

            var topForAi = ordered.Take(topN).ToList();
            var rest = ordered.Skip(topN).ToList();

            var results = new List<CandidateRanking>();

            // =========================
            // 🔥 AI batching
            // =========================
            var batchSize = 3;

            var grouped = topForAi
                .Select((cv, i) => new { cv, i })
                .GroupBy(x => x.i / batchSize)
                .Select(g => g.Select(x => x.cv).ToList())
                .ToList();
            var tasks = grouped.Select(async group =>
            {
                var batchInput = group
                    .Select(x => (x.fileName, x.text, x.similarity))
                    .ToList();

                await aiSemaphore.WaitAsync();

                try
                {
                    return await pipeline.ProcessBatchCvs(
                        jobId,
                        batchInput,
                        jobEmbedding,
                        jobDesc
                    );
                }
                finally
                {
                    aiSemaphore.Release();
                }
            });

            var batchResults = await Task.WhenAll(tasks);

            foreach (var res in batchResults)
            {
                results.AddRange(res);
            }
            // =========================
            //  Fast scoring
            // =========================
            foreach (var cv in rest)
            {
                var score = cv.similarity * 100;

                results.Add(new CandidateRanking
                {
                    JobId = jobId,
                    UserId = 0,
                    CvName = cv.fileName,

                    AiScore = 0,
                    FinalScore = (int)Math.Round(score),

                    MatchLevel = score > 70 ? "Medium" : "Low",
                    Explanation = "Fast scoring (semantic similarity)",

                    MissingSkillsJson = "[]",
                    StrengthsJson = "[]",

                    CreatedOn = DateTime.UtcNow
                });
            }

            // =========================
            // 🔥 Save
            // =========================
            context.CandidateRankings.AddRange(results);
            await context.SaveChangesAsync();

            Console.WriteLine($" Saved {results.Count} results");
        }

        private string ComputeHash(string input)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}