namespace WebApplication1.Model;

public class SpecSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Constitution { get; set; }
    public string Specification { get; set; }
    public string Plan { get; set; }

    public List<SpecTask> Tasks { get; set; } = new();
    public List<string> Checklist { get; set; } = new();
}
public class SpecTask
{
    public int Order { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Status { get; set; } = "Pending";
}