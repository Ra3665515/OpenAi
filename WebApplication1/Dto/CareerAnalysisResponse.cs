namespace WebApplication1.Dto
{
    public class CareerAnalysisResponse
    {
        public ReadinessResult Readiness { get; set; }
        public CareerSimulation Simulation { get; set; }
        public List<SkillROI> Roi { get; set; }
    }
}
