namespace WebApplication1.Model;

public class CareerRoadmapResult
{
    public string CurrentLevel { get; set; }
    public string TargetRole { get; set; }
    public List<string> MissingSkills { get; set; }
    public List<RoadmapStep> RoadmapSteps { get; set; }
}
public class RoadmapStep
{
    public string Title { get; set; }
    public string Description { get; set; }
    public List<string> Resources { get; set; }
}
