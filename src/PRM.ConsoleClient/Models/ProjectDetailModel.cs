namespace PRM.ConsoleClient.Models;

public class ProjectDetailModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Health { get; set; } = string.Empty;
    public int ManagerId { get; set; }
    public string ManagerName { get; set; } = string.Empty;
    public int TotalStoryPoints { get; set; }
    public int CompletedStoryPoints { get; set; }
    public List<MilestoneSummaryModel> Milestones { get; set; } = [];
    public List<ProjectAllocationInfoModel> Allocations { get; set; } = [];
    public List<RiskFlagModel> RiskFlags { get; set; } = [];
}

public class MilestoneSummaryModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
    public int StoryPoints { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsOverdue { get; set; }
}

public class ProjectAllocationInfoModel
{
    public int Id { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int Percent { get; set; }
    public string FromDate { get; set; } = string.Empty;
    public string ToDate { get; set; } = string.Empty;
}

public class RiskFlagModel
{
    public string Message { get; set; } = string.Empty;
    public bool IsCritical { get; set; }
}
