using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.AI;

public class AIAssistantService : IAIAssistantService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAllocationRepository _allocationRepository;
    private readonly ITimesheetRepository _timesheetRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ISystemConfigService _systemConfigService;
    private readonly IAIService _aiService;

    public AIAssistantService(
        IEmployeeRepository employeeRepository,
        IAllocationRepository allocationRepository,
        ITimesheetRepository timesheetRepository,
        IProjectRepository projectRepository,
        ISystemConfigService systemConfigService,
        IAIService aiService)
    {
        _employeeRepository = employeeRepository;
        _allocationRepository = allocationRepository;
        _timesheetRepository = timesheetRepository;
        _projectRepository = projectRepository;
        _systemConfigService = systemConfigService;
        _aiService = aiService;
    }

    public async Task<IEnumerable<SkillMatchResult>> FindBestResourcesAsync(string requirement, int managerUserId)
    {
        // Search all active employees org-wide for skill matching
        var employees = await _employeeRepository.GetAllWithSkillsAsync();
        var activeAllocs = await _allocationRepository.GetAllActiveAsync();

        var utilisationMap = activeAllocs
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.UtilisationPercent));

        var maxWeeklyHours = await GetMaxWeeklyHoursAsync();

        var available = employees
            .Where(e => utilisationMap.GetValueOrDefault(e.Id, 0) < 100)
            .ToList();

        if (!available.Any())
            throw new BusinessRuleException("No employees with available capacity found in the organisation.");

        var since = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-28));
        var employeeIds = available.Select(e => e.Id).ToList();
        var recentTimesheets = await _timesheetRepository.GetRecentWithTagsAsync(employeeIds, since);

        var tagsByEmployee = recentTimesheets
            .GroupBy(t => t.EmployeeId)
            .ToDictionary(
                g => g.Key,
                g => g.SelectMany(t => t.Entries)
                      .SelectMany(e => e.ActivityTags)
                      .Select(tag => tag.TagName)
                      .Distinct()
                      .ToList()
            );

        var candidates = available.Select(e =>
        {
            var freePercent = 100 - utilisationMap.GetValueOrDefault(e.Id, 0);
            var freeHours = (int)Math.Round(freePercent / 100.0 * maxWeeklyHours);
            return new CandidateContext(
                e.Id,
                e.FullName,
                e.Skills.Select(s => $"{s.Skill.Name} ({s.ProficiencyLevel})"),
                freePercent,
                freeHours,
                tagsByEmployee.GetValueOrDefault(e.Id, [])
            );
        });

        return await _aiService.MatchResourcesAsync(requirement, candidates);
    }

    public async Task<string> GetProjectRiskSummaryAsync(int projectId)
    {
        var project = await _projectRepository.GetWithAllocationsAsync(projectId);
        if (project == null)
            throw new NotFoundException("Project", projectId);

        var maxWeeklyHours = await GetMaxWeeklyHoursAsync();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var since = today.AddDays(-28);

        var allocatedEmployeeIds = project.Allocations
            .Where(a => a.IsActive)
            .Select(a => a.EmployeeId)
            .ToList();

        var recentTimesheets = await _timesheetRepository.GetRecentWithTagsAsync(allocatedEmployeeIds, since);

        var loggedHoursByEmployee = recentTimesheets
            .GroupBy(t => t.EmployeeId)
            .ToDictionary(
                g => g.Key,
                g => g.SelectMany(t => t.Entries)
                      .Where(e => e.ProjectId == projectId)
                      .Sum(e => e.HoursWorked)
            );

        var milestones = project.Milestones
            .OrderBy(m => m.DueDate)
            .Select(m => new MilestoneRiskInfo(
                m.Title,
                m.DueDate,
                m.Status.ToString(),
                m.DueDate < today && m.Status != MilestoneStatus.Done
            ));

        var resourceEfforts = project.Allocations
            .Where(a => a.IsActive)
            .Select(a => new ResourceEffortInfo(
                a.Employee?.FullName ?? "Unknown",
                (decimal)a.UtilisationPercent / 100m * maxWeeklyHours,
                loggedHoursByEmployee.GetValueOrDefault(a.EmployeeId, 0)
            ));

        var context = new ProjectRiskContext(project.Name, milestones, resourceEfforts);

        return await _aiService.GenerateRiskSummaryAsync(context);
    }

    public async Task<TeamStaffingResult> StaffTeamAsync(IEnumerable<RoleRequirement> roles)
    {
        var employees = await _employeeRepository.GetAllWithSkillsAsync();
        var activeAllocs = await _allocationRepository.GetAllActiveAsync();

        var utilisationMap = activeAllocs
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.UtilisationPercent));

        var maxWeeklyHours = await GetMaxWeeklyHoursAsync();

        var available = employees
            .Where(e => utilisationMap.GetValueOrDefault(e.Id, 0) < 100)
            .ToList();

        var since = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-28));
        var employeeIds = available.Select(e => e.Id).ToList();
        var recentTimesheets = await _timesheetRepository.GetRecentWithTagsAsync(employeeIds, since);

        var tagsByEmployee = recentTimesheets
            .GroupBy(t => t.EmployeeId)
            .ToDictionary(
                g => g.Key,
                g => g.SelectMany(t => t.Entries)
                      .SelectMany(e => e.ActivityTags)
                      .Select(tag => tag.TagName)
                      .Distinct()
                      .ToList()
            );

        var candidates = available.Select(e =>
        {
            var freePercent = 100 - utilisationMap.GetValueOrDefault(e.Id, 0);
            var freeHours = (int)Math.Round(freePercent / 100.0 * maxWeeklyHours);
            return new CandidateContext(
                e.Id,
                e.FullName,
                e.Skills.Select(s => $"{s.Skill.Name} ({s.ProficiencyLevel})"),
                freePercent,
                freeHours,
                tagsByEmployee.GetValueOrDefault(e.Id, [])
            );
        }).ToList();

        return await _aiService.StaffTeamAsync(roles, candidates);
    }

    private async Task<int> GetMaxWeeklyHoursAsync() =>
        await _systemConfigService.GetMaxWeeklyHoursAsync();
}
