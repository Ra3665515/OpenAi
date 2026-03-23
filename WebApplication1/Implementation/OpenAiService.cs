using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using WebApplication1.Interfaces;
using WebApplication1.Services.Options;

namespace WebApplication1.Implementation
{
    public class OpenAiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAiOptions _options;

        public OpenAiService(HttpClient httpClient, IOptions<OpenAiOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;

            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        }

        public async Task<string> AnalyzeCvAsync(string cvText)
        {
            var prompt = BuildCvPrompt(cvText);

            var request = new
            {
                model = _options.Model,
                messages = new[]
                {
                new { role = "user", content = prompt }
            }
            };

            var response = await _httpClient.PostAsJsonAsync("chat/completions", request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<dynamic>();

            return result.choices[0].message.content.ToString();
        }

        private string BuildCvPrompt(string cvText)
        {
            return $@"
You are a senior HR specialist.

Analyze the following CV and return JSON:

{{
  ""score"": number,
  ""strengths"": [],
  ""weaknesses"": [],
  ""suggestions"": []
}}

CV:
{cvText}
";
        }
    }
}
