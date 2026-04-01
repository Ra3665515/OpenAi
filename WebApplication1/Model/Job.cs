namespace WebApplication1.Model;

public class Job
{
    public string Title { get; set; }
    public string Company { get; set; }
    public List<string> RequiredSkills { get; set; }
    public int MinExperience { get; set; }
}