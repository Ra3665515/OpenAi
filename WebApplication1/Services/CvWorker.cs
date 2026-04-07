using System.Text.Json;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Services
{
    public class CvWorker : BackgroundService
    {
        private readonly CvQueue _queue;
        private readonly IAiService _aiService;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        public CvWorker(CvQueue queue, IAiService aiService)
        {
            _queue = queue;
            _aiService = aiService;
        }


      
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var job = await _queue.DequeueAsync(stoppingToken);

                await _semaphore.WaitAsync(stoppingToken);

                try
                {
                    var resultJson = await _aiService.AnalyzeCvAsync(job.CvText);

                    if (string.IsNullOrWhiteSpace(resultJson))
                    {
                        throw new Exception("AI returned empty JSON 🚨");
                    }

                    CvAnalysisResult result;

                    try
                    {
                        resultJson = CleanJson(resultJson);

                        result = JsonSerializer.Deserialize<CvAnalysisResult>(
                            resultJson,
                            new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("DESERIALIZATION ERROR:");
                        Console.WriteLine(resultJson);
                        Console.WriteLine(ex.Message);

                        result = new CvAnalysisResult
                        {
                            Score = 0,
                            Strengths = new List<string>(),
                            Weaknesses = new List<string> { "AI response parsing failed" },
                            Suggestions = new List<string>()
                        };
                    }

                    job.Completion.SetResult(result);
                }
                catch (Exception ex)
                {
                    job.Completion.SetException(ex);
                }
                finally
                {
                    _semaphore.Release();
                }
            }
        }
        private string CleanJson(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return content;

            content = content.Trim();

            if (content.StartsWith("```"))
            {
                var firstLineBreak = content.IndexOf('\n');
                var lastBackticks = content.LastIndexOf("```");

                if (firstLineBreak != -1 && lastBackticks != -1)
                {
                    content = content.Substring(firstLineBreak + 1,
                        lastBackticks - firstLineBreak - 1);
                }
            }

            return content.Trim();
        }
    }
}
