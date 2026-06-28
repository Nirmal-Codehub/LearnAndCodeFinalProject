using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Projects;

public class ProjectHealthService : IProjectHealthService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectHealthService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task RecalculateAllAsync()
    {
        var projects = await _projectRepository.GetAllWithMilestonesAsync();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        foreach (var project in projects)
        {
            if (project.Status == ProjectStatus.Completed)
                continue;

            var newHealth = CalculateHealth(project, today);
            if (project.Health != newHealth)
            {
                project.Health = newHealth;
                project.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _projectRepository.SaveChangesAsync();
    }

    private static ProjectHealth CalculateHealth(Project project, DateOnly today)
    {
        var overdue = project.Milestones
            .Count(m => m.DueDate < today && m.Status != MilestoneStatus.Done);

        if (project.EndDate < today || overdue >= 2)
            return ProjectHealth.AtRisk;

        var daysLeft = project.EndDate.DayNumber - today.DayNumber;

        if (overdue == 1 || daysLeft <= 14)
            return ProjectHealth.Attention;

        return ProjectHealth.OnTrack;
    }
}
