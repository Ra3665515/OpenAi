namespace WebApplication1.Interfaces
{
    public interface IAiService
    {
        Task<string> AnalyzeCvAsync(string cvText);
    }
}
