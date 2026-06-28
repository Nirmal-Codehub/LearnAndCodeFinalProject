namespace PRM.Application.Common.Interfaces.Services;

public interface IMilestoneService
{
    Task<IEnumerable<MilestoneSummary>> GetProjectMilestonesAsync(int projectId);
    Task<MilestoneSummary> AddMilestoneAsync(int projectId, AddMilestoneRequest request);
    Task UpdateMilestoneStatusAsync(int milestoneId, string status);
}

public record AddMilestoneRequest(string Title, DateOnly DueDate, int StoryPoints);
