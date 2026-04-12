namespace WebApplication1.Interfaces
{
    public interface ISkillMatchingService
    {
        Task<bool> IsMatch(string cvSkill, string marketSkill);
    }
}
