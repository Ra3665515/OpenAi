namespace WebApplication1.Model
{
    public class CvImprovementModel
    {
        public string Name { get; set; } = "";
        public string Title { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Location { get; set; } = "";
        public string LinkedIn { get; set; } = "";
        public string GitHub { get; set; }
        public string Score { get; set; }
        public string Summary { get; set; } = "";
        public List<string> Experience { get; set; } = new();
        public List<string> Skills { get; set; } = new();

        public List<string> Education { get; set; } = new();
        public List<string> Projects { get; set; }
        public List<string> Courses { get; set; } = new();
    }
    public class ProjectItem
    {
        public string Name { get; set; }
        public string Duration { get; set; }
        public List<string> Description { get; set; } = new();
        public List<string> Technologies { get; set; } = new();
        public string Link { get; set; }
    }
}
