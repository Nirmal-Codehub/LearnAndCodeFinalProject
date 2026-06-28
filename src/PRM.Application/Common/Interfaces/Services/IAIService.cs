namespace PRM.Application.Common.Interfaces.Services;

public interface IAIService
{
    Task<IEnumerable<SkillMatchResult>> MatchResourcesAsync(string requirement, IEnumerable<CandidateContext> candidates);
    Task<string> GenerateRiskSummaryAsync(ProjectRiskContext context);
    Task<TeamStaffingResult> StaffTeamAsync(IEnumerable<RoleRequirement> roles, IEnumerable<CandidateContext> candidates);
}

public record CandidateContext(
    int EmployeeId,
    string FullName,
    IEnumerable<string> Skills,
    int FreeCapacityPercent,
    int FreeHoursPerWeek,
    IEnumerable<string> RecentActivityTags
);

public record SkillMatchResult(
    int EmployeeId,
    string FullName,
    string Reason,
    int SuggestedAllocationPercent
);

public record ProjectRiskContext(
    string ProjectName,
    IEnumerable<MilestoneRiskInfo> Milestones,
    IEnumerable<ResourceEffortInfo> ResourceEfforts
);

public record MilestoneRiskInfo(string Title, DateOnly DueDate, string Status, bool IsOverdue);
public record ResourceEffortInfo(string EmployeeName, decimal ExpectedHours, decimal LoggedHours);

public record RoleRequirement(string RoleName, IEnumerable<SkillRequirement> RequiredSkills);
public record SkillRequirement(string SkillName, string MinProficiency);

public record TeamStaffingResult(
    IEnumerable<RoleAssignment> Assignments,
    IEnumerable<RoleGap> Gaps
);
public record RoleAssignment(string RoleName, int EmployeeId, string EmployeeName, string Reason, int SuggestedAllocationPercent);
public record RoleGap(string RoleName, string GapType, string Reason, string? AvailableFrom);
