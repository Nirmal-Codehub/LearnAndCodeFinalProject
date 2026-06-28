namespace PRM.ConsoleClient.Models;

public class StaffTeamRequestModel
{
    public List<RoleRequirementModel> Roles { get; set; } = [];
}

public class RoleRequirementModel
{
    public string RoleName { get; set; } = string.Empty;
    public List<SkillRequirementModel> RequiredSkills { get; set; } = [];
}

public class SkillRequirementModel
{
    public string SkillName { get; set; } = string.Empty;
    public string MinProficiency { get; set; } = string.Empty;
}

public class TeamStaffingResultModel
{
    public List<RoleAssignmentModel> Assignments { get; set; } = [];
    public List<RoleGapModel> Gaps { get; set; } = [];
}

public class RoleAssignmentModel
{
    public string RoleName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public int SuggestedAllocationPercent { get; set; }
}

public class RoleGapModel
{
    public string RoleName { get; set; } = string.Empty;
    public string GapType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? AvailableFrom { get; set; }
}
