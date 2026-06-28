namespace PRM.ConsoleClient.Models;

public class EmployeeDetailModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? ManagerId { get; set; }
    public string? ManagerName { get; set; }
    public List<SkillInfoModel> Skills { get; set; } = [];
    public List<AllocationInfoModel> ActiveAllocations { get; set; } = [];
    public List<string> RecentActivityTags { get; set; } = [];
}

public class SkillInfoModel
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Proficiency { get; set; } = string.Empty;
}

public class AllocationInfoModel
{
    public int Id { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public int Percent { get; set; }
    public string FromDate { get; set; } = string.Empty;
    public string ToDate { get; set; } = string.Empty;
}

public class EmployeeSkillSummaryModel
{
    public int SkillId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ProficiencyLevel { get; set; } = string.Empty;
}
