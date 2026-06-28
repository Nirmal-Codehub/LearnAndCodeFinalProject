namespace PRM.Application.Common.Interfaces.Services;

public interface IAIAssistantService
{
    Task<IEnumerable<SkillMatchResult>> FindBestResourcesAsync(string requirement, int managerUserId);
    Task<string> GetProjectRiskSummaryAsync(int projectId);
    Task<TeamStaffingResult> StaffTeamAsync(IEnumerable<RoleRequirement> roles);
}
