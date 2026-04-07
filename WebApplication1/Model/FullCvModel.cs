namespace WebApplication1.Model
{
    public class FullCvModel
    {
        public string Name { get; set; } = "";
        public string Title { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Location { get; set; } = "";

        public string Summary { get; set; } = "";

        public List<string> Experience { get; set; } = new();
        public List<string> Skills { get; set; } = new();

        public List<string> Education { get; set; } = new();
        public List<string> Projects { get; set; } = new();
        public List<string> Courses { get; set; } = new();
    }
}
