using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Projects;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ProjectService(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<ProjectSummary> CreateProjectAsync(CreateProjectRequest request)
    {
        if (request.EndDate <= request.StartDate)
            throw new BusinessRuleException("End date must be after start date.");

        var manager = await _userRepository.GetByIdAsync(request.ManagerId);
        if (manager == null)
            throw new NotFoundException("User", request.ManagerId);

        if (manager.Role != UserRole.Manager && manager.Role != UserRole.Admin)
            throw new BusinessRuleException($"User '{manager.Username}' does not have a Manager or Admin role.");

        var now = _dateTimeProvider.UtcNow;

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = request.Status,
            ManagerId = request.ManagerId,
            TotalStoryPoints = request.TotalStoryPoints,
            Health = ProjectHealth.OnTrack,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _projectRepository.AddAsync(project);
        await _projectRepository.SaveChangesAsync();

        return new ProjectSummary(project.Id, project.Name, manager.FullName,
            project.EndDate, project.Status.ToString(), project.Health.ToString(), 0, project.TotalStoryPoints);
    }

    public async Task<IEnumerable<ProjectSummary>> GetAllProjectsAsync()
    {
        var projects = await _projectRepository.GetAllWithMilestonesAsync();
        return projects.Select(ToSummary);
    }

    public async Task<IEnumerable<ProjectSummary>> GetManagerProjectsAsync(int managerId)
    {
        var projects = await _projectRepository.GetByManagerIdAsync(managerId);
        return projects.Select(ToSummary);
    }

    public async Task<ProjectDetail> GetProjectDetailAsync(int id)
    {
        var project = await _projectRepository.GetWithAllocationsAsync(id);
        if (project == null)
            throw new NotFoundException("Project", id);

        var completedSP = project.Milestones
            .Where(m => m.Status == MilestoneStatus.Done)
            .Sum(m => m.StoryPoints);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var milestones = project.Milestones
            .OrderBy(m => m.DueDate)
            .Select(m => new MilestoneSummary(
                m.Id,
                m.Title,
                m.DueDate,
                m.StoryPoints,
                m.Status.ToString(),
                m.DueDate < today && m.Status != MilestoneStatus.Done
            ));

        var allocations = project.Allocations
            .Where(a => a.IsActive)
            .Select(a => new ProjectAllocationInfo(
                a.Id,
                a.Employee.FullName,
                a.UtilisationPercent,
                a.FromDate,
                a.ToDate
            ));

        return new ProjectDetail(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            project.EndDate,
            project.Status.ToString(),
            project.Health.ToString(),
            project.ManagerId,
            project.Manager?.FullName ?? "—",
            project.TotalStoryPoints,
            completedSP,
            milestones,
            allocations,
            BuildRiskFlags(project, today)
        );
    }

    public async Task UpdateProjectAsync(int id, UpdateProjectRequest request)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            throw new NotFoundException("Project", id);

        if (request.EndDate <= request.StartDate)
            throw new BusinessRuleException("End date must be after start date.");

        var manager = await _userRepository.GetByIdAsync(request.ManagerId);
        if (manager == null)
            throw new NotFoundException("User", request.ManagerId);

        if (manager.Role != UserRole.Manager && manager.Role != UserRole.Admin)
            throw new BusinessRuleException($"User '{manager.Username}' does not have a Manager or Admin role.");

        project.Name = request.Name;
        project.Description = request.Description;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.Status = request.Status;
        project.Health = request.Health;
        project.ManagerId = request.ManagerId;
        project.TotalStoryPoints = request.TotalStoryPoints;
        project.UpdatedAt = _dateTimeProvider.UtcNow;

        await _projectRepository.UpdateAsync(project);
        await _projectRepository.SaveChangesAsync();
    }

    public async Task UpdateProjectHealthAsync(int id, ProjectHealth health)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            throw new NotFoundException("Project", id);

        project.Health = health;
        project.UpdatedAt = _dateTimeProvider.UtcNow;

        await _projectRepository.UpdateAsync(project);
        await _projectRepository.SaveChangesAsync();
    }

    private static ProjectSummary ToSummary(Project p)
    {
        var completedSP = p.Milestones.Where(m => m.Status == MilestoneStatus.Done).Sum(m => m.StoryPoints);
        return new ProjectSummary(
            p.Id,
            p.Name,
            p.Manager?.FullName ?? "—",
            p.EndDate,
            p.Status.ToString(),
            p.Health.ToString(),
            completedSP,
            p.TotalStoryPoints
        );
    }

    private static IEnumerable<RiskFlag> BuildRiskFlags(Project project, DateOnly today)
    {
        var flags = new List<RiskFlag>();

        var overdue = project.Milestones.Count(m => m.DueDate < today && m.Status != MilestoneStatus.Done);
        if (overdue > 0)
            flags.Add(new RiskFlag($"{overdue} overdue milestone(s) detected.", overdue >= 2));

        if (project.Status != ProjectStatus.Completed)
        {
            if (project.EndDate < today)
            {
                flags.Add(new RiskFlag("Project end date has already passed.", true));
            }
            else
            {
                var daysLeft = project.EndDate.DayNumber - today.DayNumber;
                if (daysLeft <= 14)
                    flags.Add(new RiskFlag($"Project deadline is in {daysLeft} day(s).", daysLeft <= 7));
            }
        }

        if (project.Health == ProjectHealth.AtRisk)
            flags.Add(new RiskFlag("Project health is marked as At Risk.", true));
        else if (project.Health == ProjectHealth.Attention)
            flags.Add(new RiskFlag("Project health needs attention.", false));

        return flags;
    }
}
