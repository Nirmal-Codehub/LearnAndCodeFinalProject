using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Projects;

public class MilestoneService : IMilestoneService
{
    private readonly IMilestoneRepository _milestoneRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public MilestoneService(
        IMilestoneRepository milestoneRepository,
        IProjectRepository projectRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _milestoneRepository = milestoneRepository;
        _projectRepository = projectRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IEnumerable<MilestoneSummary>> GetProjectMilestonesAsync(int projectId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
            throw new NotFoundException("Project", projectId);

        var milestones = await _milestoneRepository.GetByProjectIdAsync(projectId);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return milestones.Select(m => new MilestoneSummary(
            m.Id,
            m.Title,
            m.DueDate,
            m.StoryPoints,
            m.Status.ToString(),
            m.DueDate < today && m.Status != MilestoneStatus.Done
        ));
    }

    public async Task<MilestoneSummary> AddMilestoneAsync(int projectId, AddMilestoneRequest request)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
            throw new NotFoundException("Project", projectId);

        var now = _dateTimeProvider.UtcNow;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var milestone = new Milestone
        {
            ProjectId = projectId,
            Title = request.Title,
            DueDate = request.DueDate,
            StoryPoints = request.StoryPoints,
            Status = MilestoneStatus.NotStarted,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _milestoneRepository.AddAsync(milestone);
        await _milestoneRepository.SaveChangesAsync();

        return new MilestoneSummary(
            milestone.Id,
            milestone.Title,
            milestone.DueDate,
            milestone.StoryPoints,
            milestone.Status.ToString(),
            milestone.DueDate < today
        );
    }

    public async Task UpdateMilestoneStatusAsync(int milestoneId, string status)
    {
        if (!Enum.TryParse<MilestoneStatus>(status, ignoreCase: true, out var milestoneStatus))
            throw new BusinessRuleException(
                $"'{status}' is not a valid status. Valid values: NotStarted, InProgress, Done.");

        var milestone = await _milestoneRepository.GetByIdAsync(milestoneId);
        if (milestone == null)
            throw new NotFoundException("Milestone", milestoneId);

        milestone.Status = milestoneStatus;
        milestone.UpdatedAt = _dateTimeProvider.UtcNow;

        await _milestoneRepository.UpdateAsync(milestone);
        await _milestoneRepository.SaveChangesAsync();
    }
}
