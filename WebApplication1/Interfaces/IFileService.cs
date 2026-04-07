namespace WebApplication1.Interfaces;

public interface IFileService
{
    Task<string> ExtractTextAsync(IFormFile file);
}
