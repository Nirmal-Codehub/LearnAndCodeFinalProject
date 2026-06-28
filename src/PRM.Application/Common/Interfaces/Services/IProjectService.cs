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
    int ManagerId,
    int TotalStoryPoints
);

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
    string Status,
    string Health,
    IEnumerable<MilestoneSummary> Milestones,
    IEnumerable<AllocationInfo> Allocations,
    IEnumerable<RiskFlag> RiskFlags
);

public record MilestoneSummary(int Id, string Title, DateOnly DueDate, int StoryPoints, string Status, bool IsOverdue);
public record RiskFlag(string Message, bool IsCritical);
