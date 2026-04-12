using WebApplication1.Model;

namespace WebApplication1.Dto
{
    public class CareerSimulation
    {
        public string TargetRole { get; set; }
        public SalaryResult Salary { get; set; }
        public CareerRoadmapResult Roadmap { get; set; }
    }
}
