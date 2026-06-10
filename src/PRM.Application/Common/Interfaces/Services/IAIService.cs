namespace PRM.Application.Common.Interfaces.Services;

public interface IAIService
{
    Task<IEnumerable<SkillMatchResult>> MatchResourcesAsync(string requirement, IEnumerable<CandidateContext> candidates);
    Task<string> GenerateRiskSummaryAsync(ProjectRiskContext context);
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
