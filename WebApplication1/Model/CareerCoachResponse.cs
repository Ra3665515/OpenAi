using WebApplication1.Dto;

namespace WebApplication1.Model;

public class CareerCoachResponse
{
    public List<WeeklyTask> Plan { get; set; }
    public ProjectPlan Project { get; set; }
    public SpaceKitResult Space { get; set; }
}

public class ProjectPlan
{
    public string Name { get; set; }
    public string Idea { get; set; }
    public string Description { get; set; }
    public List<string> Features { get; set; } 
    public List<ProjectStep> Steps { get; set; }
}

public class ProjectStep
{
    public int Order { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Status { get; set; } = "Pending";
    public int Progress { get; set; } = 0; // 0 → 100
    public DateTime? CompletedAt { get; set; }
}
public class SpaceKitResult
{
    public string SpaceId { get; set; }
    public string Url { get; set; }
}
public class WeeklyTask
{
    public string Task { get; set; }
    public string EstimatedImpactScore { get; set; }
    public string SalaryImpact { get; set; }
    public string Reason { get; set; }
    public int? StepOrder { get; set; }


}
