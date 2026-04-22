using System.Text.Json;
using WebApplication1.Dto;

namespace WebApplication1.Helper;

public static class JsonHelper
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static string Clean(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return content;

        content = content.Replace("```json", "")
                         .Replace("```", "")
                         .Trim();

        int start = content.IndexOf('[');
        if (start == -1)
            start = content.IndexOf('{');

        if (start != -1)
            content = content.Substring(start);

        return content.Trim();
    }
    public static T DeserializeSafe<T>(string content)
    {
        content = Clean(content);

        try
        {
            return JsonSerializer.Deserialize<T>(content, Options);
        }
        catch
        {
            Console.WriteLine("INVALID JSON:");
            Console.WriteLine(content);
            return default;
        }
    }
    public static string ExtractJson(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return content;

        int start = content.IndexOf('{');
        int end = content.LastIndexOf('}');

        if (start == -1 || end == -1 || end <= start)
            return content;

        return content.Substring(start, end - start + 1);
    }
    public static CvImprovementResult FixIfBroken(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        // لو رجع array بدل object
        if (json.Trim().StartsWith("["))
        {
            return new CvImprovementResult
            {
                Summary = "Auto generated summary",
                Experience = JsonSerializer.Deserialize<List<string>>(json),
                Skills = new List<string>()
            };
        }

        return null;
    }
    public static CvImprovementResult ExtractCvImprovement(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return null;

        content = Clean(content);

        try
        {
            // 🔥 extract experience array
            int expStart = content.IndexOf('[');
            int expEnd = content.IndexOf(']');

            var experienceJson = content.Substring(expStart, expEnd - expStart + 1);
            var experience = JsonSerializer.Deserialize<List<string>>(experienceJson);

            // 🔥 extract skills
            var skillsIndex = content.IndexOf("\"skills\"");
            var skillsStart = content.IndexOf('[', skillsIndex);
            var skillsEnd = content.IndexOf(']', skillsStart);

            var skillsJson = content.Substring(skillsStart, skillsEnd - skillsStart + 1);
            var skills = JsonSerializer.Deserialize<List<string>>(skillsJson);

            return new CvImprovementResult
            {
                Summary = "Auto-generated summary",
                Experience = experience ?? new List<string>(),
                Skills = skills ?? new List<string>()
            };
        }
        catch
        {
            Console.WriteLine("❌ FAILED TO EXTRACT STRUCTURE");
            Console.WriteLine(content);
            return null;
        }
    }
    public static T DeserializeRobust<T>(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return default;

        try
        {
            // 1️⃣ extract JSON part only
            var extracted = ExtractJson(content);

            // 2️⃣ try normal deserialize
            var result = JsonSerializer.Deserialize<T>(extracted, Options);

            if (result != null)
                return result;

            // 3️⃣ fallback → try clean
            extracted = Clean(extracted);

            return JsonSerializer.Deserialize<T>(extracted, Options);
        }
        catch
        {
            Console.WriteLine("❌ ROBUST DESERIALIZE FAILED:");
            Console.WriteLine(content);
            return default;
        }
    }
    public static List<T> DeserializeListSafe<T>(string content)
    {
        content = Clean(content);

        try
        {
            return JsonSerializer.Deserialize<List<T>>(content, Options)
                   ?? new List<T>();
        }
        catch
        {
          
            if (content.Trim().StartsWith("{"))
            {
                var single = JsonSerializer.Deserialize<T>(content, Options);
                return single != null ? new List<T> { single } : new List<T>();
            }

         
            if (content.Contains("\"results\""))
            {
                var doc = JsonDocument.Parse(content);
                var inner = doc.RootElement.GetProperty("results").GetRawText();

                return JsonSerializer.Deserialize<List<T>>(inner, Options)
                       ?? new List<T>();
            }

            Console.WriteLine("INVALID JSON:");
            Console.WriteLine(content);

            return new List<T>();
        }
    }
}