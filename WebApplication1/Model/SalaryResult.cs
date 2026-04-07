namespace WebApplication1.Model;

public class SalaryResult
{
    public string Level { get; set; }
    public SalaryRange SalaryRangeEGP { get; set; }
    public string Reasoning { get; set; }
}

public class SalaryRange
{
    public int Min { get; set; }
    public int Max { get; set; }
}