namespace PRM.ConsoleClient.Models;

public class SkillMatchResultModel
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public int SuggestedAllocationPercent { get; set; }
}

public class RiskSummaryModel
{
    public string Summary { get; set; } = string.Empty;
}
