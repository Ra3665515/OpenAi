namespace WebApplication1.Model;

public class AdvisorResponse
{
    public string Advice { get; set; }
    public string Recommendation { get; set; }
    public string Reason { get; set; }
    public int ConfidenceScore { get; set; }
    public List<RiskItem> Risks { get; set; }
    public List<string> NextSteps { get; set; }
}

public class RiskItem
{
    public string Type { get; set; }       // Career Growth / Technical / Salary / Stability
    public string Description { get; set; }
    public string Severity { get; set; }   // Low / Medium / High
}