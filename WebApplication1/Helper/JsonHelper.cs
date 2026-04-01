using System.Text.Json;

namespace WebApplication1.Helper;

public static class JsonHelper
{
    public static string Clean(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return content;

        content = content.Replace("```json", "")
                         .Replace("```", "")
                         .Trim();

        int start = content.IndexOf('{');
        if (start == -1)
            start = content.IndexOf('[');

        if (start != -1)
            content = content.Substring(start);

        return content.Trim();
    }

    public static T DeserializeSafe<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
        catch
        {
            return default;
        }
    }
}