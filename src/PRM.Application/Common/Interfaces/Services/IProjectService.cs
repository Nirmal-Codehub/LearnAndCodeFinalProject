using PRM.Domain.Enums;

namespace PRM.Application.Common.Interfaces.Services;

public interface IProjectService
{
    Task<ProjectSummary> CreateProjectAsync(CreateProjectRequest request);
    Task<IEnumerable<ProjectSummary>> GetAllProjectsAsync();
    Task<IEnumerable<ProjectSummary>> GetManagerProjectsAsync(int managerId);
    Task<ProjectDetail> GetProjectDetailAsync(int id);
    Task UpdateProjectAsync(int id, UpdateProjectRequest request);
    Task UpdateProjectHealthAsync(int id, ProjectHealth health);
}

public record CreateProjectRequest(
    string Name,
    string Description,
    DateOnly StartDate,
    DateOnly EndDate,
    ProjectStatus Status,
    int ManagerId,
    int TotalStoryPoints
);

public record UpdateProjectRequest(
    string Name,
    string Description,
    DateOnly StartDate,
    DateOnly EndDate,
    ProjectStatus Status,
    ProjectHealth Health,
    int ManagerId,
    int TotalStoryPoints
);

public record UpdateHealthRequest(ProjectHealth Health);

public record ProjectSummary(
    int Id,
    string Name,
    string ManagerName,
    DateOnly EndDate,
    string Status,
    string Health,
    int CompletedStoryPoints,
    int TotalStoryPoints
);

public record ProjectDetail(
    int Id,
    string Name,
    string Description,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    string Health,
    int ManagerId,
    string ManagerName,
    int TotalStoryPoints,
    int CompletedStoryPoints,
    IEnumerable<MilestoneSummary> Milestones,
    IEnumerable<ProjectAllocationInfo> Allocations,
    IEnumerable<RiskFlag> RiskFlags
);

public record MilestoneSummary(int Id, string Title, DateOnly DueDate, int StoryPoints, string Status, bool IsOverdue);
public record ProjectAllocationInfo(int Id, string EmployeeName, int Percent, DateOnly FromDate, DateOnly ToDate);
public record RiskFlag(string Message, bool IsCritical);
