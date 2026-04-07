using WebApplication1.Interfaces;

namespace WebApplication1.Services;

public class FileService : IFileService
{
    public async Task<string> ExtractTextAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new Exception("Invalid file");

        if (file.FileName.EndsWith(".pdf"))
        {
            return FileHelper.ExtractText(file.OpenReadStream());
        }

        using var reader = new StreamReader(file.OpenReadStream());
        return await reader.ReadToEndAsync();
    }
}