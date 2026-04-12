namespace WebApplication1.Model;

public class CareerSimulationResult
{
    public string CurrentLevel { get; set; }
    public string NextLevel { get; set; }
    public int MonthsToNextLevel { get; set; }
    public int ExpectedSalaryMin { get; set; }
    public int ExpectedSalaryMax { get; set; }
    public List<string> RequiredSkills { get; set; }
}