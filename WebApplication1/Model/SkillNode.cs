namespace WebApplication1.Model
{
    public class SkillNode
    {
        public string Name { get; set; }
        public List<string> RelatedSkills { get; set; } = new();
    }
}
